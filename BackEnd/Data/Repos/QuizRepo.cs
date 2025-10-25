using Microsoft.EntityFrameworkCore;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Data.Repos;

public class QuizRepo(DataContext context)
{
    private readonly DataContext _context = context;

    public async Task<Quiz?> GetByQuizSourceIdAsync(Guid quizSourceId) =>
        await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.QuizSourceId == quizSourceId);

    public async Task<Quiz> CreateAsync(Quiz quiz)
    {
        // Set proper IDs and metadata
        quiz.Id = Guid.NewGuid();

        // Generate title if not provided
        if (string.IsNullOrEmpty(quiz.Title))
        {
            quiz.Title = $"Quiz for {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
        }

        // Generate unique slug
        var baseSlug = SlugHelper.GenerateSlug(quiz.Title);
        quiz.Slug = $"{baseSlug}-{quiz.Id.ToString()[..8]}";

        quiz.CreatedAt = DateTime.UtcNow;
        quiz.UpdatedAt = null;

        // Set IDs for questions and answers
        foreach (var question in quiz.Questions)
        {
            question.Id = Guid.NewGuid();
            question.QuizId = quiz.Id;

            foreach (var answer in question.Answers)
            {
                answer.Id = Guid.NewGuid();
                answer.QuestionId = question.Id;
            }
        }

        await _context.AddAsync(quiz);
        await _context.SaveChangesAsync();
        return quiz;
    }

    public async Task<Quiz> UpdateAsync(Quiz updatedQuiz)
    {
        var existingQuiz = await GetByIdAsync(updatedQuiz.Id);
        if (existingQuiz != null)
        {
            _context.Quizzes.Remove(existingQuiz);
            await _context.SaveChangesAsync();
        }

        var newQuiz = new Quiz
        {
            Id = updatedQuiz.Id,
            Title = updatedQuiz.Title,
            Slug = updatedQuiz.Slug,
            QuizSourceId = updatedQuiz.QuizSourceId,
            CreatedAt = updatedQuiz.CreatedAt,
            UpdatedAt = updatedQuiz.UpdatedAt,
            Questions = updatedQuiz.Questions
        };

        await _context.Quizzes.AddAsync(newQuiz);
        await _context.SaveChangesAsync();
        return newQuiz;
    }

    public async Task<Quiz> UpdateWithNewQuestionsAsync(Guid existingQuizId, Quiz newQuizData)
    {
        var existingQuiz = await GetByIdAsync(existingQuizId);
        if (existingQuiz == null)
        {
            throw new ArgumentException($"Quiz with ID {existingQuizId} not found");
        }

        var updatedQuiz = new Quiz
        {
            Id = existingQuiz.Id,
            Title = string.IsNullOrEmpty(newQuizData.Title) ? existingQuiz.Title : newQuizData.Title,
            Slug = existingQuiz.Slug,
            QuizSourceId = existingQuiz.QuizSourceId,
            CreatedAt = existingQuiz.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
            Questions = newQuizData.Questions
        };

        foreach (var question in updatedQuiz.Questions)
        {
            question.Id = Guid.NewGuid();
            question.QuizId = updatedQuiz.Id;

            foreach (var answer in question.Answers)
            {
                answer.Id = Guid.NewGuid();
                answer.QuestionId = question.Id;
            }
        }

        return await UpdateAsync(updatedQuiz);
    }

    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);
            
    public async Task<IEnumerable<Quiz>> GetAllAsync()
    {
        return await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .AsNoTracking()
            .ToListAsync();
    }

}