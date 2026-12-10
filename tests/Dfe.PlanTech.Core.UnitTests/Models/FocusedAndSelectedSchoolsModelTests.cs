using Dfe.PlanTech.Core.Models;

namespace Dfe.PlanTech.Core.UnitTests.Models;

public class FocusedAndSelectedSchoolsModelTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SessionSchools_WhenJsonIsNullOrBlank_ReturnsNull(string? json)
    {
        // Arrange
        var model = new FocusedAndSelectedSchoolsModel { SessionSchoolsJson = json };

        // Act
        var result = model.SessionSchools;

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SessionSchools_WhenJsonIsValid_ReturnsDeserialisedSelection()
    {
        // Arrange
        var model = new FocusedAndSelectedSchoolsModel
        {
            SessionSchoolsJson =
                """{"FocusedEstablishmentId":701,"SelectedEstablishmentIds":[701,702]}""",
        };

        // Act
        var result = model.SessionSchools;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(701, result.FocusedEstablishmentId);
        Assert.Equal([701, 702], result.SelectedEstablishmentIds.ToArray());
    }
}
