using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace Dfe.PlanTech.Web.UnitTests.Controllers.GroupsControllerTests;

public class GetSelectASelfAssessmentTests : GroupsControllerTestBase
{
    [Fact]
    public async Task GetSelectASelfAssessment_WhenCalled_ClearsSelectedSchools()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        await systemUnderTest.GetSelectASelfAssessment();

        // Assert
        _currentUserProvider.Received(1).ClearSelectedSchools();
    }

    [Fact]
    public async Task GetSelectASelfAssessment_WhenCalled_ReturnsViewBuilderResult()
    {
        // Arrange
        var expectedResult = new OkResult();
        var systemUnderTest = CreateSystemUnderTest();
        _groupsViewBuilder
            .RouteToSelectASelfAssessmentViewModelAsync(systemUnderTest)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.GetSelectASelfAssessment();

        // Assert
        Assert.Same(expectedResult, result);
    }
}
