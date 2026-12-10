using Dfe.PlanTech.Core.Helpers;
using Dfe.PlanTech.Core.Models;
using Dfe.PlanTech.Tests.Shared.Builders.Models;
using Dfe.PlanTech.Tests.Shared.Fakes;

namespace Dfe.PlanTech.Application.UnitTests.Providers.CurrentUserProviderTests;

public class SelectedSchoolsJsonTests : CurrentUserProviderTestBase
{
    [Fact]
    public async Task GetSelectedSchoolsJson_WhenUserCannotSelectSchools_ReturnsEmptyString()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest(
            new EstablishmentModelBuilder().AsSchool().Build()
        );

        // Act
        var result = await systemUnderTest.GetSelectedSchoolsJson();

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public async Task GetSelectedSchoolsJson_WhenSchoolsAreFocusedAndSelected_ReturnsTheirIds()
    {
        // Arrange
        var session = new FakeSession();
        session.SetFocusedEstablishment(701, "100701", "Northfield Primary");
        session.SetSelectedSchools([
            new SelectedEstablishmentDataModelBuilder()
                .WithEstablishmentId(701)
                .WithUrn("100701")
                .Build(),
            new SelectedEstablishmentDataModelBuilder()
                .WithEstablishmentId(702)
                .WithUrn("100702")
                .Build(),
        ]);
        var systemUnderTest = CreateSystemUnderTest(
            new EstablishmentModelBuilder().AsMultiAcademyTrust().Build(),
            session
        );

        // Act
        var result = await systemUnderTest.GetSelectedSchoolsJson();

        // Assert
        var model = new FocusedAndSelectedSchoolsModel
        {
            SessionSchoolsJson = result,
        }.SessionSchools;
        Assert.NotNull(model);
        Assert.Equal(701, model.FocusedEstablishmentId);
        Assert.Equal([701, 702], model.SelectedEstablishmentIds.ToArray());
    }

    [Fact]
    public async Task GetSelectedSchoolsJson_WhenNothingIsFocusedOrSelected_ReturnsEmptySelection()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest(
            new EstablishmentModelBuilder().AsMultiAcademyTrust().Build()
        );

        // Act
        var result = await systemUnderTest.GetSelectedSchoolsJson();

        // Assert
        var model = new FocusedAndSelectedSchoolsModel
        {
            SessionSchoolsJson = result,
        }.SessionSchools;
        Assert.NotNull(model);
        Assert.Null(model.FocusedEstablishmentId);
        Assert.Empty(model.SelectedEstablishmentIds);
    }
}
