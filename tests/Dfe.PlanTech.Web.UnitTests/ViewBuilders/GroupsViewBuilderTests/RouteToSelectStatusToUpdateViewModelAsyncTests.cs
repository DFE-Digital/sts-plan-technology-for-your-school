using Dfe.PlanTech.Core.Constants;
using Dfe.PlanTech.Core.Contentful.Models;
using Dfe.PlanTech.Core.DataTransferObjects.Sql;
using Dfe.PlanTech.Core.Enums;
using Dfe.PlanTech.Core.Exceptions;
using Dfe.PlanTech.Core.Models;
using Dfe.PlanTech.Tests.Shared.Builders.Sql;
using Dfe.PlanTech.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using EstablishmentHistories = System.Collections.Generic.List<(
    Dfe.PlanTech.Data.Sql.Entities.EstablishmentEntity establishment,
    Dfe.PlanTech.Data.Sql.Entities.EstablishmentRecommendationHistoryEntity? recommendationHistory
)>;

namespace Dfe.PlanTech.Web.UnitTests.ViewBuilders.GroupsViewBuilderTests;

public class RouteToSelectStatusToUpdateViewModelAsyncTests : GroupsViewBuilderTestBase
{
    private const int TrustEstablishmentId = 500;

    private const string SessionSchoolsJson = """{"SelectedEstablishmentIds":[11]}""";

    public static IEnumerable<object?[]> NoSelectedSchools =>
        [
            [null],
            [""],
            ["""{"SelectedEstablishmentIds":[]}"""],
        ];

    private readonly GroupsSelectStatusToUpdateViewModel _viewModel = new()
    {
        SelectedStatusKey = RecommendationStatus.NotStarted,
        SessionSchoolsJson = SessionSchoolsJson,
    };

