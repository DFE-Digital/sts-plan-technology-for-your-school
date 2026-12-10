using Dfe.PlanTech.Core.Models;

namespace Dfe.PlanTech.Core.UnitTests.Models;

public class SelectedEstablishmentsModelTests
{
    [Fact]
    public void Count_WhenAnEstablishmentIsFocused_ReturnsOne()
    {
        // Arrange
        var model = new SelectedEstablishmentsModel
        {
            FocusedEstablishmentId = 701,
            SelectedEstablishmentIds = [701, 702, 703],
        };

        // Act
        var result = model.Count();

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void Count_WhenNothingIsFocused_ReturnsNumberOfSelectedEstablishments()
    {
        // Arrange
        var model = new SelectedEstablishmentsModel { SelectedEstablishmentIds = [701, 702, 703] };

        // Act
        var result = model.Count();

        // Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public void GetEstablishmentIds_WhenAnEstablishmentIsFocused_ReturnsOnlyTheFocusedId()
    {
        // Arrange
        var model = new SelectedEstablishmentsModel
        {
            FocusedEstablishmentId = 702,
            SelectedEstablishmentIds = [701, 702, 703],
        };

        // Act
        var result = model.GetEstablishmentIds();

        // Assert
        Assert.Equal([702], result.ToArray());
    }

    [Fact]
    public void GetEstablishmentIds_WhenNothingIsFocused_ReturnsSelectedIds()
    {
        // Arrange
        var model = new SelectedEstablishmentsModel { SelectedEstablishmentIds = [701, 703] };

        // Act
        var result = model.GetEstablishmentIds();

        // Assert
        Assert.Equal([701, 703], result.ToArray());
    }
}
