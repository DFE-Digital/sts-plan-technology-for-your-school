using Dfe.PlanTech.Data.Sql.Entities;
using Dfe.PlanTech.Data.Sql.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dfe.PlanTech.Data.Sql.Repositories;

public class QuestionRepository(PlanTechDbContext dbContext) : IQuestionRepository
{
    protected readonly PlanTechDbContext _db = dbContext
        ?? throw new ArgumentNullException(nameof(dbContext));

    // Questions are versioned by inserting a new row per text change, so return only the
    // latest row per reference. Callers resolve a single recommendation via FirstOrDefault(),
    // which would otherwise pick an arbitrary version.
    public async Task<List<QuestionEntity>> GetLatestQuestionsByContentfulReferencesAsync(
        IEnumerable<string> references
    )
    {
        var questions = await _db
            .Questions.Where(q => references.Contains(q.ContentfulRef))
            .ToListAsync();

        var latestQuestions = questions
            .GroupBy(q => q.ContentfulRef)
            .Select(group => group.OrderByDescending(q => q.DateCreated).First())
            .ToList();

        return latestQuestions;
    }

    public async Task<int> GetOrCreateQuestionIdAsync(
        string questionContentfulId,
        string questionText
    )
    {
        var questionId = await _db
            .Questions.Where(q =>
                q.QuestionText == questionText && q.ContentfulRef == questionContentfulId
            )
            .Select(q => (int?)q.Id)
            .FirstOrDefaultAsync();

        if (questionId.HasValue)
        {
            return questionId.Value;
        }

        var question = new QuestionEntity
        {
            QuestionText = questionText,
            ContentfulRef = questionContentfulId,
        };

        await _db.Questions.AddAsync(question);
        await _db.SaveChangesAsync();

        return question.Id;
    }
}
