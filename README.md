# PowerMeter

Standalone DC power meter for the Seeed Studio XIAO ESP32-C6, an INA228 I2C module with an R100 shunt, and the GMT024-08-SPI8P 240 x 320 ST7789 display. The firmware is written for .NET nanoFramework and a custom ESP32-C6 nanoCLR image with the native ST7789V driver.

> **Status:** Firmware source and enclosure CAD are included. The firmware has not yet been deployed to the assembled hardware. Confirm the exact display and INA228 breakout revisions before wiring.

## Project files

- [Firmware solution](PowerMeter.sln)
- [.NET nanoFramework project](PowerMeter/PowerMeter.nfproj)
- [Firmware board pin configuration](PowerMeter/BoardConfiguration.cs)
- [Enclosure CAD source](3D%20Shell/PowerMeterCompact.sc)
- [Enclosure STEP model](3D%20Shell/PowerMeterCompact.step)
- [Base 3MF](3D%20Shell/PowerMeterCompact_Base.3mf) and [cover 3MF](3D%20Shell/PowerMeterCompact_Cover.3mf)
- [Custom nanoCLR image](nanoCLR.bin) (verify target and version before flashing)

## Assembled device

<p align="center">
  <img src="assets/photos/powermeter-front.jpg" alt="Assembled PowerMeter V1 with the display and XT60 connections" width="48%" />
  <img src="assets/photos/powermeter-detail.jpg" alt="Close-up of the PowerMeter V1 display" width="48%" />
</p>

## Hardware required

| Qty. | Part | Notes |
| ---: | --- | --- |
| 1 | Seeed Studio XIAO ESP32-C6 | Controller. The USB-C port is accessible at the rear of the enclosure. |
| 1 | INA228 current/voltage breakout with R100 shunt | I2C sensor board with screw terminals. The firmware assumes an R100 value of 0.1 ohm. Verify the actual board and shunt rating. |
| 1 | GMT024-08-SPI8P display | 2.4-inch, 240 x 320 ST7789 panel. The firmware displays it in landscape orientation at 320 x 240. |
| Optional | Normally-open momentary pushbutton | If fitted, connect between XIAO D1 and GND; a 2-second hold resets session totals. |
| 2 | XT60 panel-mount sockets | Battery/source IN and load OUT, preserving a one-to-one pass-through path. |
| 1 | USB-C cable | Powers and programs the XIAO. |
| 1 set | M3 screws and nuts as needed | For XT60 sockets, display, INA228 board, and enclosure cover. Match screw lengths to the actual parts. |
| As needed | Hook-up wire, solder, insulation | Size the power wiring for the intended current and voltage. |

## Wiring

### XIAO signal and power connections

| XIAO pin | GPIO | Connect to |
| --- | ---: | --- |
| D2 | 2 | INA228 SDA |
| D3 | 21 | INA228 SCL |
| D4 | 22 | INA228 ALERT (module label may say ALE) |
| D8 | 19 | Display SCL / SPI clock (native SPI SCK) |
| D9 | 20 | SPI MISO route; no display wire is connected |
| D10 | 18 | Display SDA / SPI MOSI (native SPI MOSI) |
| D5 | 23 | Display CS |
| D6 | 16 | Display BLK / backlight |
| D7 | 17 | Display DC / data-command |
| D0 | 0 | Display RST / reset |
| D1 | 1 | Optional momentary reset button to GND |
| 3V3 | - | INA228 logic VCC and display VCC |
| GND | - | INA228 GND, display GND, and button GND |

Use the board labels and firmware mapping above; do not infer GPIO numbers from connector position. The display module may label its SPI clock input SCL and its MOSI input SDA. Confirm the display revision and header labels before connecting.

### Battery and INA228 power path

Connect the battery/source to XT60 IN and the load to XT60 OUT. Route the positive conductor through the INA228 high-side current-measurement path; carry the negative return through as required by the breakout schematic.

