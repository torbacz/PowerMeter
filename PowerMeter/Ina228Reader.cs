using System;
using System.Device.I2c;

namespace PowerMeter
{
    internal sealed class Ina228Reader : IDisposable
    {
        private const byte RegisterConfig = 0x00;
        private const byte RegisterAdcConfig = 0x01;
        private const byte RegisterShuntCalibration = 0x02;
        private const byte RegisterBusVoltage = 0x05;
        private const byte RegisterCurrent = 0x07;
        private const byte RegisterPower = 0x08;
        private const byte RegisterManufacturerId = 0x3E;

        // Assumes the R100 module carries a 0.1 ohm shunt; expected operating current is <=1 A.
        private const double ShuntResistanceOhms = 0.1;
        private const double MaximumExpectedCurrentA = 1.25;
        private const double CurrentLsbA = MaximumExpectedCurrentA / 524288.0;
        private const ushort ShuntCalibration = 3125;

        private readonly I2cDevice _device;

        public Ina228Reader(I2cDevice device)
        {
            if (device == null) throw new ArgumentNullException();
            _device = device;
        }

        public void Initialize()
        {
            if (ReadRegister16(RegisterManufacturerId) != 0x5449)
                throw new InvalidOperationException("INA228 manufacturer ID did not match TI.");

            // ADCRANGE=0 is +/-163.84 mV; retain default averaging/timing and run continuously.
            WriteRegister16(RegisterConfig, 0x0000);
            WriteRegister16(RegisterAdcConfig, 0xFB68);
            WriteRegister16(RegisterShuntCalibration, ShuntCalibration);

            if (ShuntResistanceOhms * MaximumExpectedCurrentA >= 0.16384)
                throw new InvalidOperationException("Configured shunt/current exceeds INA228 ADC range.");
        }

        public MeasurementSnapshot Read()
        {
            uint busRaw = ReadRegister24(RegisterBusVoltage);
            uint currentRaw = ReadRegister24(RegisterCurrent);
            uint powerRaw = ReadRegister24(RegisterPower);
            double voltage = (busRaw >> 4) * 0.0001953125;
            int currentCode = SignExtend20((int)(currentRaw >> 4));
            double current = currentCode * CurrentLsbA;
            double powerMagnitude = powerRaw * (3.2 * CurrentLsbA);
            double power = current < 0 ? -powerMagnitude : powerMagnitude;
            return new MeasurementSnapshot(voltage, current, power);
        }

        private static int SignExtend20(int value)
        {
            return (value & 0x80000) != 0 ? value | unchecked((int)0xFFF00000) : value;
        }

        private ushort ReadRegister16(byte register)
        {
            byte[] writeBuffer = new byte[] { register };
            byte[] readBuffer = new byte[2];
            I2cTransferResult result = _device.WriteRead(new SpanByte(writeBuffer), new SpanByte(readBuffer));
            EnsureFullTransfer(result, 3);
            return (ushort)((readBuffer[0] << 8) | readBuffer[1]);
        }

        private uint ReadRegister24(byte register)
        {
            byte[] writeBuffer = new byte[] { register };
            byte[] readBuffer = new byte[3];
            I2cTransferResult result = _device.WriteRead(new SpanByte(writeBuffer), new SpanByte(readBuffer));
            EnsureFullTransfer(result, 4);
            return ((uint)readBuffer[0] << 16) | ((uint)readBuffer[1] << 8) | readBuffer[2];
        }

        private void WriteRegister16(byte register, ushort value)
        {
            byte[] buffer = new byte[] { register, (byte)(value >> 8), (byte)value };
            I2cTransferResult result = _device.Write(new SpanByte(buffer));
            EnsureFullTransfer(result, 3);
        }

        private static void EnsureFullTransfer(I2cTransferResult result, int expectedBytes)
        {
            if (result.Status != I2cTransferStatus.FullTransfer || result.BytesTransferred != expectedBytes)
                throw new InvalidOperationException("INA228 I2C transfer failed: " + result.Status.ToString() + ", " + result.BytesTransferred.ToString() + "/" + expectedBytes.ToString() + " bytes.");
        }

        public void Dispose()
        {
            _device.Dispose();
        }
    }
}
