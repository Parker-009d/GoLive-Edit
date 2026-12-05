# GoLive Edit 24 Ch — v0.3.161 source

This directory contains the Windows desktop host and embedded resources for **GoLive Edit 24 Ch**. It is the source snapshot associated with the v0.3.161 release.

## Project files

- `GoLive.Windows.csproj` — Windows desktop project and embedded resource configuration.
- `Program.cs` — desktop host, audio-device integration, and native bridge.
- `LocalDSP.cs` and `LocalFX.cs` — local audio processing and effects implementation.
- `Resources/golive-edit-mixer.html` — mixer interface loaded by the desktop host.
- `Resources/phone-remote.html` — phone control interface served on the local network.
- `Resources/GoLiveFX.dll` — bundled native audio component used by the application.

## Build

Requirements: Windows 10 or 11, the .NET 8 SDK, and network access for NuGet restore.

```powershell
dotnet restore .\GoLive.Windows.csproj
dotnet publish .\GoLive.Windows.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The generated executable is a new build, not a bit-for-bit replacement for the distributed release. Use the attached release executable when you need the exact v0.3.161 file.

## License and bundled components

No project reuse license has been selected. This source is available for inspection; do not redistribute or reuse it without permission from the creator. Review `THIRD-PARTY-NOTICES.md` before building or distributing the application, especially for the bundled `Resources/GoLiveFX.dll`.

