using Microsoft.EntityFrameworkCore;
using RecallApi.Models;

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
        await _context.AddAsync(quiz);
        await _context.SaveChangesAsync();
        return quiz;
    }

    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);
}