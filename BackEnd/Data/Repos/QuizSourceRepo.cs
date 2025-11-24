using Microsoft.EntityFrameworkCore;
using RecallApi.Dtos;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Data.Repos;

public class QuizSourceRepo(DataContext context)
{
    private readonly DataContext _context = context;

    public async Task<IEnumerable<QuizSourceDocument>> GetAllAsync() => await _context.QuizSource.ToListAsync();

    public async Task<QuizSourceDocument?> GetByIdAsync(Guid id) =>
       await _context.QuizSource.FindAsync(id);


    public async Task<QuizSourceDocument> CreateAsync(QuizSourceDocument quizSource)
    {
        quizSource.Slug = SlugHelper.GenerateSlug(quizSource.Title);
        _context.QuizSource.Add(quizSource);
        await _context.SaveChangesAsync();
        return quizSource;
    }

    public async Task<QuizSourceDocument?> UpdateAsync(Guid id, UpdateQuizSourceRequest updateRequest)
    {
        var existingQuizSource = await GetByIdAsync(id);
        if (existingQuizSource == null)
            return null;

        if (updateRequest.Title != null)
        {
            existingQuizSource.Title = updateRequest.Title;
            if (updateRequest.Slug == null)
                existingQuizSource.Slug = SlugHelper.GenerateSlug(updateRequest.Title);
        }

        if (updateRequest.Slug != null)
            existingQuizSource.Slug = updateRequest.Slug;

        if (updateRequest.Category != null)
            existingQuizSource.Category = updateRequest.Category;

        if (updateRequest.Content != null)
            existingQuizSource.Content = updateRequest.Content;

        if (updateRequest.Description != null)
            existingQuizSource.Description = updateRequest.Description;

        if (updateRequest.IsActive.HasValue)
            existingQuizSource.IsActive = updateRequest.IsActive.Value;

        existingQuizSource.UpdatedAt = DateTime.UtcNow;

        try
        {
            var updatedRecordsCount = await _context.SaveChangesAsync();
            return updatedRecordsCount == 1 ? existingQuizSource : null;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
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

    public async Task<bool> ExistsAsync(Guid id) => await _context.QuizSource.AnyAsync(x => x.Id == id);

    public async Task<IEnumerable<string>> GetCategories()
    {
        return await _context.QuizSource
            .Where(qs => !string.IsNullOrEmpty(qs.Category))
            .Select(qs => qs.Category)
            .Distinct()
            .ToListAsync();
    }
}
