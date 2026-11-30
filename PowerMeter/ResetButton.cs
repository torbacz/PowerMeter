using System;
using System.Device.Gpio;
using Iot.Device.Button;

namespace PowerMeter
{
    internal sealed class ResetButton : IDisposable
    {
        private readonly GpioButton _button;

        public event EventHandler Hold;

        public ResetButton()
        {
            _button = new GpioButton(BoardConfiguration.ResetButtonPin,
                TimeSpan.FromMilliseconds(500), TimeSpan.FromMilliseconds(2000),
                null, true, PinMode.InputPullUp, TimeSpan.FromMilliseconds(35));
            _button.IsHoldingEnabled = true;
            _button.Holding += (sender, e) =>
            {
                if (e.HoldingState == ButtonHoldingState.Started && Hold != null)
                {
                    Hold(this, EventArgs.Empty);
                }
            };
        }

        public void Dispose()
        {
            _button.Dispose();
        }
    }
}