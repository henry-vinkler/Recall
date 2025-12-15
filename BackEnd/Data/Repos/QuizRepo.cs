using Microsoft.EntityFrameworkCore;
using RecallApi.Dtos;
using RecallApi.Mappers;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Data.Repos;

public class QuizRepo(DataContext context)
{
    private readonly DataContext _context = context;

    public async Task<Quiz?> GetByIdAsync(Guid id)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions.OrderBy(qu => qu.OrderNo))
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id && q.DeletedAt == null);

        return quiz;
    }

    public async Task<bool> ExistsAsync(Guid id) =>
        await _context.Quizzes.AnyAsync(q => q.Id == id && q.DeletedAt == null);

    public async Task<IEnumerable<Quiz>> GetAllAsync(Guid? quizSourceId)
    {
        var query = _context.Quizzes
            .Include(q => q.Questions.OrderBy(qu => qu.OrderNo))
                .ThenInclude(q => q.Answers)
            .Where(q => q.DeletedAt == null && q.IsActive == true)
            .AsNoTracking();

        if (quizSourceId.HasValue)
        {
            query = query.Where(q => q.QuizSourceId == quizSourceId.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<QuizDto> CreateQuizAsync(Quiz quiz)
    {
        ValidateQuizData(quiz);
        await ToggleInactiveVariantsAsync(quiz.QuizSourceId, quiz.Variant);

        Guid quizId = Guid.NewGuid();
        quiz.Id = quizId;

        if (string.IsNullOrEmpty(quiz.Title))
        {
            quiz.Title = $"Quiz for {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
        }
        var baseSlug = SlugHelper.GenerateSlug(quiz.Title);
        quiz.Slug = $"{baseSlug}-{quizId.ToString()[..8]}";

        quiz.CreatedAt = DateTime.UtcNow;
        quiz.UpdatedAt = null;

        var questions = CreateQuestionsFromData(quiz.Questions, quizId);
        quiz.Questions = questions;

        await _context.AddAsync(quiz);
        await _context.SaveChangesAsync();
        return quiz.ToQuizDto();
    }

    public async Task<Quiz> UpdateQuizAsync(Quiz quiz)
    {
        ValidateQuizData(quiz);

        await _context.Questions
            .Where(q => q.QuizId == quiz.Id)
            .ExecuteDeleteAsync();

        var quizToUpdate = await _context.Quizzes
            .FirstOrDefaultAsync(q => q.Id == quiz.Id) ?? throw new KeyNotFoundException($"Quiz with ID {quiz.Id} not found");

        quizToUpdate.Title = !string.IsNullOrEmpty(quiz.Title)
            ? quiz.Title
            : quizToUpdate.Title;
        quizToUpdate.UpdatedAt = DateTime.UtcNow;

        var newQuestions = CreateQuestionsFromData(quiz.Questions, quiz.Id);
        await _context.Questions.AddRangeAsync(newQuestions);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(quiz.Id)
            ?? throw new InvalidOperationException("Failed to retrieve updated quiz");
    }

    private static void ValidateQuizData(Quiz quizData)
    {
        if (quizData.Questions == null || quizData.Questions.Count == 0)
        {
            throw new ArgumentException("Quiz must have at least one question");
        }

        foreach (var question in quizData.Questions)
        {
            if (string.IsNullOrWhiteSpace(question.Text))
            {
                throw new ArgumentException("Question text cannot be empty");
            }

            if (question.Answers == null || question.Answers.Count < 2)
            {
                throw new ArgumentException("Each question must have at least 2 answers");
            }

            if (!question.Answers.Any(a => a.IsCorrect))
            {
                throw new ArgumentException($"Question '{question.Text}' must have at least one correct answer");
            }
        }
    }

    public static List<Question> CreateQuestionsFromData(ICollection<Question> questionData, Guid quizId, bool isNew = false)
    {
        var questions = new List<Question>();

        foreach (var question in questionData)
        {
            var newQuestion = new Question
            {
                Id = isNew ? Guid.NewGuid() : question.Id,
                Text = question.Text.Trim(),
                OrderNo = question.OrderNo,
                Explanation = question.Explanation.Trim(),
                QuizId = quizId
            };

            newQuestion.Answers = question.Answers.Select(a => new Answer
            {
                Id = isNew ? Guid.NewGuid() : a.Id,
                Text = a.Text.Trim(),
                IsCorrect = a.IsCorrect,
                QuestionId = newQuestion.Id
            }).ToList();

            questions.Add(newQuestion);
        }

        return questions;
    }

    public async Task<QuizAttemptDto?> TakeQuizAsync(Guid quizId)
    {
        var quiz = await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions.OrderBy(qu => qu.OrderNo))
                .ThenInclude(q => q.Answers)
            .SingleOrDefaultAsync(q => q.Id == quizId && q.DeletedAt == null);

        if (quiz is null) return null;
        return quiz.ToQuizAttemptDto();
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null) return false;

        quiz.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetVariantAsync(Guid quizSourceId)
    {
        var maxVariant = await _context.Quizzes
            .AsNoTracking()
            .Where(q => q.QuizSourceId == quizSourceId)
            .Select(q => q.Variant)
            .MaxAsync(q => (int?)q);

        return maxVariant ?? 0;
    }

    private async Task ToggleInactiveVariantsAsync(Guid quizSourceId, int variant) =>
        await _context.Quizzes
            .Where(q => q.QuizSourceId == quizSourceId && q.Variant == variant)
            .ExecuteUpdateAsync(setters => setters.SetProperty(q => q.IsActive, false));
}
