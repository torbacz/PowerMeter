using System;
using System.Drawing;
using System.Device.Gpio;
using System.Threading;
using DrawingPoint = System.Drawing.Point;
using nanoFramework.UI;

namespace PowerMeter
{
    internal sealed class PowerMeterDisplay : IDisposable
    {
        private const int ScreenWidth = 320;
        private const int ScreenHeight = 240;
        private const int LineHeight = 30;
        private const int RefreshIntervalMilliseconds = 100;
        private const int RightColumnX = 164;
        private readonly object _stateLock = new object();
        private Bitmap _lineBuffer;
        private GpioController _gpio;
        private Thread _renderThread;
        private bool _initialized;
        private bool _stopRequested;
        private MeasurementSnapshot _live;
        private double _energyWh;
        private double _chargeAh;
        private double _averageChargeMahPerHour;
        private double _averagePowerW;
        private double _peakCurrentA;
        private long _elapsedMilliseconds;
        private string _status;

        public void Initialize()
        {
            var spi = new SpiConfiguration(1, BoardConfiguration.DisplayChipSelectPin,
                BoardConfiguration.DisplayDataCommandPin, BoardConfiguration.DisplayResetPin,
                BoardConfiguration.DisplayBacklightPin);
            var screen = new ScreenConfiguration(0, 0, ScreenWidth, ScreenHeight, null);
            DisplayControl.Initialize(spi, screen, 20 * 1024);
            _gpio = new GpioController();
            _gpio.OpenPin(BoardConfiguration.DisplayBacklightPin, PinMode.Output);
            _gpio.Write(BoardConfiguration.DisplayBacklightPin, PinValue.High);
            _lineBuffer = new Bitmap(ScreenWidth, LineHeight);
            _initialized = true;
        }

        public void Start()
        {
            if (!_initialized || _renderThread != null) return;
            _renderThread = new Thread(new ThreadStart(RenderLoop));
            _renderThread.Start();
        }

        public void Update(MeasurementSnapshot live, MeasurementSession session, string status)
        {
            lock (_stateLock)
            {
                _live = live;
                _energyWh = session.EnergyWh;
                _chargeAh = session.ChargeAh;
                _averageChargeMahPerHour = session.AverageChargeMahPerHour;
                _averagePowerW = session.AveragePowerW;
                _peakCurrentA = session.PeakCurrentA;
                _elapsedMilliseconds = session.ElapsedMilliseconds;
                _status = status ?? string.Empty;
            }
        }

        private void RenderLoop()
        {
            while (true)
            {
                MeasurementSnapshot live;
                double energyWh;
                double chargeAh;
                double averageChargeMahPerHour;
                double averagePowerW;
                double peakCurrentA;
                long elapsedMilliseconds;
                string status;

                lock (_stateLock)
                {
                    if (_stopRequested) return;
                    live = _live;
                    energyWh = _energyWh;
                    chargeAh = _chargeAh;
                    averageChargeMahPerHour = _averageChargeMahPerHour;
                    averagePowerW = _averagePowerW;
                    peakCurrentA = _peakCurrentA;
                    elapsedMilliseconds = _elapsedMilliseconds;
                    status = _status;
                }

                RenderFrame(live, energyWh, chargeAh, averageChargeMahPerHour,
                    averagePowerW, peakCurrentA, elapsedMilliseconds, status);
                Thread.Sleep(RefreshIntervalMilliseconds);
            }
        }

        private void RenderFrame(MeasurementSnapshot live, double energyWh, double chargeAh,
            double averageChargeMahPerHour, double averagePowerW, double peakCurrentA,
            long elapsedMilliseconds, string status)
        {
            DrawDashboardRow(0, "POWER METER", string.Empty, 4, Color.Cyan, Color.Cyan, 2);
            DrawDashboardRow(1, live == null ? "U --.--V" : "U " + live.VoltageV.ToString("F2") + "V",
                "AVG " + averageChargeMahPerHour.ToString("F2") + "MAH/H",
                26, Color.White, Color.LightGreen, 1);
            DrawDashboardRow(2, live == null ? "I --.--A" : "I " + live.CurrentA.ToString("F2") + "A",
                "AVG P " + averagePowerW.ToString("F2") + "W",
                54, Color.White, Color.LightGreen, 1);
            DrawDashboardRow(3, live == null ? "P --.--W" : "P " + live.PowerW.ToString("F2") + "W",
                "MAX " + peakCurrentA.ToString("F2") + "A",
                82, Color.Yellow, Color.LightGreen, 1);
            DrawDashboardRow(4, "E " + energyWh.ToString("F3") + "WH",
                "T " + FormatElapsed(elapsedMilliseconds),
                110, Color.White, Color.White, 1);
            DrawDashboardRow(5, "Q " + chargeAh.ToString("F3") + "AH",
                string.IsNullOrEmpty(status) ? string.Empty : status,
                138, Color.White, status == "SENSOR ERROR" ? Color.Red : Color.Cyan, 1);
            DrawDashboardRow(6, "HOLD BUTTON 2S TO RESET", string.Empty,
                204, Color.Cyan, Color.Cyan, 1);
        }

        private void DrawDashboardRow(int row, string left, string right, int y,
            Color leftColor, Color rightColor, int scale)
        {
            _lineBuffer.FillRectangle(0, 0, ScreenWidth, LineHeight, Color.Black);
            if (!string.IsNullOrEmpty(left)) Font5x7.DrawText(_lineBuffer, left, 8, 2, scale, leftColor);
            if (!string.IsNullOrEmpty(right)) Font5x7.DrawText(_lineBuffer, right, RightColumnX, 2, scale, rightColor);
            _lineBuffer.Flush(new Rectangle(0, 0, ScreenWidth, LineHeight), new DrawingPoint(0, y));
        }

        private static string FormatElapsed(long elapsedMilliseconds)
        {
            int hours = (int)(elapsedMilliseconds / 3600000);
            int minutes = (int)((elapsedMilliseconds / 60000) % 60);
            int seconds = (int)((elapsedMilliseconds / 1000) % 60);
            return PadTwoDigits(hours) + ":" + PadTwoDigits(minutes) + ":" + PadTwoDigits(seconds);
        }

        private static string PadTwoDigits(int value)
        {
            string text = value.ToString();
            return value < 10 ? "0" + text : text;
        }

        public void Dispose()
        {
            lock (_stateLock)
            {
                _stopRequested = true;
            }

            if (_renderThread != null) _renderThread.Join();
            if (_lineBuffer != null)
            {
                _lineBuffer.Dispose();
                _lineBuffer = null;
            }
            if (_gpio != null)
            {
                _gpio.Dispose();
                _gpio = null;
            }
        }
    }
}