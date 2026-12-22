using Dfe.PlanTech.Data.Sql.Entities;

namespace Dfe.PlanTech.Data.Sql.Interfaces;

public interface IQuestionRepository
{
    Task<int> GetOrCreateQuestionIdAsync(string questionContentfulId, string questionText);

    Task<List<QuestionEntity>> GetLatestQuestionsByContentfulReferencesAsync(
        IEnumerable<string> questionRefs
    );
}
