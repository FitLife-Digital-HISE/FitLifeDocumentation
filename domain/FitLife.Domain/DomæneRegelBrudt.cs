namespace FitLife.Domain;

public class DomæneRegelBrudt : Exception
{
    public DomæneRegelBrudt(string besked) : base(besked)
    {
    }
}