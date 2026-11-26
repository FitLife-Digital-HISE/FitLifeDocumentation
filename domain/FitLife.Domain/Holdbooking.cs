namespace FitLife.Domain;

public class Hold
{
    private readonly List<Holdbooking> _holdbookinger = new();

    public Guid Id { get; private set; }
    public Guid ClassId { get; private set; }
    public Kapacitet Kapacitet { get; private set; }

    public IReadOnlyList<Holdbooking> Holdbookinger =>
        _tilmeldinger.AsReadOnly();

    public Hold(Guid classId, Kapacitet kapacitet)
    {
        if (classId == Guid.Empty)
        {
            throw new ArgumentException("Holdet skal have et gyldigt ID.");
        }

        
        if (kapacitet == null)
        {
            throw new ArgumentNullException(nameof(kapacitet));
        }

        Id = Guid.NewGuid();
        ClassId = classId;
        Kapacitet = kapacitet;
    }

    public void TilmeldMedlem(Guid userId)
    {
        if (BeregnLedigePladser() <= 0)
        {
            throw new DomæneRegelBrudt(
                "Der er ikke flere ledige pladser på holdet.");
        }

        if (_holdbookinger.Any(t =>
                t.UserId == userId &&
                t.Status == Tilmeldingsstatus.Aktiv))
        {
            throw new DomæneRegelBrudt(
                "Medlemmet er allerede tilmeldt holdet.");
        }

        _holdbookinger.Add(new Tilmelding(userId));
    }

    public void AfmeldMedlem(Guid userId)
    {
        var holdbooking = _holdbookinger.FirstOrDefault(t =>
            t.UserId == userId &&
            t.Status == Tilmeldingsstatus.Aktiv);

        if (holdbooking == null)
        {
            throw new DomæneRegelBrudt(
                "Medlemmet har ingen aktiv tilmelding.");
        }

        holdbooking.Afmeld();
    }

    public int BeregnLedigePladser()
    {
        int antalTilmeldte = _holdbookinger.Count(t =>
            t.Status == Tilmeldingsstatus.Aktiv);

        return Kapacitet.MaksAntal - antalTilmeldte;
    }

    public void ÆndrKapacitet(Kapacitet kapacitet)
    {
        if (kapacitet == null)
        {
            throw new ArgumentNullException(nameof(kapacitet));
        }

        int antalTilmeldte = _holdbookinger.Count(t =>
            t.Status == Tilmeldingsstatus.Aktiv);

        if (kapacitet.MaksAntal < antalTilmeldte)
        {
            throw new DomæneRegelBrudt(
                "Kapaciteten må ikke være mindre end antallet af aktive tilmeldinger.");
        }

        Kapacitet = kapacitet;
    }
}