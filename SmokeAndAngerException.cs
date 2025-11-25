[Serializable]
internal class SmokeAndAngerException : Exception
{
    public SmokeAndAngerException()
    {
    }

    public SmokeAndAngerException(string? message) : base(message)
    {
    }

    public SmokeAndAngerException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}