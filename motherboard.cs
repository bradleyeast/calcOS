public class Motherboard 
{
    Clock clock;
    Bus ClockBus = new(1);
    Bus CPUDataBus = new(8);
    Bus CPUAddressBus = new(16);
    Bus CPUWriteEnableLine = new(1);
    Pin interruptPin = new Pin();
    List<IClockedDevice> clockedDevices = new ();

    public Motherboard()
    {
        var romChip = new ROMChip(ClockBus, CPUDataBus, CPUAddressBus, CPUWriteEnableLine, new byte[256]);
        clockedDevices.Add(romChip);
        var ramChip = new RAMChip(ClockBus, CPUDataBus, CPUAddressBus, CPUWriteEnableLine);
        clockedDevices.Add(ramChip);
        var cpu = new CPU(ClockBus, CPUDataBus, CPUAddressBus, CPUWriteEnableLine);
        clockedDevices.Add(cpu);
        var display = new MemoryMappedSegmentArrayDisplay(ClockBus, CPUDataBus, CPUAddressBus, CPUWriteEnableLine);
        clockedDevices.Add(display);

        var keyboard = new Keyboard(); // not yet implemented : IInterruptBasedInputDevice
        

        clock = new Clock(1000);
        ClockBus.busPins[0].Attach(clock.clockPin);
        clock.StartClockingAsync();
    }
    
    
}
