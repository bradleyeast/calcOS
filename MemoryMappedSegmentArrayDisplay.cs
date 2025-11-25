public class MemoryMappedSegmentArrayDisplay : IClockedDevice
{

    public MemoryMappedSegmentArrayDisplay(Bus clockBus, Bus dataBus,  Bus addressBus, Bus readWritePinBus)
    {
        ClockBus = clockBus;
        DataBus = dataBus;
        AddressBus = addressBus;
        ReadWritePinBus = readWritePinBus;
        ClockBus = clockBus;
        
        // wire the pins :) 
        for(int i = 0; i < 8; i++)
        {
            var thisPin = new Pin();
            DataBus.busPins[i].Attach(thisPin);
            dataPins.Add(thisPin);
        }

        // Clock Pin
        ClockBus.busPins[0].Attach(clockPin);

        // wire the address pins
        for(int i = 0; i < 16; i++)
        {
            var thisPin = new Pin();
            addressBus.busPins[i].Attach(thisPin);
            addressPins.Add(thisPin);
        }
    }

    public byte[] Data { get; } = new byte[8];
    public List<Pin> addressPins = new List<Pin>(16);
    public List<Pin> dataPins = new List<Pin>(8);
    public Pin writeEnablePin = new Pin();
    public Bus ClockBus {get; set;}
    public Bus DataBus { get; }
    public Bus AddressBus { get; }
    public Bus ReadWritePinBus { get; }

    public Pin clockPin = new Pin();

    public void Rise()
    {
        throw new NotImplementedException();
    }

    public void Fall()
    {
        throw new NotImplementedException();
    }
}