    public RouteToSelectStatusToUpdateViewModelAsyncTests()
    {
        _currentUserProvider
            .GetUserEstablishmentAsync()
            .Returns(new SqlEstablishmentDtoBuilder().WithId(TrustEstablishmentId).Build());
        _currentUserProvider
            .GetGroupSchoolsAsync()
            .Returns(
                new List<SelectedEstablishmentDataModel> { _oakfieldPrimary, _riverbankPrimary }
            );
        _contentfulService.GetSectionBySlugAsync(SectionSlug).Returns(_section);
        _recommendationService
            .GetRecommendationsByContentfulReferencesAsync(Arg.Any<IEnumerable<string>>())
            .Returns([
                new SqlRecommendationDto { Id = 1, ContentfulSysId = RecommendationChunkId },
            ]);
        _groupService
            .GetLatestGroupEstablishmentRecommendationHistoryByRecommendationRef(
                TrustEstablishmentId,
                RecommendationChunkId
            )
            .Returns(new EstablishmentHistories());
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenViewModelIsNull_ReturnsSelectSchoolsToUpdateStatusView()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        var result = await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            new TestController(),
            SectionSlug,
            RecommendationSlug
        );

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("GroupsSelectSchoolsToUpdateStatus", view.ViewName);
        Assert.IsType<GroupsSelectSchoolsToUpdateStatusViewModel>(view.Model);
    }

    [Theory]
    [MemberData(nameof(NoSelectedSchools))]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenNoSchoolsAreSelected_ReturnsSelectSchoolsToUpdateStatusView(
        string? sessionSchoolsJson
    )
    {
        // Arrange
        _viewModel.SessionSchoolsJson = sessionSchoolsJson;
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        var result = await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            new TestController(),
            SectionSlug,
            RecommendationSlug,
            _viewModel
        );

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("GroupsSelectSchoolsToUpdateStatus", view.ViewName);
        Assert.IsType<GroupsSelectSchoolsToUpdateStatusViewModel>(view.Model);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenSectionIsMissing_ThrowsContentfulDataUnavailableException()
    {
        // Arrange
        _contentfulService
            .GetSectionBySlugAsync(SectionSlug)
            .Returns((QuestionnaireSectionEntry)null!);
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ContentfulDataUnavailableException>(() =>
            systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
                new TestController(),
                SectionSlug,
                RecommendationSlug,
                _viewModel
            )
        );
        Assert.Contains(SectionSlug, exception.Message);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenRecommendationSlugIsNotInSection_ThrowsContentfulDataUnavailableException()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ContentfulDataUnavailableException>(() =>
            systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
                new TestController(),
                SectionSlug,
                "unknown-recommendation-slug",
                _viewModel
            )
        );
        Assert.Contains("unknown-recommendation-slug", exception.Message);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenSchoolsAreSelected_ReturnsSelectStatusView()
    {
        // Arrange
        var controller = new TestController();
        controller.RouteData.Values["categorySlug"] = CategorySlug;
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        var result = await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            controller,
            SectionSlug,
            RecommendationSlug,
            _viewModel
        );

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("GroupsSelectStatusToUpdate", view.ViewName);
        var viewModel = Assert.IsType<GroupsSelectStatusToUpdateViewModel>(view.Model);
        Assert.Same(_section, viewModel.Section);
        Assert.Same(_section.CoreRecommendations.Single(), viewModel.CurrentChunk);
        Assert.Equal(SectionSlug, viewModel.SectionSlug);
        Assert.Equal(CategorySlug, viewModel.CategorySlug);
        Assert.Equal(
            "Select status for recommendation",
            controller.ViewData[StatePassingMechanismConstants.Title]
        );
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenSchoolsAreSelected_RestoresSelectedSchoolsFromViewModel()
    {
        // Arrange
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            new TestController(),
            SectionSlug,
            RecommendationSlug,
            _viewModel
        );

        // Assert
        await _currentUserProvider.Received(1).SetSelectedSchoolsAsync(_viewModel);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenRestoringSelectedSchoolsFails_PropagatesExceptionWithoutChangingSubmissions()
    {
        // Arrange
        var exception = new InvalidOperationException("not in group");
        _currentUserProvider.SetSelectedSchoolsAsync(_viewModel).ThrowsAsync(exception);
        var systemUnderTest = CreateSystemUnderTest();

        // Act & Assert
        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
                new TestController(),
                SectionSlug,
                RecommendationSlug,
                _viewModel
            )
        );
        Assert.Same(exception, thrown);
        await _submissionService
            .DidNotReceiveWithAnyArgs()
            .SetSubmissionInaccessibleAsync(default, default!);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenSchoolsAreSelected_SetsStatusOptionsFromEveryRecommendationStatus()
    {
        // Arrange
        var expectedStatusOptions = new Dictionary<RecommendationStatus, string>
        {
            [RecommendationStatus.NotStarted] = "Not\u00A0started",
            [RecommendationStatus.InProgress] = "In\u00A0progress",
            [RecommendationStatus.Complete] = "Complete",
        };
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            new TestController(),
            SectionSlug,
            RecommendationSlug,
            _viewModel
        );

        // Assert
        Assert.Equal(expectedStatusOptions, _viewModel.StatusOptions);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenSelectedSchoolHasInProgressSubmission_SetsSubmissionInaccessible()
    {
        // Arrange
        _currentUserProvider
            .GetSelectedSchools()
            .Returns(new List<SelectedEstablishmentDataModel> { _oakfieldPrimary });
        _submissionService
            .GetLatestSubmissionResponsesModel(11, _section, (SubmissionStatus?)null)
            .Returns(new SubmissionResponsesModel(1, []) { Status = SubmissionStatus.InProgress });
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            new TestController(),
            SectionSlug,
            RecommendationSlug,
            _viewModel
        );

        // Assert
        await _submissionService.Received(1).SetSubmissionInaccessibleAsync(11, SectionId);
    }

    [Fact]
    public async Task RouteToSelectStatusToUpdateViewModelAsync_WhenSelectedSchoolHasNoInProgressSubmission_DoesNotSetSubmissionInaccessible()
    {
        // Arrange
        _currentUserProvider
            .GetSelectedSchools()
            .Returns(new List<SelectedEstablishmentDataModel> { _oakfieldPrimary });
        _submissionService
            .GetLatestSubmissionResponsesModel(11, _section, (SubmissionStatus?)null)
            .Returns(
                new SubmissionResponsesModel(1, []) { Status = SubmissionStatus.CompleteReviewed }
            );
        var systemUnderTest = CreateSystemUnderTest();

        // Act
        await systemUnderTest.RouteToSelectStatusToUpdateViewModelAsync(
            new TestController(),
            SectionSlug,
            RecommendationSlug,
            _viewModel
        );

        // Assert
        await _submissionService
            .DidNotReceiveWithAnyArgs()
            .SetSubmissionInaccessibleAsync(default, default!);
    }
}
