# Volume Manager

![MCU](https://img.shields.io/badge/MCU-STM32F103-03234B?logo=stmicroelectronics&logoColor=white)
![Firmware](https://img.shields.io/badge/firmware-C-A8B9CC?logo=c&logoColor=white)
![App](https://img.shields.io/badge/app-.NET%2010-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4)

A hardware volume mixer for Windows. Three potentiometers read by an STM32F103, and a tray app that maps each knob to the master volume or a specific application.

![Volume Manager Windows application](assets/app.png)

![Volume Manager control board](assets/board.png)

## Structure

| Directory | Description |
| --- | --- |
| [`firmware/`](firmware/) | C firmware for the STM32F103 (CMake, `arm-none-eabi-gcc`) |
| [`Volume Manager/`](Volume%20Manager/) | Windows tray app (C#, .NET 10, WinForms) |

## How it works

The firmware samples the potentiometers with ADC + DMA, filters the readings and sends changes over USB CDC as `P0=2048;P1=4095;P2=0`. The app parses the stream and applies each value to its assigned target through the Core Audio APIs (NAudio).
