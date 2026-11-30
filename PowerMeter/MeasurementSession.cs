namespace PowerMeter
{
    internal sealed class MeasurementSession
    {
        private const double MillisecondsPerHour = 3600000.0;
        private long _lastTick;
        private bool _hasTick;
        private MeasurementSnapshot _currentSample;

        public double EnergyWh { get; private set; }
        public double ChargeAh { get; private set; }
        public double PeakCurrentA { get; private set; }
        public long ElapsedMilliseconds { get; private set; }

        public double AverageChargeMahPerHour
        {
            get
            {
                if (ElapsedMilliseconds <= 0) return 0;
                double elapsedHours = ElapsedMilliseconds / MillisecondsPerHour;
                return ChargeAh * 1000.0 / elapsedHours;
            }
        }
        public double AveragePowerW
        {
            get
            {
                if (ElapsedMilliseconds <= 0) return 0;
                return EnergyWh / (ElapsedMilliseconds / MillisecondsPerHour);
            }
        }

        public void Advance(long now)
        {
            if (!_hasTick)
            {
                _lastTick = now;
                _hasTick = true;
                return;
            }

            long elapsed = now - _lastTick;
            _lastTick = now;
            if (elapsed <= 0) return;

            ElapsedMilliseconds += elapsed;
            if (_currentSample != null && _currentSample.CurrentA > 0 && _currentSample.PowerW > 0)
            {
                double hours = elapsed / MillisecondsPerHour;
                EnergyWh += _currentSample.PowerW * hours;
                ChargeAh += _currentSample.CurrentA * hours;
            }
        }

        public void SetCurrentSample(MeasurementSnapshot sample)
        {
            _currentSample = sample;
            if (sample == null) return;
            double absoluteCurrent = sample.CurrentA < 0 ? -sample.CurrentA : sample.CurrentA;
            if (absoluteCurrent > PeakCurrentA) PeakCurrentA = absoluteCurrent;
        }

        public void Reset(long now)
        {
            EnergyWh = 0;
            ChargeAh = 0;
            PeakCurrentA = 0;
            ElapsedMilliseconds = 0;
            _currentSample = null;
            _lastTick = now;
            _hasTick = true;
        }
    }
}
