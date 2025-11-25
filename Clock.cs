public class Clock
{

    public int MillisecondsPerTick { get; }
    public Clock(int millisecondsPerTick)
    {
        MillisecondsPerTick = millisecondsPerTick;
    }
    public Pin clockPin = new Pin();   

    public Task StartClockingAsync()
    {
        return Task.Run(async () =>
        {
            while (true)
            {
                clockPin.Drive(PinState.High);
                await Task.Delay(MillisecondsPerTick / 2);
                clockPin.Drive(PinState.Low);
                await Task.Delay(MillisecondsPerTick / 2);
            }
        });
    }
}