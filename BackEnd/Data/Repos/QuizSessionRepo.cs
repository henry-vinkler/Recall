using Microsoft.EntityFrameworkCore;
using RecallApi.Models.Classes;

namespace RecallApi.Data.Repos;

public class QuizSessionRepo(DataContext context, QuizRepo quizRepo)
{
    private readonly DataContext _context = context;
    private readonly QuizRepo _quizRepo = quizRepo;

    public async Task<QuizSession?> GetByIdAsync(Guid id) =>
        await _context.QuizSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<QuizSession?> StartAsync(Guid quizId, Guid userId)
    {
        var quiz = await _quizRepo.GetByIdAsync(quizId);
        if (quiz == null) return null;

        var session = new QuizSession
        {
            QuizId = quizId,
            QuizTitle = quiz.Title,
            UserId = userId
        };

        _context.QuizSessions.Add(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task<(Guid CorrectAnswerId, string Explanation)?> RecordAnswerAttemptAsync(
    Guid quizSessionId,
    Guid questionId,
    Guid selectedAnswerId,
    Guid userId)
    {
        var exists = await ExistsAsync(quizSessionId, userId);
        if (!exists) return null;

        var answer = await _context.Answers
            .Include(a => a.Question)
            .FirstOrDefaultAsync(a =>
                a.Id == selectedAnswerId &&
                a.QuestionId == questionId);

        if (answer == null) return null;

        var correctAnswer = await _context.Answers
            .FirstOrDefaultAsync(a =>
                a.QuestionId == questionId &&
                a.IsCorrect);

        if (correctAnswer == null) return null;

        var attempt = new AnswerAttempt
        {
            QuestionId = questionId,
            SelectedAnswerId = selectedAnswerId,
            UserId = userId,
            QuizSessionId = quizSessionId,
            IsCorrect = answer.IsCorrect,
            CreatedAt = DateTime.UtcNow
        };

        _context.AnswerAttempts.Add(attempt);
        await _context.SaveChangesAsync();

        return (correctAnswer.Id, answer.Question!.Explanation);
    }

    public async Task<bool> ExistsAsync(Guid quizSessionId, Guid userId) =>
    await _context.QuizSessions.AnyAsync(s =>
        s.Id == quizSessionId &&
        s.UserId == userId);

    public async Task<QuizSession?> GetWithDetailsAsync(Guid quizSessionId, Guid userId)
    {
        var session = await _context.QuizSessions
            .Include(s => s.Quiz!)
                .ThenInclude(q => q.Questions)
                    .ThenInclude(q => q.Answers)
            .Include(s => s.AnswerAttempts)
                .ThenInclude(a => a.SelectedAnswer)
            .Include(s => s.AnswerAttempts)
                .ThenInclude(a => a.Question)
            .FirstOrDefaultAsync(s => s.Id == quizSessionId && s.UserId == userId);

        if (session != null)
        {
            session.RetryCount = await _context.QuizSessions
                .CountAsync(s => s.QuizId == session.QuizId && s.UserId == userId);
        }

        return session;
    }
}
