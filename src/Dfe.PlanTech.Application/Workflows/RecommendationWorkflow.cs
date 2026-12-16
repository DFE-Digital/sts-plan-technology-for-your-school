using Dfe.PlanTech.Application.Workflows.Interfaces;
using Dfe.PlanTech.Core.Contentful.Models;
using Dfe.PlanTech.Core.DataTransferObjects.Sql;
using Dfe.PlanTech.Core.Enums;
using Dfe.PlanTech.Data.Sql.Entities;
using Dfe.PlanTech.Data.Sql.Interfaces;

namespace Dfe.PlanTech.Application.Workflows;

public class RecommendationWorkflow(
    IEstablishmentRecommendationHistoryRepository establishmentRecommendationHistoryRepository,
    IQuestionRepository questionRepository,
    IRecommendationRepository recommendationRepository,
    IStoredProcedureRepository storedProcedureRepository
) : IRecommendationWorkflow
{
    private readonly IEstablishmentRecommendationHistoryRepository _establishmentRecommendationHistoryRepository =
        establishmentRecommendationHistoryRepository
        ?? throw new ArgumentNullException(nameof(establishmentRecommendationHistoryRepository));
    private readonly IQuestionRepository _questionRepository = questionRepository
        ?? throw new ArgumentNullException(nameof(questionRepository));
    private readonly IRecommendationRepository _recommendationRepository = recommendationRepository
        ?? throw new ArgumentNullException(nameof(recommendationRepository));
    private readonly IStoredProcedureRepository _storedProcedureRepository =
        storedProcedureRepository
        ?? throw new ArgumentNullException(nameof(storedProcedureRepository));

    public async Task<SqlEstablishmentRecommendationHistoryDto?> GetLatestRecommendationStatusAsync(
        string recommendationContentfulReference,
        int establishmentId
    )
    {
        var recommendation =
            await _recommendationRepository.GetLatestRecommendationByContentfulReferenceAsync(
                recommendationContentfulReference
            );
        if (recommendation == null)
        {
            return null;
        }

        var latestHistoryForRecommendation =
            await _establishmentRecommendationHistoryRepository.GetLatestRecommendationHistoryAsync(
                establishmentId,
                recommendation.Id
            );

        return latestHistoryForRecommendation?.AsDto();
    }

    public async Task<
        IEnumerable<SqlEstablishmentRecommendationHistoryDto>
    > GetRecommendationHistoryAsync(string recommendationContentfulReference, int establishmentId)
    {
        var recommendation =
            await _recommendationRepository.GetLatestRecommendationByContentfulReferenceAsync(
                recommendationContentfulReference
            );
        if (recommendation == null)
        {
            return [];
        }

        var latestHistoryForRecommendation =
            await _establishmentRecommendationHistoryRepository.GetRecommendationHistoryByEstablishmentIdAndRecommendationIdAsync(
                establishmentId,
                recommendation.Id
            );

        return latestHistoryForRecommendation.Select(lhfr => lhfr.AsDto());
    }

    public async Task<
        Dictionary<string, SqlEstablishmentRecommendationHistoryDto>
    > GetLatestRecommendationStatusesByEstablishmentIdAsync(int establishmentId)
    {
        var recommendationHistoryEntities =
            await _establishmentRecommendationHistoryRepository.GetRecommendationHistoryByEstablishmentIdAsync(
                establishmentId
            );

        return recommendationHistoryEntities
            .GroupBy(rhe => rhe.Recommendation.ContentfulRef)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(g => g.DateCreated).First().AsDto()
            );
    }

    public async Task UpdateRecommendationStatusAsync(
        string recommendationContentfulReference,
        int establishmentId,
        int userId,
        RecommendationStatus newStatus,
        string? noteText = null,
        int? matEstablishmentId = null
    )
    {
        // Get the recommendation by ContentfulRef to get its ID
        var recommendation =
            await _recommendationRepository.GetLatestRecommendationByContentfulReferenceAsync(
                recommendationContentfulReference
            )
            ?? throw new InvalidOperationException(
                $"Recommendation with ContentfulRef '{recommendationContentfulReference}' not found"
            );

        // Get current status, to use it as the new previous status
        var currentStatus = await GetLatestRecommendationStatusAsync(
            recommendationContentfulReference,
            establishmentId
        );
        var previousStatus = currentStatus?.NewStatus;

        await _establishmentRecommendationHistoryRepository.UpdateRecommendationStatusAsync(
            establishmentId,
            recommendation.Id,
            userId,
            matEstablishmentId,
            previousStatus,
            newStatus,
            noteText ?? string.Empty
        );
    }

    public async Task UpdateEstablishmentsRecommendationStatusAsync(
        string recommendationContentfulReference,
        IEnumerable<int> establishmentIds,
        int userId,
        RecommendationStatus newStatus,
        string? noteText = null,
        int? matEstablishmentId = null,
        int? responseId = null
    )
    {
        var distinctEstablishmentIds = establishmentIds.Distinct().ToArray();

        if (distinctEstablishmentIds.Length == 0)
        {
            return;
        }

        // Get the recommendation once
        var recommendation =
            await _recommendationRepository.GetLatestRecommendationByContentfulReferenceAsync(
                recommendationContentfulReference
            )
            ?? throw new InvalidOperationException(
                $"Recommendation with ContentfulRef '{recommendationContentfulReference}' not found"
            );

        // Get the latest recommendation history for all establishments in one query
        var latestHistories =
            await _establishmentRecommendationHistoryRepository.GetLatestRecommendationHistoriesAsync(
                distinctEstablishmentIds,
                recommendation.Id
            );

        var latestHistoryByEstablishmentId = latestHistories.ToDictionary(
            history => history.EstablishmentId,
            history => history
        );

        // Build one new history record per establishment
        var histories = distinctEstablishmentIds
            .Select(establishmentId =>
            {
                latestHistoryByEstablishmentId.TryGetValue(establishmentId, out var latestHistory);

                return new EstablishmentRecommendationHistoryEntity()
                {
                    EstablishmentId = establishmentId,
                    RecommendationId = recommendation.Id,
                    UserId = userId,
                    MatEstablishmentId = matEstablishmentId,
                    ResponseId = responseId,
                    PreviousStatus = latestHistory?.NewStatus,
                    NewStatus = newStatus,
                    NoteText = noteText ?? string.Empty,
                    DateCreated = DateTime.UtcNow,
                };
            })
            .ToList();

        // AddRange + single SaveChanges
        await _establishmentRecommendationHistoryRepository.CreateRecommendationHistoriesAsync(
            histories
        );
    }

    public async Task<SqlFirstActivityForEstablishmentRecommendationDto?> GetFirstActivityForEstablishmentRecommendationAsync(
        int establishmentId,
        string recommendationContentfulReference
    )
    {
        var firstActivity =
            await _storedProcedureRepository.GetFirstActivityForEstablishmentRecommendationAsync(
                establishmentId,
                recommendationContentfulReference
            );

        return firstActivity?.AsDto();
    }

    public async Task<SqlRecommendationDto?> GetLatestRecommendationByContentfulReferenceAsync(
        string reference
    )
    {
        var recommendation =
            await _recommendationRepository.GetLatestRecommendationByContentfulReferenceAsync(
                reference
            );

        return recommendation?.AsDto();
    }

    public async Task<
        List<SqlRecommendationDto>
    > GetLatestRecommendationsByContentfulReferencesAsync(IEnumerable<string> references)
    {
        var recommendations =
            await _recommendationRepository.GetLatestRecommendationsByContentfulReferencesAsync(
                references
            );

        return recommendations.Select(r => r.AsDto()).ToList();
    }

    public async Task UpdateRecommendationsForSectionAsync(QuestionnaireSectionEntry section)
    {
        var coreRecommendations = section.CoreRecommendations;

        var questionRefs = coreRecommendations.Select(cr => cr.Question.Id);
        var questionDtos = await _questionRepository.GetLatestQuestionsByContentfulReferencesAsync(
            questionRefs
        );

        var recommendationEntryQuestionDtoMap = coreRecommendations.ToDictionary(
            cr => cr.Id,
            cr => questionDtos.Single(q => string.Equals(q.ContentfulRef, cr.Question.Id))
        );

        var recommendationRefs = coreRecommendations.Select(cr => cr.Id);
        var recommendationDtos =
            await _recommendationRepository.GetLatestRecommendationsByContentfulReferencesAsync(
                recommendationRefs
            );

        var recommendationsToUpdate = new List<SqlRecommendationDto>();
        foreach (var coreRecommendation in coreRecommendations)
        {
            recommendationsToUpdate.Add(
                new SqlRecommendationDto
                {
                    ContentfulSysId = coreRecommendation.Id,
                    RecommendationText = coreRecommendation.Header,
                    QuestionId = recommendationEntryQuestionDtoMap[coreRecommendation.Id].Id,
                    QuestionContentfulRef = coreRecommendation.Question.Id,
                }
            );
        }

        await _recommendationRepository.UpsertRecommendationsAsync(recommendationsToUpdate);
    }
}
