public interface IClockedDevice
{
    public Bus ClockBus { get; set;}
    public void Rise();
    public void Fall();
}