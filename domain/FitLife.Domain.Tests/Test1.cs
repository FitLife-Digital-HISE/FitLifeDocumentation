using FitLife.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FitLife.Domain.Tests;

[TestClass]
public class HoldbookingTests
{
    [TestMethod]
    public void Tilmelding_MaaIkkeOverskrideKapacitet()
    {
        // Arrange
        var holdbooking = new Holdbooking(
            Guid.NewGuid(), new Kapacitet(2));

        holdbooking.TilmeldMedlem(Guid.NewGuid());
        holdbooking.TilmeldMedlem(Guid.NewGuid());

        // Act & Assert
        Assert.ThrowsExactly<DomæneRegelBrudt>(() =>
            holdbooking.TilmeldMedlem(Guid.NewGuid()));
    }
}