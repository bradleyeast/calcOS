public class Keyboard
{
    public Keyboard()
    {
        
    }

    public Pin interruptPin = new Pin();

    public List<Pin> KeyPins { get; set; } = new List<Pin>(16);
}
