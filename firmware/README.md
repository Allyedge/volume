# Firmware

![MCU](https://img.shields.io/badge/MCU-STM32F103C8-03234B?logo=stmicroelectronics&logoColor=white)
![Language](https://img.shields.io/badge/language-C11-A8B9CC?logo=c&logoColor=white)
![Build](https://img.shields.io/badge/build-CMake-064F8C?logo=cmake&logoColor=white)

C firmware for the STM32F103. Samples three potentiometers (PA0-PA2) with ADC + DMA, filters them with a low-pass filter and deadband, and reports changes over USB CDC. Generated with STM32CubeMX; application logic is in [Core/Src/main.c](Core/Src/main.c).

## Protocol

One line per update, raw 12-bit ADC values (0-4095):

```
P0=2048;P1=4095;P2=0
```

The full state is resent whenever the host opens the port.

## Build

Requires `arm-none-eabi-gcc`, CMake and Ninja.

```sh
cmake --preset Release
cmake --build --preset Release
```

## Flash

Over SWD with an ST-Link:

```sh
openocd -f openocd/bluepill-stlink.cfg -c "program build/Release/firmware.elf verify reset exit"
```
