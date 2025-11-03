using Microsoft.EntityFrameworkCore;
using RecallApi.Dtos;
using RecallApi.Mappers;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Data.Repos;

public class QuizRepo(DataContext context)
{
    private readonly DataContext _context = context;

    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);

    public async Task<IEnumerable<Quiz>> GetAllAsync(Guid? quizSourceId)
    {
        var query = _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .AsNoTracking();

        if (quizSourceId.HasValue)
        {
            query = query.Where(q => q.QuizSourceId == quizSourceId.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<Quiz> CreateQuizAsync(Quiz quiz)
    {
        ValidateQuizData(quiz);

        quiz.Id = Guid.NewGuid();

        if (string.IsNullOrEmpty(quiz.Title))
        {
            quiz.Title = $"Quiz for {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
        }

        var baseSlug = SlugHelper.GenerateSlug(quiz.Title);
        quiz.Slug = $"{baseSlug}-{quiz.Id.ToString()[..8]}";

        quiz.CreatedAt = DateTime.UtcNow;
        quiz.UpdatedAt = null;

        var questions = CreateQuestionsFromData(quiz.Questions, quiz.Id);
        quiz.Questions = questions;

        await _context.AddAsync(quiz);
        await _context.SaveChangesAsync();
        return quiz;
    }

    public async Task<Quiz> UpdateQuizAsync(Quiz quiz)
    {
        var existingQuiz = await _context.Quizzes
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == quiz.Id) ?? throw new KeyNotFoundException($"Quiz with ID {quiz.Id} not found");

        ValidateQuizData(quiz);

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.Questions
                .Where(q => q.QuizId == quiz.Id)
                .ExecuteDeleteAsync();

            var quizToUpdate = await _context.Quizzes
                .FirstOrDefaultAsync(q => q.Id == quiz.Id) ?? throw new KeyNotFoundException($"Quiz with ID {quiz.Id} not found");
            quizToUpdate.Title = !string.IsNullOrEmpty(quiz.Title)
                ? quiz.Title
                : quizToUpdate.Title;
            quizToUpdate.UpdatedAt = DateTime.UtcNow;

            var newQuestions = CreateQuestionsFromData(quiz.Questions, quiz.Id, isNew: false);
            await _context.Questions.AddRangeAsync(newQuestions);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(quiz.Id)
                ?? throw new InvalidOperationException("Failed to retrieve updated quiz");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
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

    private static List<Question> CreateQuestionsFromData(ICollection<Question> questionData, Guid quizId, bool isNew = true)
    {
        var questions = new List<Question>();

        foreach (var question in questionData)
        {
            var newQuestion = new Question
            {
                Id = isNew ? Guid.NewGuid() : question.Id,
                Text = question.Text.Trim(),
                QuizId = quizId,
                Answers = question.Answers.Select(a => new Answer
                {
                    Id = isNew ? Guid.NewGuid() : a.Id,
                    Text = a.Text.Trim(),
                    IsCorrect = a.IsCorrect
                }).ToList()
            };
            questions.Add(newQuestion);
        }

        return questions;
    }

    public async Task<bool?> IsAnswerCorrectAsync(Guid questionId, Guid answerId)
    {
        var row = await _context.Answers
            .AsNoTracking()
            .Where(a => a.Id == answerId && a.QuestionId == questionId)
            .Select(a => (bool?)a.IsCorrect)
            .SingleOrDefaultAsync();

        return row;
    }

    public async Task<QuizDto?> GetStudentQuizDtoByIdAsync(Guid quizId)
    {
        var quiz = await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .SingleOrDefaultAsync(q => q.Id == quizId);

        if (quiz is null) return null;
        return quiz.ToQuizDto();
    }
}