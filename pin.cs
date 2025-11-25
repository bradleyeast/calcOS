public class Pin
{
    public PinState State { get; set; }

    public Pin()
    {
        State = PinState.Z;
    }

    public void attachPin(Pin pin)
    {
        // Implementation for attaching a pin
    }

    public void Drive(PinState PS)
    {
        State = PS;
    }
}
