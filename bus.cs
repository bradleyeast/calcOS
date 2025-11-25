public class Bus
{
    public List<BusPin> busPins = new ();
    public Bus (int NumberOfPins)
    {
        for (int i = 0; i++ < NumberOfPins; i++)
        {
            busPins.Add(new BusPin());
        }
    }
}