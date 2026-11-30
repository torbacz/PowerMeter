using System;
using System.Device.I2c;
using System.Diagnostics;
using System.Threading;

namespace PowerMeter
{
    public class Program
    {
        private const int SampleIntervalMilliseconds = 250;

        public static void Main()
        {
            BoardConfiguration.Configure();
            Stopwatch clock = Stopwatch.StartNew();
            var session = new MeasurementSession();
            session.Reset(clock.ElapsedMilliseconds);
            var stateLock = new object();

            var display = new PowerMeterDisplay();
            bool displayReady = false;
            try
            {
                display.Initialize();
                displayReady = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Display initialization failed: " + ex.Message);
            }

            ResetButton button = null;
            try
            {
                button = new ResetButton();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Reset button initialization failed: " + ex.Message);
            }

            I2cDevice device = null;
            Ina228Reader reader = null;
            bool sensorReady = false;
            MeasurementSnapshot latest = null;
            string status = "SENSOR ERROR";
            long resetFeedbackUntil = 0;

            try
            {
                device = I2cDevice.Create(new I2cConnectionSettings(
                    BoardConfiguration.I2cBus, BoardConfiguration.Ina228Address));
                reader = new Ina228Reader(device);
                reader.Initialize();
                sensorReady = true;
                status = string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine("INA228 initialization failed: " + ex.Message);
            }

            if (button != null)
            {
                button.Hold += (sender, args) =>
                {
                    lock (stateLock)
                    {
                        long holdTime = clock.ElapsedMilliseconds;
                        session.Reset(holdTime);
                        if (latest != null) session.SetCurrentSample(latest);
                        resetFeedbackUntil = holdTime + 1500;
                        status = "RESET";
                    }
                };
            }

            if (displayReady)
            {
                lock (stateLock)
                {
                    display.Update(latest, session, status);
                }
                display.Start();
            }

            long lastSampleTick = clock.ElapsedMilliseconds - SampleIntervalMilliseconds;

            while (true)
            {
                long now = clock.ElapsedMilliseconds;
                lock (stateLock)
                {
                    session.Advance(clock.ElapsedMilliseconds);
                }

                if (sensorReady && (now - lastSampleTick) >= SampleIntervalMilliseconds)
                {
                    lastSampleTick = now;
                    lock (stateLock)
                    {
                        try
                        {
                            latest = reader.Read();
                            long sampleTime = clock.ElapsedMilliseconds;
                            session.Advance(sampleTime);
                            session.SetCurrentSample(latest);
                            if (sampleTime - resetFeedbackUntil >= 0) status = string.Empty;
                        }
                        catch (Exception ex)
                        {
                            latest = null;
                            session.SetCurrentSample(null);
                            status = "SENSOR ERROR";
                            Console.WriteLine("INA228 read failed: " + ex.Message);
                        }
                    }
                }

                lock (stateLock)
                {
                    long stateTime = clock.ElapsedMilliseconds;
                    if (status == "RESET" && stateTime - resetFeedbackUntil >= 0)
                    {
                        status = string.Empty;
                    }

                    if (displayReady) display.Update(latest, session, status);
                }

                Thread.Sleep(50);
            }
        }
    }
}