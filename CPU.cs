

public class CPU : IClockedDevice
{
    public CPU(Bus clockBus, Bus dataBus,  Bus addressBus, Bus readWritePinBus)
    {
        ClockBus = clockBus;
        DataBus = dataBus;
        AddressBus = addressBus;
        ReadWritePinBus = readWritePinBus;
        // wire the pins :) 
        for(int i = 0; i < 8; i++)
        {
            var thisPin = new Pin();
            dataBus.busPins[i].Attach(thisPin);
            dataBusPins.Add(thisPin);
        }

        // Clock Pin
        ClockBus.busPins[0].Attach(ClockPin);

        // wire the address pins
        for(int i = 0; i < 16; i++)
        {
            var thisPin = new Pin();
            addressBus.busPins[i].Attach(thisPin);
            addressBusPins.Add(thisPin);
        }
    }
    public List<Pin> dataBusPins = new List<Pin>(8);
    public List<Pin> addressBusPins = new List<Pin>(16);
    public Pin readWritePin = new Pin();
    public Pin ClockPin = new Pin();
    public Bus ClockBus {get; set;}
    public Bus DataBus { get; }
    public Bus AddressBus { get; }
    public Bus ReadWritePinBus { get; }

    // CPU Internals 
    public byte Accumulator { get; set; }
    public byte R1 { get; set; }
    public byte R2 { get; set; }
    public byte R3 { get; set; }
    public byte ProgramCounter { get; set; } = 0;
    public bool OverflowFlag { get; set; } = false;
    public bool ZeroFlag { get; set; } = false;


    public void Rise()
    {
        // Implementation for rising edge of the clock
        // Fetch-Decode-Execute cycle would go here
        
    }
    public void Fall()
    {
        // Implementation for falling edge of the clock
        // Could be used for certain timing operations
        // in the CPU
        // For now, it's left empty
    }

}