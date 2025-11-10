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
<<<<<<< HEAD
<<<<<<< HEAD
        var quiz = await _quizRepo.GetByIdAsync(quizId);
<<<<<<< HEAD

=======
>>>>>>> 570a022 (WIP: feat: backend part done)
        if (quiz == null)
=======
        if (!await _quizRepo.ExistsAsync(quizId))
>>>>>>> 82d6e13 (fix: fixes from merge request comments applied for backend.)
            return null;
=======
        var quiz = await _quizRepo.GetByIdAsync(quizId);
>>>>>>> c86f0f6 (fix: changes for QuizSessionRepo reverted to initial commit version.)

        if (quiz == null)
            return null;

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
<<<<<<< HEAD
<<<<<<< HEAD
}
=======
}
>>>>>>> 570a022 (WIP: feat: backend part done)
=======
}
>>>>>>> c86f0f6 (fix: changes for QuizSessionRepo reverted to initial commit version.)
