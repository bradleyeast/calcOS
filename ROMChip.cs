public class ROMChip : IClockedDevice
{
    public ROMChip(Bus clockBus, Bus dataBus,  Bus addressBus, Bus readWritePinBus, byte[] data)
    {
        if (data.Length != 256)
        {
            throw new ArgumentException("ROMChip data must be exactly 256 bytes.");
        }
        Data = data;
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
            AddressBus.busPins[i].Attach(thisPin);
            addressPins.Add(thisPin);
        }
    }
    public byte[] Data { get; }


    public List<Pin> addressPins = new List<Pin>(16);
    public List<Pin> dataPins = new List<Pin>(8);
    // No chip select or write enable pins for ROM
    public Pin clockPin = new Pin();

    public Bus ReadWritePinBus { get; private set; }
    public Bus ClockBus {get; set;}
    public Bus DataBus { get; private set; }
    public Bus AddressBus { get; private set; }

    public void Rise()
    {
        // On rising clock edge:
        // Read address pins from address bus 
        int address = 0;
        for (int i = 0; i < 16; i++)
        {
            if (addressPins[i].State == PinState.High)
            {
                address |= 1 << i;
            }
        }

        // Put the selected byte onto the data pins
        byte value = Data[address];
        for (int i = 0; i < 8; i++)
        {
            if ((value & (1 << i)) != 0)
            {
                dataPins[i].Drive(PinState.High);
            }
            else
            {
                dataPins[i].Drive(PinState.Low);
            }
        }
    }

    public void Fall()
    {
        throw new NotImplementedException();
    }
}
