namespace FitLife.Domain;

public class Kapacitet
{
    public int MaksAntal { get; private set; }

    public Kapacitet(int maksAntal)
    {
        if (maksAntal <= 0)
        {
            throw new ArgumentException(
                "Kapaciteten skal være større end 0.");
        }

        MaksAntal = maksAntal;
    }
}