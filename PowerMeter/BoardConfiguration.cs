using nanoFramework.Hardware.Esp32;

namespace PowerMeter
{
    internal static class BoardConfiguration
    {
        public const byte I2cBus = 1;
        public const ushort Ina228Address = 0x40;
        public const byte Ina228AlertPin = 22; // XIAO D4
        public const byte I2cSdaPin = 2;        // XIAO D2
        public const byte I2cSclPin = 21;       // XIAO D3
        public const byte SpiClockPin = 19;     // XIAO D8 (native SPI SCK)
        public const byte SpiMisoPin = 20;      // XIAO D9, no display MISO wire
        public const byte SpiMosiPin = 18;      // XIAO D10 (native SPI MOSI)
        public const byte DisplayChipSelectPin = 23; // XIAO D5
        public const byte DisplayDataCommandPin = 17; // XIAO D7
        public const byte DisplayResetPin = 0;        // XIAO D0
        public const byte DisplayBacklightPin = 16;   // XIAO D6
        public const byte ResetButtonPin = 1;    // XIAO D1, button to GND

        public static void Configure()
        {
            Configuration.SetPinFunction(I2cSdaPin, DeviceFunction.I2C1_DATA);
            Configuration.SetPinFunction(I2cSclPin, DeviceFunction.I2C1_CLOCK);
            Configuration.SetPinFunction(SpiClockPin, DeviceFunction.SPI1_CLOCK);
            Configuration.SetPinFunction(SpiMisoPin, DeviceFunction.SPI1_MISO);
            Configuration.SetPinFunction(SpiMosiPin, DeviceFunction.SPI1_MOSI);
        }
    }
}