```text
Source / battery -> XT60 IN -> INA228 high-side measurement path -> XT60 OUT -> Load
Source negative  -----------------------------------------------> Load negative
```

The pictured breakout exposes screw terminals marked VIN+, VBUS, and VIN-. Verify the exact terminal function and board schematic before wiring; do not assume their physical order. Keep the XIAO and sensor logic at 3.3 V, and verify the INA228 I2C pull-ups are also tied to 3.3 V.

The firmware configures the INA228 for an expected maximum current of 1.25 A and assumes a 0.1 ohm shunt. At 1 A, a 0.1 ohm shunt drops about 0.1 V and dissipates about 0.1 W. Confirm the breakout's shunt resistance, power rating, screw terminal rating, and voltage rating. The INA228 IC's 85 V common-mode rating does not guarantee that the breakout board supports 85 V.

## Enclosure

The enclosure is a two-piece 3D-printed case with a shallow-angle display mounted to the main body. The XIAO sits in a rear tray with its USB-C port facing the rear. The INA228 board mounts using two screws; the target spacing between its mounting holes is 15 mm.

The front accepts two XT60 panel sockets, labelled IN and OUT. The case cut-outs target a 15.6 x 8 mm connector opening and two M3 mounting holes at 20 mm spacing. Check the purchased connector flange and PCB revisions against the CAD before printing. The cover has the PowerMeter V1, IN, and OUT labels and countersunk screw seats.

Print the base and cover separately. Check fit of the display, INA228 module, XIAO, and sockets before soldering or applying adhesive. The XIAO is intended to be glued into its rear tray.

### CAD previews

![PowerMeter compact case preview](3D%20Shell/PowerMeterCompact_Preview.png)

![PowerMeter case interior](3D%20Shell/PowerMeterCompact_Inside.png)

## Firmware behavior

- Live voltage, signed current, and signed power readings.
- Session energy and charge in Wh and Ah, elapsed time, average power, average consumption in mAh/h, and peak absolute current.
- Session totals start at zero on boot. Hold the button for 2 seconds to reset them.
- Sensor readings are sampled every 250 ms. The display thread checks for updates every 100 ms and redraws only changed rows.
- Accumulation uses elapsed time between updates and pauses while sensor reads are failing.

For battery-life estimates, put the INA228 shunt between the battery pack and the device DC/DC converter so converter losses are included. For a 2S pack, use the pack capacity in mAh; connecting cells in series does not double the mAh rating. Measure a representative full wake/sleep cycle before estimating runtime.

## Build and flash

1. Install Visual Studio and the .NET nanoFramework SDK/tooling compatible with this project.
2. Restore packages: `nuget restore PowerMeter.sln`.
3. Open `PowerMeter.sln`, select the PowerMeter project and build the Debug configuration.
4. Build or select a custom ESP32_C6_POWERMETER nanoCLR image that includes the native ST7789V display driver.
5. Verify the target and image version with nanoFramework Device Explorer or `nanoff --listtargets --platform esp32` before flashing.

The included `nanoCLR.bin` is target-specific. Verify its version and compatibility with the connected XIAO ESP32-C6 before deploying it.

## nanoFramework links

- [.NET nanoFramework](https://www.nanoframework.net/) - framework overview and getting started.
- [nanoFramework documentation](https://docs.nanoframework.net/) - setup, deployment, and API reference.
- [nanoFramework source on GitHub](https://github.com/nanoframework/nanoFramework).
- [This PowerMeter repository](https://github.com/torbacz/PowerMeter).

## Before first power-up

1. Verify the exact INA228 screw-terminal mapping and display pinout against their board documentation.
2. Check supply polarity and continuity with a multimeter.
3. Verify the power-path wiring and expected current/voltage ratings for both XT60 sockets and the INA228 breakout.
4. Start with a current-limited supply and a low-risk test load. Confirm readings before connecting the intended battery and load.
