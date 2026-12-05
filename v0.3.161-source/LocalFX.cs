using System.Text.Json;

namespace GoLivEdit;

/// <summary>Per-channel Local Live FX bus using the same slot values as the Mac host.</summary>
internal sealed class LocalFX
{
    private static readonly double[] ReverbTaps = [29.7, 37.1, 41.1, 43.7];
    private sealed class Slot
    {
        public string Type = "";
        public bool Enabled;
        public bool Assigned;
        public double Send = -60, Return = -60;
        public double[] Params = [];
        public float[] InputDelay = [], FeedbackDelay = [];
        public float[][] DiffuserDelay = [[], []];
        public int[] DiffuserWrite = [0, 0];
        public int Write;
        public float Damping, Low, High;
        public int GateSamplesRemaining;
        public double Phase;
        public double BufferRate;
    }

    private readonly Slot[][] slots = Enumerable.Range(0,24).Select(_=>Enumerable.Range(0,4).Select(_=>new Slot()).ToArray()).ToArray();
    private readonly bool[] wasMuted = new bool[24];
    private readonly int[] sendPeakBits = new int[4], returnPeakBits = new int[4];
    private string configKey = "";

    public void Configure(JsonElement state)
    {
        if (state.ValueKind != JsonValueKind.Object || !state.TryGetProperty("fx", out var fx) || fx.ValueKind != JsonValueKind.Array) return;
        var nextKey = fx.GetRawText(); if (nextKey == configKey) return; configKey = nextKey;
        for (var ch = 0; ch < 24; ch++) for (var i = 0; i < 4; i++)
        {
            var s = slots[ch][i];
            if (fx.GetArrayLength() <= i) { s.Enabled = false; continue; }
            var e = fx[i]; s.Type = Str(e,"t",""); s.Enabled = Bool(e,"on");
            s.Assigned = AtBool(e,"asg",ch); s.Send = AtNum(e,"snd",ch,-60); s.Return = Num(e,"ret",-60);
            s.Params = e.TryGetProperty("p",out var p) && p.ValueKind==JsonValueKind.Array ? p.EnumerateArray().Select(x=>x.TryGetDouble(out var n)?n:0).ToArray() : [];
        }
    }

    public float ProcessChannel(float input, int channel, bool muted, double sampleRate)
    {
        if (channel < 0 || channel >= slots.Length || sampleRate < 8000) return muted ? 0 : input;
        if(muted&&!wasMuted[channel])ClearChannel(channel);
        wasMuted[channel]=muted;
        if(muted)return 0;
        var output=input;
        for(var i=0;i<4;i++)output+=ProcessSlot(slots[channel][i],input,sampleRate,channel,i);
        return SoftLimit(output);
    }

    public (double[] Sends, double[] Returns) ReadMeters()
    {
        return (ReadPeakLevels(sendPeakBits), ReadPeakLevels(returnPeakBits));
    }

    private static double[] ReadPeakLevels(int[] peaks)
    {
        var levels = new double[peaks.Length];
        for(var i=0;i<peaks.Length;i++)
        {
            var peak=BitConverter.Int32BitsToSingle(Interlocked.Exchange(ref peaks[i],0));
            levels[i]=peak>0?Math.Max(-90,20*Math.Log10(peak)):-90;
        }
        return levels;
    }

    private static void CapturePeak(int[] peaks,int slot,float sample)
    {
        var amplitude=Math.Abs(sample);if(!float.IsFinite(amplitude)||amplitude<=0)return;
        var bits=BitConverter.SingleToInt32Bits(amplitude);var current=Volatile.Read(ref peaks[slot]);
        while(BitConverter.Int32BitsToSingle(current)<amplitude)
        {
            var prior=Interlocked.CompareExchange(ref peaks[slot],bits,current);if(prior==current)break;current=prior;
        }
    }

    private static void EnsureBuffers(Slot s,double sampleRate)
    {
        if(s.InputDelay.Length>0&&Math.Abs(s.BufferRate-sampleRate)<=1)return;
        var length=Math.Max(4096,(int)(sampleRate*2.5)+4);
        s.InputDelay=new float[length];s.FeedbackDelay=new float[length];s.DiffuserDelay=[new float[Math.Max(8,(int)(sampleRate*.0053))],new float[Math.Max(8,(int)(sampleRate*.0017))]];s.DiffuserWrite=[0,0];s.Write=0;s.Damping=s.Low=s.High=0;s.GateSamplesRemaining=0;s.Phase=0;s.BufferRate=sampleRate;
    }

    private void ClearChannel(int channel)
    {
        foreach(var s in slots[channel]){Array.Clear(s.InputDelay);Array.Clear(s.FeedbackDelay);foreach(var delay in s.DiffuserDelay)Array.Clear(delay);Array.Clear(s.DiffuserWrite);s.Write=0;s.Damping=s.Low=s.High=0;s.GateSamplesRemaining=0;}
    }

