Attempting to perform the InitializeDefaultDrives operation on the 'FileSystem' provider failed.
# PowerMeter V1

A compact, two-piece enclosure for a USB-powered Seeed Studio XIAO ESP32-C6, an INA228 current/voltage sensor module, and a 2.4-inch SPI display. Battery connections are routed through the meter using separate XT60 input and output sockets so the measured power path remains in series.

> **Project status:** This folder currently contains no firmware source, wiring diagram, or hardware photos. The board-to-board signal pin numbers and the INA228 screw-terminal wiring must be confirmed against the exact firmware and sensor-board schematic before powering the assembled unit.

## Hardware required

| Qty. | Part | Notes |
|---:|---|---|
| 1 | Seeed Studio XIAO ESP32-C6 | Controller; USB-C port is accessible at the rear of the enclosure. The board is held in the rear tray with adhesive. |
| 1 | 2.4-inch SPI display, model GMT024-08-SPI8P | ST7789-based display module, 240 × 320 pixels. Mounted at a shallow angle near the top of the main case. Confirm the module revision and connector pinout before wiring. |
| 1 | INA228 sensor module with screw terminal block | The pictured module has VIN+, VBUS and VIN− screw terminals and GND, ALE, SCL, SDA and VCC header pins. It mounts to two case standoffs. |
| 2 | XT60 panel-mount sockets | Battery **IN** and **OUT**. Case cut-outs are designed around a 15.6 × 8 mm connector opening and two M3 mounting holes at 20 mm spacing. Check the purchased socket's flange before printing. |
| 1 | USB-C cable | Powers/programs the XIAO ESP32-C6. |
| 1 set | M3 fasteners for XT60 sockets and enclosure | Choose lengths to suit the actual socket flange and printed wall thickness. |
| 2 | INA228 mounting fasteners | Match the holes in the actual sensor PCB; the enclosure uses the two-hole mounting pattern. |
| 1 set | Display mounting fasteners | Match the display PCB holes and the printed supports. |
| 1 set | Cover fasteners | Countersunk screws seat in the chamfered cover holes. Verify screw head and length against the printed parts. |
| As needed | Hook-up wire, solder, insulation | Select wire gauge and insulation for the expected battery current and voltage. |

## Connections

### Battery power path

The two XT60 sockets are the power input and output of the meter:

```text
Battery / source  ── XT60 IN ── INA228 current-sense path ── XT60 OUT ── Load
```

Keep the source and load polarity consistent from IN to OUT. Route the positive conductor through the INA228 board's high-current measurement path and route the return conductor according to that board's schematic. The pictured board exposes three power terminals marked **VIN+**, **VBUS** and **VIN−**; confirm which terminal is source, load and voltage-sense on the exact board revision before connecting a battery. Do not infer the terminal order from physical position alone.

### Controller and sensor/display signals

| From | To | Connection |
|---|---|---|
| XIAO ESP32-C6 | INA228 | 3.3 V logic, GND, SDA and SCL. Connect ALE only if required by the board's address/alert configuration. |
| XIAO ESP32-C6 | SPI display | Display power and GND, plus the SPI clock/data and the display control signals (typically CS, D/C and reset). |
| USB-C cable | XIAO ESP32-C6 | USB power and firmware programming. |

The exact XIAO GPIO assignments, display header pin order, and whether the display uses 3.3 V or another supply are **not recorded in this folder yet**. Use the firmware's board configuration and the display datasheet to complete the pin-by-pin wiring table before soldering. Do not connect an unknown display supply pin directly to 3.3 V or 5 V.

## Firmware and nanoFramework

- [nanoFramework project](https://www.nanoframework.net/) — framework overview and getting started.
- [nanoFramework documentation](https://docs.nanoframework.net/) — setup, deployment and API reference.
- **PowerMeter firmware repository:** not linked yet. No firmware project or remote repository is present in this folder. Add its URL here when available.

Once the project-specific firmware link is added, document its supported SDK/runtime version, required NuGet packages, GPIO pin map, and the build/flash steps here. The display driver and INA228 driver configuration should be taken from that source rather than guessed.

## Enclosure and assembly notes

- The enclosure is a two-part 3D-printed design: a main case and a top cover.
- The display mounts to the main case, near the top, at a slight viewing angle.
- The XIAO ESP32-C6 sits in a rear tray and is retained with adhesive; its USB-C connector faces the rear opening.
- The INA228 board is retained by two mounting screws. Check its hole spacing against the board before assembly; the target spacing is 15 mm.
- Fit the XT60 **IN** and **OUT** sockets at the front. Keep the labels aligned with the corresponding power direction.
- The cover carries the “PowerMeter V1”, “IN” and “OUT” markings. The lettering is enlarged for printability.
- Print both parts and check connector, display and PCB clearances before wiring. Use an orientation that leaves the screw bosses and the display supports printable without unnecessary support material.

## Photos and diagrams

No image files are included in this new project folder yet. Add project-owned photos or CAD renders under `assets/` and embed them here, for example:

```markdown
![PowerMeter assembled](assets/powermeter-assembled.jpg)
![PowerMeter wiring](assets/powermeter-wiring.png)
```

Recommended photos: the assembled enclosure from the front, the open enclosure showing the mounted boards, and a close-up of the INA228 terminal labels and XT60 IN/OUT wiring.

## Before first power-up

1. Confirm the exact INA228 module schematic and identify the current path and voltage-sense terminal.
2. Confirm the display supply voltage and signal pin order from its datasheet.
3. Fill in the pin-by-pin wiring table from the firmware configuration.
4. Check for shorts and verify polarity with a multimeter before connecting a battery or load.
5. Start with a current-limited supply and a low-risk test load; verify the displayed voltage/current readings before normal use.

