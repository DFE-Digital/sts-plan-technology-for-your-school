using Dfe.PlanTech.Application.Providers.Interfaces;
using Dfe.PlanTech.Core.Enums;
using Dfe.PlanTech.Web.Attributes;
using Dfe.PlanTech.Web.ViewBuilders.Interfaces;
using Dfe.PlanTech.Web.ViewModels.Inputs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dfe.PlanTech.Web.Controllers;

[LogInvalidModelState]
[Authorize]
[Route("/")]
public class RecommendationsController(
    ILogger<RecommendationsController> logger,
    ICurrentUserProvider currentUser,
    IRecommendationsViewBuilder recommendationsViewBuilder
) : BaseController<RecommendationsController>(logger)
{
    private readonly ICurrentUserProvider _currentUser = currentUser
        ?? throw new ArgumentNullException(nameof(currentUser));

    private readonly IRecommendationsViewBuilder _recommendationsViewBuilder =
        recommendationsViewBuilder
        ?? throw new ArgumentNullException(nameof(recommendationsViewBuilder));

    [HttpGet(
        "{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}",
        Name = "GetSingleRecommendation"
    )]
    public async Task<IActionResult> GetSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToSingleRecommendation(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug
        );
    }

    [HttpGet(
        "{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/print",
        Name = "PrintSingleRecommendation"
    )]
    public async Task<IActionResult> PrintSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToPrintSingle(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug
        );
    }

    [HttpGet(
        "{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/print-all",
        Name = "PrintAllRecommendations"
    )]
    public async Task<IActionResult> PrintAllRecommendations(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToPrintAll(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug
        );
    }

    [HttpGet(
        "{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/share",
        Name = "ShareSingleRecommendation"
    )]
    public async Task<IActionResult> ShareSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToShareRecommendationAsync(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug
        );
    }

    [HttpPost(
        "{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/share",
        Name = "ShareSingleRecommendation"
    )]
    public async Task<IActionResult> PostShareSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug,
        [FromForm] ShareByEmailInputViewModel inputModel
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToShareRecommendationAsync(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            inputModel
        );
    }

    [HttpPost("{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/update-status")]
    public async Task<IActionResult> UpdateRecommendationStatus(
        string categorySlug,
        string sectionSlug,
        string chunkSlug,
        [FromForm] SingleRecommendationInputViewModel inputModel
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        if (!ModelState.IsValid)
        {
            return await _recommendationsViewBuilder.RouteToSingleRecommendation(
                this,
                categorySlug,
                sectionSlug,
                chunkSlug
            );
        }

        await _currentUser.SetSelectedSchoolsAsync(inputModel);

        return await _recommendationsViewBuilder.UpdateRecommendationStatusAsync(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            inputModel
        );
    }

    [HttpGet(
        $"trust/{{categorySlug}}/{{sectionSlug}}/recommendations/{{chunkSlug}}",
        Name = "GetMatSingleRecommendation"
    )]
    public async Task<IActionResult> GetMatSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToSingleRecommendation(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            CategoryLandingContext.MAT
        );
    }

    [HttpGet(
        "trust/{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/print",
        Name = "PrintMatSingleRecommendation"
    )]
    public async Task<IActionResult> PrintMatSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToPrintSingle(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            CategoryLandingContext.MAT
        );
    }

    [HttpGet(
        "trust/{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/print-all",
        Name = "PrintMatAllRecommendations"
    )]
    public async Task<IActionResult> PrintMatAllRecommendations(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToPrintAll(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            CategoryLandingContext.MAT
        );
    }

    [HttpGet(
        "trust/{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/share",
        Name = "ShareMatSingleRecommendation"
    )]
    public async Task<IActionResult> ShareMatSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToShareRecommendationAsync(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            inputModel: null,
            context: CategoryLandingContext.MAT
        );
    }

    [HttpPost(
        "trust/{categorySlug}/{sectionSlug}/recommendations/{chunkSlug}/share",
        Name = "ShareMatSingleRecommendation"
    )]
    public async Task<IActionResult> PostShareMatSingleRecommendation(
        string categorySlug,
        string sectionSlug,
        string chunkSlug,
        [FromForm] ShareByEmailInputViewModel inputModel
    )
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(categorySlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(sectionSlug);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(chunkSlug);

        return await _recommendationsViewBuilder.RouteToShareRecommendationAsync(
            this,
            categorySlug,
            sectionSlug,
            chunkSlug,
            inputModel,
            CategoryLandingContext.MAT
        );
    }
}
