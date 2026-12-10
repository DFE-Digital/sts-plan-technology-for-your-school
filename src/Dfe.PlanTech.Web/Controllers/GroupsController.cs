using Dfe.PlanTech.Application.Providers.Interfaces;
using Dfe.PlanTech.Core.Constants;
using Dfe.PlanTech.Core.Enums;
using Dfe.PlanTech.Core.Models;
using Dfe.PlanTech.Web.Validators.Interfaces;
using Dfe.PlanTech.Web.ViewBuilders.Interfaces;
using Dfe.PlanTech.Web.ViewModels;
using Dfe.PlanTech.Web.ViewModels.Inputs;
using Microsoft.AspNetCore.Mvc;

namespace Dfe.PlanTech.Web.Controllers;

[Route("/")]
public class GroupsController : BaseController<GroupsController>
{
    public const string GetSelectASchoolAction = "GetSelectASchoolView";
    public const string GetSelectASchoolToUpdateStatusAction = "GetSelectASchoolToUpdateStatusView";
    public const string GetSelectStatusToUpdateAction = "GetSelectStatusToUpdateView";
    public const string GetSelectASelfAssessmentAction = "GetSelectASelfAssessment";
    public const string GetSelectSchoolsToAssessAction = "GetSelectSchoolsToAssessView";
    public const string SubmitSchoolsSelectionAction = "SubmitSelectedSchoolsToAssess";
    public const string SubmitSchoolsUpdateStatusSelectionAction =
        "SubmitSelectedSchoolsToUpdateStatus";
    public const string UpdateSelectedSchoolStatusRoute = "UpdateSelectedSchoolsStatus";

    public const string GetMatStandardsListAction = "GetMatStandardsList";
    public const string GetMatRecommendationsLandingAction = "GetMatRecommendationsLanding";

    private readonly ICurrentUserProvider _currentUser;
    private readonly IGroupsViewBuilder _groupsViewBuilder;
    private readonly IGroupSelectSchoolsToAssessValidator _groupSelectSchoolsToAssessValidator;
    private readonly IGroupSelectSchoolsToUpdateStatusValidator _groupSelectSchoolsToUpdateStatusValidator;
    private readonly IPagesViewBuilder _pagesViewBuilder;

    public GroupsController(
        ILogger<GroupsController> logger,
        ICurrentUserProvider currentUser,
        IGroupsViewBuilder groupsViewBuilder,
        IGroupSelectSchoolsToAssessValidator groupSelectSchoolsToAssessValidator,
        IGroupSelectSchoolsToUpdateStatusValidator groupSelectSchoolsToUpdateStatusValidator,
        IPagesViewBuilder pagesViewBuilder
    )
        : base(logger)
    {
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _groupsViewBuilder = groupsViewBuilder
            ?? throw new ArgumentNullException(nameof(groupsViewBuilder));
        _groupSelectSchoolsToAssessValidator = groupSelectSchoolsToAssessValidator
            ?? throw new ArgumentNullException(nameof(groupSelectSchoolsToAssessValidator));
        _groupSelectSchoolsToUpdateStatusValidator = groupSelectSchoolsToUpdateStatusValidator
            ?? throw new ArgumentNullException(nameof(groupSelectSchoolsToUpdateStatusValidator));

        _pagesViewBuilder = pagesViewBuilder
            ?? throw new ArgumentNullException(nameof(pagesViewBuilder));
    }

    [HttpGet(
        $"{UrlConstants.TrustSlug}/{UrlConstants.GroupsSelectionPageSlug}",
        Name = GetSelectASchoolAction
    )]
    public async Task<IActionResult> GetSelectASchoolView()
    {
        _currentUser.ClearSelectedSchools();

        return await _groupsViewBuilder.RouteToSelectASchoolViewModelAsync(this);
    }

