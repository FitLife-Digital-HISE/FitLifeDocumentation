namespace FitLife.Domain;

public class Holdbooking
{
    private readonly List<Tilmelding> _tilmeldinger = new();

    public Guid Id { get; private set; }
    public Guid ClassId { get; private set; }
    public Kapacitet Kapacitet { get; private set; }

    public IReadOnlyList<Tilmelding> Tilmeldinger =>
        _tilmeldinger.AsReadOnly();

    public Holdbooking(Guid classId, Kapacitet kapacitet)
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

        if (_tilmeldinger.Any(t =>
                t.UserId == userId &&
                t.Status == Tilmeldingsstatus.Aktiv))
        {
            throw new DomæneRegelBrudt(
                "Medlemmet er allerede tilmeldt holdet.");
        }

        _tilmeldinger.Add(new Tilmelding(userId));
    }

    public void AfmeldMedlem(Guid userId)
    {
        var tilmelding = _tilmeldinger.FirstOrDefault(t =>
            t.UserId == userId &&
            t.Status == Tilmeldingsstatus.Aktiv);

        if (tilmelding == null)
        {
            throw new DomæneRegelBrudt(
                "Medlemmet har ingen aktiv tilmelding.");
        }

        tilmelding.Afmeld();
    }

    public int BeregnLedigePladser()
    {
        int antalTilmeldte = _tilmeldinger.Count(t =>
            t.Status == Tilmeldingsstatus.Aktiv);

        return Kapacitet.MaksAntal - antalTilmeldte;
    }

    public void ÆndrKapacitet(Kapacitet kapacitet)
    {
        if (kapacitet == null)
        {
            throw new ArgumentNullException(nameof(kapacitet));
        }

        int antalTilmeldte = _tilmeldinger.Count(t =>
            t.Status == Tilmeldingsstatus.Aktiv);

        if (kapacitet.MaksAntal < antalTilmeldte)
        {
            throw new DomæneRegelBrudt(
                "Kapaciteten må ikke være mindre end antallet af aktive tilmeldinger.");
        }

        Kapacitet = kapacitet;
    }
}