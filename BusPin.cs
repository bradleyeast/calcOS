
public class BusPin
{
    List<Pin> attached = new();
    public BusPin()
    {
        
    }
    public void Attach(Pin pin)
    {
        attached.Add(pin);
    }

    public PinState Read()
    {
        bool hasHIGH = attached.Where(p => p.State == PinState.High).Count() > 0;
        bool hasLOW = attached.Where(p => p.State == PinState.Low).Count() > 0;

        if(hasHIGH && hasLOW)
        {
            throw new SmokeAndAngerException("bus is shorted!, BOOM!");
        }
        if(hasHIGH)
        {
            return PinState.High;
        }
        else if(hasLOW) 
        {
            return PinState.Low;
        }
        else
        {
            return PinState.Z;
        }
    }
}