    [HttpGet(
        $"{UrlConstants.TrustSlug}/{UrlConstants.GroupSelfAssessmentSelectionSlug}",
        Name = GetSelectASelfAssessmentAction
    )]
    public async Task<IActionResult> GetSelectASelfAssessment()
    {
        _currentUser.ClearSelectedSchools();

        return await _groupsViewBuilder.RouteToSelectASelfAssessmentViewModelAsync(this);
    }

    [HttpGet($"{UrlConstants.TrustSlug}/standards", Name = GetMatStandardsListAction)]
    public async Task<IActionResult> GetMatStandardsList()
    {
        return await _groupsViewBuilder.RouteToMatStandardsListAsync(this);
    }

    [HttpGet(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}/{{sectionSlug}}/self-assessment/{UrlConstants.GroupsSelectSchoolsToAssessSlug}",
        Name = GetSelectSchoolsToAssessAction
    )]
    public async Task<IActionResult> GetSelectSchoolsToAssessView(string sectionSlug)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        return await _groupsViewBuilder.RouteToSelectSchoolsToAssessViewModelAsync(
            this,
            sectionSlug
        );
    }

    [HttpGet(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}/{{sectionSlug}}/{{recommendationSlug}}/{UrlConstants.GroupsSelectSchoolsToUpdateStatusSlug}",
        Name = GetSelectASchoolToUpdateStatusAction
    )]
    public async Task<IActionResult> GetSelectSchoolsToUpdateView(
        string sectionSlug,
        string recommendationSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(recommendationSlug);

        return await _groupsViewBuilder.RouteToSelectSchoolsToUpdateStatusViewModelAsync(
            this,
            sectionSlug,
            recommendationSlug
        );
    }

    [HttpGet(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}/{{sectionSlug}}/{{recommendationSlug}}/{UrlConstants.GroupsSelectStatusToUpdateSlug}",
        Name = GetSelectStatusToUpdateAction
    )]
    public async Task<IActionResult> GetSelectStatusView(
        string sectionSlug,
        string recommendationSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(recommendationSlug);

        return await _groupsViewBuilder.RouteToSelectStatusToUpdateViewModelAsync(
            this,
            sectionSlug,
            recommendationSlug
        );
    }

    // TODO: I think we can remove this
    [HttpGet($"{UrlConstants.TrustSlug}/select-school-and-redirect")]
    public async Task<IActionResult> SelectSchoolAndRedirect(
        string categorySlug,
        int schoolId,
        string schoolUrn,
        string schoolName
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(categorySlug);

        await _groupsViewBuilder.RecordGroupSelectionAsync(schoolId, schoolUrn, schoolName);

        _currentUser.ClearSelectedSchools();

        // Note from Drew: I don't think this method is used any more.
        // Even if it is, I don't think it should be. Setting the ID to -1
        // will cause it to fail, so we'll find out in testing whether it is.
        var selectedEstablishment = new SelectedEstablishmentDataModel
        {
            EstablishmentId = -1,
            Name = schoolName,
            Urn = schoolUrn,
        };
        await _currentUser.SetSelectedSchoolsAsync([selectedEstablishment]);

        return RedirectToAction(nameof(GetMatRecommendationsLanding), new { categorySlug });
    }

    [HttpPost(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}/{{sectionSlug}}/self-assessment/{UrlConstants.GroupsSelectSchoolsToAssessSlug}",
        Name = SubmitSchoolsSelectionAction
    )]
    public async Task<IActionResult> SubmitSelectedSchoolsToAssess(
        GroupsSelectSchoolsToAssessViewModel viewModel,
        string sectionSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);

        await _groupSelectSchoolsToAssessValidator.ValidateSelectionAsync(viewModel, ModelState);

        if (!ModelState.IsValid)
        {
            return await _groupsViewBuilder.RouteToSelectSchoolsToAssessViewModelAsync(
                this,
                sectionSlug,
                viewModel
            );
        }

        var result = await _groupsViewBuilder.SubmitSelectedSchoolsToAssessAndRedirect(
            this,
            sectionSlug,
            viewModel
        );

        return result;
    }

    [HttpPost(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}/{{sectionSlug}}/{{recommendationSlug}}/{UrlConstants.GroupsSelectSchoolsToUpdateStatusSlug}",
        Name = SubmitSchoolsUpdateStatusSelectionAction
    )]
    public async Task<IActionResult> SubmitSelectedSchoolsToUpdateStatus(
        GroupsSelectSchoolsToUpdateStatusViewModel viewModel,
        string sectionSlug,
        string recommendationSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(recommendationSlug);
        ArgumentNullException.ThrowIfNull(viewModel.SelectedSchoolsRefs);

        await _groupSelectSchoolsToUpdateStatusValidator.ValidateSelectionAsync(
            viewModel,
            ModelState
        );

        if (!ModelState.IsValid)
        {
            return await _groupsViewBuilder.RouteToSelectSchoolsToUpdateStatusViewModelAsync(
                this,
                sectionSlug,
                recommendationSlug,
                viewModel
            );
        }

        await _currentUser.SetSelectedSchoolsAsync(viewModel.SelectedSchoolsRefs);
        var selectedSchoolsJson = await _currentUser.GetSelectedSchoolsJson();

        var updateStatusVm = new GroupsSelectStatusToUpdateViewModel
        {
            SelectedStatusKey = RecommendationStatus.NotStarted,
            SessionSchoolsJson = selectedSchoolsJson,
        };

        return await _groupsViewBuilder.RouteToSelectStatusToUpdateViewModelAsync(
            this,
            sectionSlug,
            recommendationSlug,
            updateStatusVm
        );
    }

    [HttpPost(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}/{{sectionSlug}}/{{recommendationSlug}}/{UrlConstants.GroupsUpdateSchoolsStatus}",
        Name = UpdateSelectedSchoolStatusRoute
    )]
    public async Task<IActionResult> UpdateSelectedSchoolsStatus(
        [FromForm] GroupRecommendationInputViewModel inputViewModel,
        string sectionSlug,
        string recommendationSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(recommendationSlug);
        if (!ModelState.IsValid)
        {
            return await _groupsViewBuilder.RouteToSelectSchoolsToUpdateStatusViewModelAsync(
                this,
                sectionSlug,
                recommendationSlug
            );
        }

        await _currentUser.SetSelectedSchoolsAsync(inputViewModel);

        return await _groupsViewBuilder.UpdateSchoolsRecommendationStatusAsync(
            this,
            sectionSlug,
            recommendationSlug,
            inputViewModel
        );
    }

    [HttpGet(
        $"school/{{categorySlug}}/{{sectionSlug}}/self-assessment/{UrlConstants.ViewAnswersSlug}"
    )]
    public async Task<IActionResult> ViewInProgressAnswers(
        string categorySlug,
        string sectionSlug,
        string schoolUrn
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(schoolUrn);

        return await _groupsViewBuilder.RouteToViewInProgressAnswers(
            this,
            categorySlug,
            sectionSlug,
            schoolUrn
        );
    }

    [HttpPost($"{UrlConstants.TrustSlug}/{UrlConstants.GroupsSelectionPageSlug}")]
    public async Task<IActionResult> SelectSchool(string schoolUrn, string schoolName)
    {
        await _currentUser.SetFocusedEstablishmentAsync(schoolUrn, schoolName);
        var focusedSchool = await _currentUser.GetFocusedSchoolAsync();

        await _groupsViewBuilder.RecordGroupSelectionAsync(
            focusedSchool!.EstablishmentId,
            focusedSchool!.Urn,
            focusedSchool!.Name
        );

        return Redirect(UrlConstants.HomePage);
    }

    [HttpGet(
        $"{UrlConstants.TrustSlug}/{{categorySlug}}",
        Name = GetMatRecommendationsLandingAction
    )]
    public async Task<IActionResult> GetMatRecommendationsLanding(string categorySlug)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);

        return await _pagesViewBuilder.RouteToMatCategoryLandingPageAsync(this, categorySlug);
    }
}
