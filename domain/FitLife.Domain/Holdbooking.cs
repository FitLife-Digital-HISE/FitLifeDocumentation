namespace FitLife.Domain;

public class Holdbooking
{
    public Guid BookingId { get; private set; }
    public Guid UserId { get; private set; }
    public Tilmeldingsstatus Status { get; private set; }

    public Tilmelding(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Medlemmet skal have et gyldigt ID.");
        }

        BookingId = Guid.NewGuid();
        UserId = userId;
        Status = Tilmeldingsstatus.Aktiv;
    }

    public void Afmeld()
    {
        if (Status != Tilmeldingsstatus.Aktiv)
        {
            throw new DomæneRegelBrudt(
                "Medlemmet er ikke aktivt tilmeldt.");
        }

        Status = Tilmeldingsstatus.Afmeldt;
    }
}