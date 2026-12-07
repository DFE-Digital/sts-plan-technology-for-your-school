using Dfe.PlanTech.Web.Controllers;

namespace Dfe.PlanTech.Web.UnitTests.Controllers.RecommendationsControllerTests;

public class ConstructorTests : RecommendationsControllerTestBase
{
    // RecommendationsController does not guard its logger, so ConstructorGuardAssert cannot be used here.
    [Fact]
    public void Constructor_WhenCurrentUserProviderIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new RecommendationsController(_logger, null!, _recommendationsViewBuilder)
        );
        Assert.Equal("currentUser", exception.ParamName);
    }

    [Fact]
    public void Constructor_WhenViewBuilderIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new RecommendationsController(_logger, _currentUserProvider, null!)
        );
        Assert.Equal("recommendationsViewBuilder", exception.ParamName);
    }
}
