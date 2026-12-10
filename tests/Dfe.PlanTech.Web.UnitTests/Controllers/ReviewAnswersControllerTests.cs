using Dfe.PlanTech.Application.Providers.Interfaces;
using Dfe.PlanTech.Core.Constants;
using Dfe.PlanTech.Core.Contentful.Models;
using Dfe.PlanTech.Core.Exceptions;
using Dfe.PlanTech.Core.Models;
using Dfe.PlanTech.Web.Controllers;
using Dfe.PlanTech.Web.Handlers;
using Dfe.PlanTech.Web.ViewBuilders.Interfaces;
using Dfe.PlanTech.Web.ViewModels.Inputs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Testing;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Dfe.PlanTech.Web.UnitTests.Controllers;

public class ReviewAnswersControllerTests
{
    private const string CategorySlug = "category-slug";
    private const string SectionSlug = "section-slug";
    private const string ErrorMessage = "error-message";

    private readonly FakeLogger<ReviewAnswersController> _logger = new();
    private readonly ICurrentUserProvider _currentUserProvider =
        Substitute.For<ICurrentUserProvider>();
    private readonly IReviewAnswersViewBuilder _reviewAnswersViewBuilder =
        Substitute.For<IReviewAnswersViewBuilder>();
    private readonly ISelfAssessmentSummaryViewBuilder _selfAssessmentSummaryViewBuilder =
        Substitute.For<ISelfAssessmentSummaryViewBuilder>();
    private readonly IUserJourneyMissingContentExceptionHandler _userJourneyMissingContentExceptionHandler =
        Substitute.For<IUserJourneyMissingContentExceptionHandler>();

    private ReviewAnswersController CreateSystemUnderTest() =>
        new(
            _logger,
            _currentUserProvider,
            _reviewAnswersViewBuilder,
            _selfAssessmentSummaryViewBuilder,
            _userJourneyMissingContentExceptionHandler
        )
        {
            TempData = new TempDataDictionary(
                new DefaultHttpContext(),
                Substitute.For<ITempDataProvider>()
            ),
        };

