# GoLivEdit 24 Ch — Windows mixer

GoLivEdit is a Windows desktop multichannel mixer with local audio processing, WASAPI/ASIO input, OBS control, phone remote control on the local network, and WAV recording.

## Official tested release

The official tested release is **v0.3.161**. Its Windows executable is distributed as a GitHub Release asset rather than committed to the source repository. The matching release executable and SHA-256 are in the adjacent `release-assets/` folder of the publication-prep package.

## Build from source

Requirements: Windows 10/11, .NET 8 SDK, and internet access for NuGet restore.

```powershell
dotnet restore .\GoLive.Windows.csproj
dotnet publish .\GoLive.Windows.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The app embeds its UI and required resources from `Resources/`. `Resources/golive-edit-mixer.html` is the application UI loaded by the desktop host; `Resources/phone-remote.html` serves the LAN phone interface.

## Release workflow

The workflow under `.github/workflows/windows-build.yml` builds the Windows executable on pushes and pull requests. The tested v0.3.161 binary should be attached to its release tag from the verified file in `release-assets/`; do not substitute an unverified build for the official release.

## Licensing and third-party files

A project license has not been selected yet. Do not present this repository as open source or publish it publicly until the copyright holder chooses a license and confirms redistribution rights for `Resources/GoLiveFX.dll`. See `LICENSE-STATUS.md` and `THIRD-PARTY-NOTICES.md`.
