using Dfe.PlanTech.Core.DataTransferObjects.Sql;
using Dfe.PlanTech.Data.Sql.Entities;

namespace Dfe.PlanTech.Data.Sql.Interfaces;

public interface IRecommendationRepository
{
    Task<RecommendationEntity?> GetLatestRecommendationByContentfulReferenceAsync(string reference);

    Task<List<RecommendationEntity>> GetLatestRecommendationsByContentfulReferencesAsync(
        IEnumerable<string> references
    );

    Task<List<RecommendationEntity>> UpsertRecommendationsAsync(
        IEnumerable<SqlRecommendationDto> recommendationDtos
    );
}
