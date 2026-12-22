using Dfe.PlanTech.Application.Providers.Interfaces;
using Dfe.PlanTech.Core.Constants;
using Dfe.PlanTech.Core.Exceptions;
using Dfe.PlanTech.Web.Attributes;
using Dfe.PlanTech.Web.Handlers;
using Dfe.PlanTech.Web.ViewBuilders.Interfaces;
using Dfe.PlanTech.Web.ViewModels.Inputs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dfe.PlanTech.Web.Controllers;

[LogInvalidModelState]
[Authorize]
[Route("/")]
public class ReviewAnswersController(
    ILogger<ReviewAnswersController> logger,
    ICurrentUserProvider currentUser,
    IReviewAnswersViewBuilder reviewAnswersViewBuilder,
    ISelfAssessmentSummaryViewBuilder selfAssessmentSummaryViewBuilder,
    IUserJourneyMissingContentExceptionHandler userJourneyMissingContentExceptionHandler
) : BaseController<ReviewAnswersController>(logger)
{
    private readonly ICurrentUserProvider _currentUser = currentUser
        ?? throw new ArgumentNullException(nameof(currentUser));
    private readonly IReviewAnswersViewBuilder _reviewAnswersViewBuilder = reviewAnswersViewBuilder
        ?? throw new ArgumentNullException(nameof(reviewAnswersViewBuilder));
    private readonly ISelfAssessmentSummaryViewBuilder _selfAssessmentSummaryViewBuilder =
        selfAssessmentSummaryViewBuilder
        ?? throw new ArgumentNullException(nameof(selfAssessmentSummaryViewBuilder));
    private readonly IUserJourneyMissingContentExceptionHandler _userJourneyMissingContentExceptionHandler =
        userJourneyMissingContentExceptionHandler
        ?? throw new ArgumentNullException(nameof(userJourneyMissingContentExceptionHandler));

    [HttpGet($"{{categorySlug}}/{{sectionSlug}}/{UrlConstants.CheckAnswersSlug}")]
    public async Task<IActionResult> CheckAnswers(string categorySlug, string sectionSlug)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        try
        {
            var errorMessage = TempData[StatePassingMechanismConstants.ErrorMessage]?.ToString();
            return await _reviewAnswersViewBuilder.RouteToCheckAnswers(
                this,
                categorySlug,
                sectionSlug,
                errorMessage
            );
        }
        catch (UserJourneyMissingContentException userJourneyException)
        {
            return await _userJourneyMissingContentExceptionHandler.Handle(
                this,
                userJourneyException
            );
        }
    }

    [HttpGet($"{{categorySlug}}/{{sectionSlug}}/{UrlConstants.ViewAnswersSlug}")]
    public async Task<IActionResult> ViewAnswers(string categorySlug, string sectionSlug)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        try
        {
            var errorMessage = TempData[StatePassingMechanismConstants.ErrorMessage]?.ToString();
            return await _reviewAnswersViewBuilder.RouteToViewAnswers(
                this,
                categorySlug,
                sectionSlug,
                errorMessage
            );
        }
        catch (UserJourneyMissingContentException userJourneyException)
        {
            return await _userJourneyMissingContentExceptionHandler.Handle(
                this,
                userJourneyException
            );
        }
    }

    [HttpPost($"{{categorySlug}}/{{sectionSlug}}/{UrlConstants.ConfirmAnswersSlug}")]
    public async Task<IActionResult> ConfirmCheckAnswers(
        string categorySlug,
        string sectionSlug,
        ConfirmCheckAnswersInputViewModel inputModel
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        await _currentUser.SetSelectedSchoolsAsync(inputModel);

        return await _reviewAnswersViewBuilder.ConfirmCheckAnswers(this, categorySlug, sectionSlug);
    }

    [HttpGet("school/{categorySlug}/{sectionSlug}/self-assessment/summary")]
    public Task<IActionResult> GetSchoolSelfAssessmentSummary(
        string categorySlug,
        string sectionSlug
    )
    {
        return GetSelfAssessmentSummary(categorySlug, sectionSlug);
    }

    [HttpGet("trust/{categorySlug}/{sectionSlug}/self-assessment/summary")]
    public Task<IActionResult> GetTrustSelfAssessmentSummary(
        string categorySlug,
        string sectionSlug
    )
    {
        return GetSelfAssessmentSummary(categorySlug, sectionSlug);
    }

    private Task<IActionResult> GetSelfAssessmentSummary(string categorySlug, string sectionSlug)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return _selfAssessmentSummaryViewBuilder.RouteToSelfAssessmentSummary(
            this,
            categorySlug,
            sectionSlug
        );
    }
}
