# GoLive Edit 24 Ch

### Make room for the whole band.

GoLive Edit 24 Ch is a Windows mixing desk for live bands, rehearsals, recording sessions, and streams. Bring up to 24 sources into one clear workspace, shape each channel, add effects where they belong, and keep the stereo mix under control.

## Downloads
- [GoLive Edit 24 Ch — v0.3.162 (Windows x64)](https://github.com/Parker-009d/GoLive-Edit/releases/tag/v0.3.162) — multichannel edition for bands and larger sessions.
- [GoLive Edit 2 Ch — v0.2.4 (Windows x64)](https://github.com/Parker-009d/GoLive-Edit/releases/tag/v0.2.4) — compact two-input edition.
- [Compare the editions](https://parker-009d.github.io/GoLive-Edit/)


![GoLive Edit 24 Ch mixer workspace, showing the processor area, Local Live controls, 24 channel strips, and stereo master](docs/images/golive-edit-24ch-overview.jpg)

*Workspace preview: the preview harness supplies sample device status and meter activity. Connect an audio interface in the Windows app to use live audio and meters.*

## Your full setup, in one mixer

- **24 mixer channels** with names, color coding, input selection, faders, mute, solo, and channel linking.
- **A useful channel strip:** noise gate, four-band parametric EQ with analyzer, and compressor controls for shaping and balancing each source.
- **Four effect slots** with channel-by-channel sends and dedicated returns. Choose from reverbs, room and plate spaces, echoes, delays, and modulation effects.
- **WASAPI and ASIO input** so you can use Windows audio devices or your interface’s ASIO driver.
- **Local Live recording** to capture a stereo WAV mix.
- **OBS Control** to map and control OBS audio sources from the mixer.
- **Phone Remote** for supported mixer controls from a paired phone on the same local network.
- **Scenes and master controls** to save a setup, restore it, manage the stereo output, and bypass effects when needed.

![GoLive Edit 24 Ch channel bank detail](docs/images/golive-edit-channel-bank.jpg)

## Get started

1. Download the **GoLive Edit 24 Ch v0.3.162 portable ZIP** from the [release page](https://github.com/Parker-009d/GoLive-Edit/releases/tag/v0.3.162), extract it, and run `GoLivEdit.exe`.
2. Open the app and choose **WASAPI** or **ASIO**, then select your audio interface and the input channels you want to use.
3. Bring up one channel at a time. Check its input meter, then set the gate, EQ, compression, and fader while listening to that source.
4. Add an effect from the **FX** page, raise that channel’s send, and balance the effect return.
5. For a phone or OBS setup, open the matching control mode and follow its connection prompts.

### What you’ll need

- Windows 10 or 11, 64-bit.
- An audio input device. For ASIO, install the driver supplied by the interface manufacturer; WASAPI uses Windows audio devices.
- OBS Studio is optional and only needed for OBS Control.
- Phone Remote is optional. Keep the phone and PC on the same local Wi-Fi network; Windows may ask you to allow the app on that network.

## About this release

This is the **GoLive Edit 24 Ch v0.3.162 release**. It includes the Windows edition and an experimental macOS build. GoLive Edit 2 Ch is a separate app; check the edition name and channel count before downloading.

### Windows x64

- [Download the Windows app](https://github.com/Parker-009d/GoLive-Edit/releases/download/v0.3.162/GoLiveEdit-24Ch-v0.3.162-portable.zip)
- [Release information](https://github.com/Parker-009d/GoLive-Edit/releases/tag/v0.3.162)

### macOS experimental build

The universal macOS build targets Intel and Apple Silicon and was compiled and packaged on a GitHub macOS runner. It has not yet been tested on a physical Mac or with an audio interface. It is **unsigned and not notarized**, so Gatekeeper may warn or prevent it from opening. Treat it as an evaluation build.

- [Download the macOS DMG](https://github.com/Parker-009d/GoLive-Edit/releases/download/v0.3.162/GoLive-Edit-24Ch-0.3.162-macOS.dmg)
- [Download the macOS ZIP](https://github.com/Parker-009d/GoLive-Edit/releases/download/v0.3.162/GoLive-Edit-24Ch-0.3.162-macOS.zip)
- [Read the Mac port notes](https://github.com/Parker-009d/GoLive-Edit/blob/main/outputs/GoLiveEdit-24Ch-Mac-v0.3.162/README-MAC-PORT.md)

- [Download the Windows app](https://github.com/Parker-009d/GoLive-Edit/releases/download/v0.3.162/GoLiveEdit-24Ch-v0.3.162-portable.zip)
- [Release information and source archive](https://github.com/Parker-009d/GoLive-Edit/releases/tag/v0.3.161)
- [Browse the matching v0.3.161 source](https://github.com/Parker-009d/GoLive-Edit/tree/release/v0.3.161/v0.3.161-source)

<details>
<summary>Download verification</summary>

SHA-256: `07E72BE946C3CF2A72E11EA771276C2291332184CEDE1762D63D224E02601B70`

</details>

## Source and reuse

The source is published for people who want to inspect how GoLive Edit 24 Ch is put together. A reuse license has not been selected yet; please contact the creator before redistributing or reusing the source.

## Creator and company

GoLive Edit is developed by **Alex Parker** under **GoLive**. The project is built for musicians, live bands, podcasters, and streamers who need practical audio controls for recording and live sound.

## Share feedback

If something does not work as expected, [open an issue](https://github.com/Parker-009d/GoLive-Edit/issues) and include the app version, Windows version, audio interface, and the steps that led to the problem. Keep passwords, stream keys, pairing codes, and private recordings out of public reports.

---

**GoLive Edit 24 Ch** · A mixing workspace for the people making the sound.


