# Volume Manager (Windows App)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![UI](https://img.shields.io/badge/UI-WinForms-0078D4)
![Audio](https://img.shields.io/badge/audio-NAudio-brightgreen)

Windows tray app (.NET 10, WinForms). Reads pot values from the device over a serial port and maps each channel to the master volume or an application's audio session (Core Audio via NAudio).

- Assign each knob to the master volume or any app currently playing audio
- Settings persist to `%APPDATA%\Volume Manager\pot-mapping.json`
- Advanced drawer shows the raw serial stream

## Run

Requires the .NET 10 SDK.

```sh
dotnet run --project "Volume Manager/Volume Manager.csproj"
```

## Layout

| Path | Contents |
| --- | --- |
| `Services/Serial/` | Serial connection and protocol parsing |
| `Services/Audio/` | Master and per-app volume control |
| `Configuration/` | Persisted settings |
| `UI/` | Custom WinForms controls and theming |
