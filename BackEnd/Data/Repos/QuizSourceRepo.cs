using Microsoft.EntityFrameworkCore;
using RecallApi.Models;

namespace RecallApi.Data.Repos;

public class QuizSourceRepo(DataContext context)
{
  private readonly DataContext _context = context;

  public async Task<IEnumerable<QuizSourceDocument>> GetAllAsync()
  {
    return await _context.QuizSource.ToListAsync();
  }

  public async Task<QuizSourceDocument?> GetByIdAsync(int id)
  {
    return await _context.QuizSource.FindAsync(id);
  }

  public async Task<QuizSourceDocument> CreateAsync(QuizSourceDocument quizSource)
  {
    _context.QuizSource.Add(quizSource);
    await _context.SaveChangesAsync();
    return quizSource;
  }

  public async Task<bool> UpdateAsync(int id, QuizSourceDocument quizSource)
  {
    if (id != quizSource.Id)
      return false;

    var existingQuizSource = await GetByIdAsync(id);
    if (existingQuizSource == null)
      return false;

    _context.Entry(existingQuizSource).CurrentValues.SetValues(quizSource);

    try
    {
      var updatedRecordsCount = await _context.SaveChangesAsync();
      return updatedRecordsCount == 1;
    }
    catch (DbUpdateConcurrencyException)
    {
      return false;
    }
  }

  public async Task<bool> DeleteAsync(int id)
  {
    var quizSource = await GetByIdAsync(id);
    if (quizSource == null)
      return false;

    _context.QuizSource.Remove(quizSource);

    try
    {
      var changesCount = await _context.SaveChangesAsync();
      return changesCount == 1;
    }
    catch (DbUpdateException)
    {
      return false;
    }
  }

  public async Task<bool> ExistsAsync(int id)
  {
    return await _context.QuizSource.AnyAsync(x => x.Id == id);
  }
}