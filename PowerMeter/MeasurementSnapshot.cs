namespace PowerMeter
{
    internal sealed class MeasurementSnapshot
    {
        public double VoltageV;
        public double CurrentA;
        public double PowerW;

        public MeasurementSnapshot(double voltageV, double currentA, double powerW)
        {
            VoltageV = voltageV;
            CurrentA = currentA;
            PowerW = powerW;
        }
    }
}