    [Fact]
    public void Constructor_WhenCurrentUserProviderIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new ReviewAnswersController(
                _logger,
                null!,
                _reviewAnswersViewBuilder,
                _selfAssessmentSummaryViewBuilder,
                _userJourneyMissingContentExceptionHandler
            )
        );
        Assert.Equal("currentUser", exception.ParamName);
    }

    [Fact]
    public void Constructor_WhenReviewAnswersViewBuilderIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new ReviewAnswersController(
                _logger,
                _currentUserProvider,
                null!,
                _selfAssessmentSummaryViewBuilder,
                _userJourneyMissingContentExceptionHandler
            )
        );
        Assert.Equal("reviewAnswersViewBuilder", exception.ParamName);
    }

    [Fact]
    public void Constructor_WhenSelfAssessmentSummaryViewBuilderIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new ReviewAnswersController(
                _logger,
                _currentUserProvider,
                _reviewAnswersViewBuilder,
                null!,
                _userJourneyMissingContentExceptionHandler
            )
        );
        Assert.Equal("selfAssessmentSummaryViewBuilder", exception.ParamName);
    }

    [Fact]
    public void Constructor_WhenExceptionHandlerIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new ReviewAnswersController(
                _logger,
                _currentUserProvider,
                _reviewAnswersViewBuilder,
                _selfAssessmentSummaryViewBuilder,
                null!
            )
        );
        Assert.Equal("userJourneyMissingContentExceptionHandler", exception.ParamName);
    }

    [Fact]
    public async Task CheckAnswers_WhenCalled_ReturnsViewBuilderResultWithTempDataErrorMessage()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        systemUnderTest.TempData[StatePassingMechanismConstants.ErrorMessage] = ErrorMessage;
        var expectedResult = new OkResult();
        _reviewAnswersViewBuilder
            .RouteToCheckAnswers(systemUnderTest, CategorySlug, SectionSlug, ErrorMessage)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.CheckAnswers(CategorySlug, SectionSlug);

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Fact]
    public async Task CheckAnswers_WhenNoErrorMessageInTempData_PassesNullErrorMessage()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var expectedResult = new OkResult();
        _reviewAnswersViewBuilder
            .RouteToCheckAnswers(systemUnderTest, CategorySlug, SectionSlug, null)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.CheckAnswers(CategorySlug, SectionSlug);

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Fact]
    public async Task CheckAnswers_WhenContentIsMissing_ReturnsExceptionHandlerResult()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var exception = new UserJourneyMissingContentException(
            "missing-content",
            new QuestionnaireSectionEntry()
        );
        var expectedResult = new BadRequestResult();
        _reviewAnswersViewBuilder
            .RouteToCheckAnswers(systemUnderTest, CategorySlug, SectionSlug, null)
            .ThrowsAsync(exception);
        _userJourneyMissingContentExceptionHandler
            .Handle(systemUnderTest, exception)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.CheckAnswers(CategorySlug, SectionSlug);

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Theory]
    [InlineData(null, SectionSlug)]
    [InlineData("", SectionSlug)]
    [InlineData(" ", SectionSlug)]
    [InlineData(CategorySlug, null)]
    [InlineData(CategorySlug, "")]
    [InlineData(CategorySlug, " ")]
    public async Task CheckAnswers_WhenSlugIsNullOrWhitespace_ThrowsArgumentException(
        string? categorySlug,
        string? sectionSlug
    )
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            systemUnderTest.CheckAnswers(categorySlug!, sectionSlug!)
        );
    }

    [Fact]
    public async Task ViewAnswers_WhenCalled_ReturnsViewBuilderResultWithTempDataErrorMessage()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        systemUnderTest.TempData[StatePassingMechanismConstants.ErrorMessage] = ErrorMessage;
        var expectedResult = new OkResult();
        _reviewAnswersViewBuilder
            .RouteToViewAnswers(systemUnderTest, CategorySlug, SectionSlug, ErrorMessage)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.ViewAnswers(CategorySlug, SectionSlug);

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Fact]
    public async Task ViewAnswers_WhenContentIsMissing_ReturnsExceptionHandlerResult()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var exception = new UserJourneyMissingContentException(
            "missing-content",
            new QuestionnaireSectionEntry()
        );
        var expectedResult = new BadRequestResult();
        _reviewAnswersViewBuilder
            .RouteToViewAnswers(systemUnderTest, CategorySlug, SectionSlug, null)
            .ThrowsAsync(exception);
        _userJourneyMissingContentExceptionHandler
            .Handle(systemUnderTest, exception)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.ViewAnswers(CategorySlug, SectionSlug);

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Theory]
    [InlineData(null, SectionSlug)]
    [InlineData("", SectionSlug)]
    [InlineData(" ", SectionSlug)]
    [InlineData(CategorySlug, null)]
    [InlineData(CategorySlug, "")]
    [InlineData(CategorySlug, " ")]
    public async Task ViewAnswers_WhenSlugIsNullOrWhitespace_ThrowsArgumentException(
        string? categorySlug,
        string? sectionSlug
    )
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            systemUnderTest.ViewAnswers(categorySlug!, sectionSlug!)
        );
    }

    [Fact]
    public async Task ConfirmCheckAnswers_WhenCalled_RestoresSelectedSchoolsAndReturnsViewBuilderResult()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var inputModel = new ConfirmCheckAnswersInputViewModel { SubmissionId = "9001" };
        var expectedResult = new OkResult();
        _reviewAnswersViewBuilder
            .ConfirmCheckAnswers(systemUnderTest, CategorySlug, SectionSlug)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.ConfirmCheckAnswers(
            CategorySlug,
            SectionSlug,
            inputModel
        );

        // Assert
        Assert.Same(expectedResult, result);
        await _currentUserProvider.Received(1).SetSelectedSchoolsAsync(inputModel);
    }

    [Theory]
    [InlineData(null, SectionSlug)]
    [InlineData(" ", SectionSlug)]
    [InlineData(CategorySlug, null)]
    [InlineData(CategorySlug, " ")]
    public async Task ConfirmCheckAnswers_WhenSlugIsNullOrWhitespace_ThrowsArgumentExceptionWithoutRestoringSchools(
        string? categorySlug,
        string? sectionSlug
    )
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var inputModel = new ConfirmCheckAnswersInputViewModel { SubmissionId = "9001" };

        // Act & Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            systemUnderTest.ConfirmCheckAnswers(categorySlug!, sectionSlug!, inputModel)
        );
        await _currentUserProvider
            .DidNotReceiveWithAnyArgs()
            .SetSelectedSchoolsAsync(default(FocusedAndSelectedSchoolsModel)!);
    }

    [Fact]
    public async Task GetSchoolSelfAssessmentSummary_WhenCalled_ReturnsViewBuilderResult()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var expectedResult = new OkResult();
        _selfAssessmentSummaryViewBuilder
            .RouteToSelfAssessmentSummary(systemUnderTest, CategorySlug, SectionSlug)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.GetSchoolSelfAssessmentSummary(
            CategorySlug,
            SectionSlug
        );

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Theory]
    [InlineData(" ", SectionSlug)]
    [InlineData(CategorySlug, " ")]
    public async Task GetSchoolSelfAssessmentSummary_WhenSlugIsWhitespace_ThrowsArgumentException(
        string categorySlug,
        string sectionSlug
    )
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            systemUnderTest.GetSchoolSelfAssessmentSummary(categorySlug, sectionSlug)
        );
    }

    [Fact]
    public async Task GetTrustSelfAssessmentSummary_WhenCalled_ReturnsViewBuilderResult()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();
        var expectedResult = new OkResult();
        _selfAssessmentSummaryViewBuilder
            .RouteToSelfAssessmentSummary(systemUnderTest, CategorySlug, SectionSlug)
            .Returns(expectedResult);

        // Act
        var result = await systemUnderTest.GetTrustSelfAssessmentSummary(CategorySlug, SectionSlug);

        // Assert
        Assert.Same(expectedResult, result);
    }

    [Theory]
    [InlineData(" ", SectionSlug)]
    [InlineData(CategorySlug, " ")]
    public async Task GetTrustSelfAssessmentSummary_WhenSlugIsWhitespace_ThrowsArgumentException(
        string categorySlug,
        string sectionSlug
    )
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            systemUnderTest.GetTrustSelfAssessmentSummary(categorySlug, sectionSlug)
        );
    }
}
