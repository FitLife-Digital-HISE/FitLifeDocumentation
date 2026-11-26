namespace FitLife.Domain;

public class Medlemsvalidering
{
    public bool ErBookingberettiget(bool aktivtMedlemskab)
    {
        return aktivtMedlemskab;
    }
}