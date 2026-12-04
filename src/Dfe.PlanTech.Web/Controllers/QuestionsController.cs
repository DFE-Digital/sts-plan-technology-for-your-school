using Dfe.PlanTech.Application.Providers.Interfaces;
using Dfe.PlanTech.Web.Attributes;
using Dfe.PlanTech.Web.ViewBuilders.Interfaces;
using Dfe.PlanTech.Web.ViewModels.Inputs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dfe.PlanTech.Web.Controllers;

[Authorize]
[Route("/")]
public class QuestionsController : BaseController<QuestionsController>
{
    public const string Controller = "Questions";

    public const string GetQuestionBySlugAction = "GetQuestionBySlug";
    public const string GetContinueSelfAssessmentAction = "GetContinueSelfAssessmentPage";

    private readonly IQuestionsViewBuilder _questionsViewBuilder;
    private readonly ICurrentUserProvider _currentUser;

    public QuestionsController(
        ILogger<QuestionsController> logger,
        ICurrentUserProvider currentUser,
        IQuestionsViewBuilder questionsViewBuilder
    )
        : base(logger)
    {
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _questionsViewBuilder = questionsViewBuilder
            ?? throw new ArgumentNullException(nameof(questionsViewBuilder));
    }

    [HttpGet(
        "{categorySlug}/{sectionSlug}/self-assessment/{questionSlug}",
        Name = GetQuestionBySlugAction
    )]
    public async Task<IActionResult> GetQuestionBySlug(
        string categorySlug,
        string sectionSlug,
        string questionSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(questionSlug);

        return await _questionsViewBuilder.RouteBySlugAndQuestionAsync(
            this,
            categorySlug,
            sectionSlug,
            questionSlug
        );
    }

    [LogInvalidModelState]
    [HttpGet("{categorySlug}/{sectionSlug}/self-assessment", Name = "GetInterstitialPage")]
    public async Task<IActionResult> GetInterstitialPage(string categorySlug, string sectionSlug)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return await _questionsViewBuilder.RouteToInterstitialPage(this, categorySlug, sectionSlug);
    }

    [LogInvalidModelState]
    [HttpGet("question/preview/{questionId}")]
    public async Task<IActionResult> GetQuestionPreviewById(string questionId)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(questionId);

        return await _questionsViewBuilder.RouteByQuestionId(this, questionId);
    }

    [LogInvalidModelState]
    [HttpGet("{categorySlug}/{sectionSlug}/self-assessment/next-question")]
    public async Task<IActionResult> GetNextUnansweredQuestion(
        string categorySlug,
        string sectionSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return await _questionsViewBuilder.RouteToNextUnansweredQuestion(
            this,
            categorySlug,
            sectionSlug
        );
    }

    [HttpGet(
        "{categorySlug}/{sectionSlug}/self-assessment/continue-previous",
        Name = "ContinuePreviousAssessment"
    )]
    public async Task<IActionResult> ContinuePreviousAssessment(
        string categorySlug,
        string sectionSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return await _questionsViewBuilder.ContinuePreviousAssessment(
            this,
            categorySlug,
            sectionSlug
        );
    }

    [LogInvalidModelState]
    [HttpGet(
        "{categorySlug}/{sectionSlug}/self-assessment/restart",
        Name = "RestartSelfAssessment"
    )]
    public async Task<IActionResult> RestartSelfAssessment(
        string categorySlug,
        string sectionSlug,
        bool isObsoleteSubmissionFlow
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return await _questionsViewBuilder.RestartSelfAssessment(
            this,
            categorySlug,
            sectionSlug,
            isObsoleteSubmissionFlow
        );
    }

    [HttpGet(
        "{categorySlug}/{sectionSlug}/self-assessment/continue",
        Name = "GetContinueSelfAssessmentPage"
    )]
    public async Task<IActionResult> GetContinueSelfAssessment(
        string categorySlug,
        string sectionSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return await _questionsViewBuilder.RouteToContinueSelfAssessmentPage(
            this,
            categorySlug,
            sectionSlug
        );
    }

    [LogInvalidModelState]
    [HttpPost("{categorySlug}/{sectionSlug}/self-assessment/{questionSlug}")]
    public async Task<IActionResult> SubmitAnswer(
        string categorySlug,
        string sectionSlug,
        string questionSlug,
        SubmitAnswerInputViewModel answerViewModel
    )
    {
        await _currentUser.SetSelectedSchoolsAsync(answerViewModel);

        return await _questionsViewBuilder.SubmitAnswerAndRedirect(
            this,
            answerViewModel,
            categorySlug,
            sectionSlug,
            questionSlug
        );
    }
}