    private float ProcessSlot(Slot s,float input,double rate,int channel,int slot)
    {
        if(!s.Enabled||!s.Assigned||s.Send<=-59.9||s.Return<=-59.9)return 0;
        EnsureBuffers(s,rate);
        var size=s.InputDelay.Length; var at=s.Write; var send=Gain(s.Send); var ret=Gain(s.Return); var p=s.Params; float wet=0;
        CapturePeak(sendPeakBits,slot,input*send);
        switch(s.Type)
        {
            case "Hall Reverb": case "Room Reverb": case "Small Room Reverb": case "Air Ambience": case "Spring Tank": case "Chamber Reverb": case "Vintage Room": case "Gated Reverb": case "Plate Reverb":
            {
                var pred=Param(p,0,20);var decay=Param(p,1,1.8);var room=Param(p,2,60);var damp=Param(p,3,8000);var lowCut=Param(p,5,80);
                var spring=s.Type=="Spring Tank";
                var typeScale=s.Type=="Small Room Reverb"?.42:s.Type=="Air Ambience"?.30:s.Type=="Room Reverb"?.65:s.Type=="Chamber Reverb"?1.18:s.Type=="Vintage Room"?.55:spring?.72:1.0;
                var scale=Math.Clamp(room/70*typeScale,.08,1.6);
                var loopMs=Math.Max(spring?18:12,(spring?27:37.1)*scale);var loop=Math.Clamp((int)(rate*loopMs/1000),1,size-2);var pre=Math.Clamp((int)(rate*pred/1000),0,size-2);
                var preSample=pre==0?input:s.InputDelay[Wrap(at-pre,size)];s.Low+=(float)Alpha(lowCut,rate)*(preSample-s.Low);var hp=preSample-s.Low;
                var delayed=s.FeedbackDelay[Wrap(at-loop,size)];s.Damping+=(float)Alpha(damp,rate)*(delayed-s.Damping);
                var feedback=(float)Math.Min(.92,Math.Pow(.001,loopMs/Math.Max(200,decay*1000)));s.FeedbackDelay[at]=hp*send+s.Damping*feedback;
                for(var tapIndex=0;tapIndex<ReverbTaps.Length;tapIndex++){var d=Math.Clamp((int)(rate*ReverbTaps[tapIndex]*scale/1000),1,size-2);var weight=spring?(tapIndex==0?.42f:tapIndex==1?.31f:tapIndex==2?.18f:.09f):.25f;wet+=s.FeedbackDelay[Wrap(at-d,size)]*weight;}
                if(s.Type!="Plate Reverb"){var diffusion=spring?.08f+(float)(.28*Math.Clamp(Param(p,4,70)/100,0,1)):(float)(.15+.5*Math.Clamp(Param(p,4,70)/100,0,1));wet=Diffuse(s,wet,diffusion);}
                if(s.Type=="Plate Reverb"){var a=(float)Alpha(Param(p,3,6000),rate);s.High+=a*(wet-s.High);wet+=(wet-s.High)*(float)(Math.Pow(10,Param(p,4,0)/20)-1);}
                if(s.Type=="Gated Reverb"){if(Math.Abs(input)>.01f)s.GateSamplesRemaining=(int)(rate*Param(p,1,.65));else if(s.GateSamplesRemaining>0)s.GateSamplesRemaining--;wet*=Math.Clamp(s.GateSamplesRemaining/(float)Math.Max(1,rate*.05),0,1);}
                s.InputDelay[at]=input;break;
            }
            case "Stereo Delay": case "Single Echo": case "Vocal Slapback": case "Warm Tape Echo":
            {
                var tape=s.Type=="Warm Tape Echo";var slapback=s.Type=="Vocal Slapback";var delayMs=Param(p,0,slapback?110:350);
                if(tape){delayMs+=.45*Math.Sin(s.Phase);s.Phase+=2*Math.PI*.22/rate;if(s.Phase>=2*Math.PI)s.Phase-=2*Math.PI;}
                var delay=Math.Clamp((int)(rate*delayMs/1000),1,size-2);var delayed=s.InputDelay[Wrap(at-delay,size)];var feedback=(float)(Param(p,1,slapback?8:30)/100);
                var write=input*send+delayed*feedback;if(tape){var drive=1+(float)(Param(p,4,24)/25);write=MathF.Tanh(write*drive);}
                s.InputDelay[at]=write;s.Low+=(float)Alpha(Param(p,2,100),rate)*(delayed-s.Low);var hp=delayed-s.Low;s.High+=(float)Alpha(Param(p,3,6000),rate)*(hp-s.High);wet=s.High;break;
            }
            case "3-Tap Delay":
            {
                var delay=Math.Clamp((int)(rate*Param(p,0,300)/1000),1,(size-2)/3);var first=s.InputDelay[Wrap(at-delay,size)];var second=s.InputDelay[Wrap(at-delay*2,size)];var third=s.InputDelay[Wrap(at-delay*3,size)];var feedback=(float)(Param(p,1,18)/100);
                s.InputDelay[at]=input*send+first*feedback;s.Low+=(float)Alpha(Param(p,2,140),rate)*(first-s.Low);var hp=first-s.Low;s.High+=(float)Alpha(Param(p,3,6500),rate)*(hp-s.High);wet=(s.High*.58f+second*.28f+third*.14f);break;
            }
            case "Modulation Delay":
            {
                var phase=s.Phase;var delayMs=Param(p,0,180)+Param(p,2,3)*Math.Sin(phase);var delayed=ReadLinear(s.InputDelay,at-Math.Clamp(delayMs,5,800)*rate/1000);var feedback=(float)(Param(p,1,18)/100);
                s.InputDelay[at]=input*send+delayed*feedback;s.Low+=(float)Alpha(Param(p,4,150),rate)*(delayed-s.Low);var hp=delayed-s.Low;s.High+=(float)Alpha(Param(p,5,6500),rate)*(hp-s.High);wet=s.High;s.Phase+=2*Math.PI*Param(p,3,.35)/rate;if(s.Phase>=2*Math.PI)s.Phase-=2*Math.PI;break;
            }
            case "Flanger":
            {
                var phase=s.Phase;var delayMs=Param(p,2,3.5)+Param(p,1,2.2)*Math.Sin(phase);var delayed=ReadLinear(s.InputDelay,at-Math.Clamp(delayMs,.5,20)*rate/1000);var feedback=(float)(Param(p,3,12)/100);
                s.InputDelay[at]=input*send+delayed*feedback;wet=delayed;s.Phase+=2*Math.PI*Param(p,0,.25)/rate;if(s.Phase>=2*Math.PI)s.Phase-=2*Math.PI;break;
            }
            case "Stereo Chorus":
            {
                var depth=Param(p,1,40)*.035;var baseMs=Param(p,2,12);var phase=s.Phase;
                wet=ReadLinear(s.InputDelay,at-Math.Max(1,baseMs+depth*Math.Sin(phase))*rate/1000);
                s.InputDelay[at]=input*send;s.Phase+=2*Math.PI*Param(p,0,.8)/rate;if(s.Phase>=2*Math.PI)s.Phase-=2*Math.PI;break;
            }
            default:return 0;
        }
        s.Write=(at+1)%size;var returned=wet*ret;CapturePeak(returnPeakBits,slot,returned);return returned;
    }
    private static float Diffuse(Slot s,float input,float coefficient)
    {
        for(var i=0;i<s.DiffuserDelay.Length;i++)
        {
            var buffer=s.DiffuserDelay[i];if(buffer.Length==0)continue;
            var at=s.DiffuserWrite[i];var output=buffer[at]-coefficient*input;
            buffer[at]=input+coefficient*output;
            s.DiffuserWrite[i]=(at+1)%buffer.Length;input=output;
        }
        return input;
    }
    private static int Wrap(int n,int size){var x=n%size;return x<0?x+size:x;}
    private static float ReadLinear(float[] buffer,double position)
    {
        if(buffer.Length==0)return 0;var size=buffer.Length;var wrapped=position%size;if(wrapped<0)wrapped+=size;var floor=Math.Floor(wrapped);var first=(int)floor;var second=(first+1)%size;return buffer[first]+(buffer[second]-buffer[first])*(float)(wrapped-floor);
    }
    private static double Alpha(double hz,double rate)=>1-Math.Exp(-2*Math.PI*Math.Max(10,hz)/rate);
    private static float Gain(double db)=>db<=-59.9?0:(float)Math.Pow(10,db/20);
    private static float SoftLimit(float value){var a=Math.Abs(value);if(a<=.96f)return value;var limited=.96f+.04f*(1-MathF.Exp(-(a-.96f)/.04f));return value<0?-limited:limited;}
    private static double Param(double[] p,int i,double fallback)=>p.Length>i?p[i]:fallback;
    private static bool Bool(JsonElement e,string k)=>e.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.True;
    private static string Str(JsonElement e,string k,string d)=>e.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString()??d:d;
    private static double Num(JsonElement e,string k,double d)=>e.TryGetProperty(k,out var v)&&v.TryGetDouble(out var x)?x:d;
    private static double AtNum(JsonElement e,string k,int i,double d)=>e.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.Array&&v.GetArrayLength()>i&&v[i].TryGetDouble(out var n)?n:d;
    private static bool AtBool(JsonElement e,string k,int i)=>e.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.Array&&v.GetArrayLength()>i&&v[i].ValueKind==JsonValueKind.True;
}


