using Microsoft.EntityFrameworkCore;
using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Data.Repos;

public class GroupRepo(DataContext context)
{
    private readonly DataContext _context = context;

    public async Task<IEnumerable<Group>> GetAllAsync()
    {
        return await _context.Groups
            .Include(g => g.Users)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Group?> GetByIdAsync(Guid id)
    {
        return await _context.Groups
            .Include(g => g.Users)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Group> CreateAsync(CreateGroupRequest request, Guid ownerId)
    {
        var group = new Group
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CreatedAt = DateTime.UtcNow,
            OwnerId = ownerId
        };

        var owner = await _context.Users.FindAsync(ownerId)
            ?? throw new KeyNotFoundException($"User with ID {ownerId} not found");

        group.Users.Add(owner);

        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        return group;
    }

    public async Task<Group> AddUserAsync(Guid groupId, Guid userId)
    {
        var group = await _context.Groups
            .Include(g => g.Users)
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException($"Group with ID {groupId} not found");

        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException($"User with ID {userId} not found");

        if (group.Users.All(u => u.Id != userId))
        {
            group.Users.Add(user);
            group.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return group;
    }

    public async Task<Group> RemoveUserAsync(Guid groupId, Guid userId)
    {
        var group = await _context.Groups
            .Include(g => g.Users)
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException($"Group with ID {groupId} not found");

        if (group.OwnerId == userId)
        {
            throw new InvalidOperationException("Cannot remove the group owner");
        }

        var user = group.Users.FirstOrDefault(u => u.Id == userId);
        if (user != null)
        {
            group.Users.Remove(user);
            group.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return group;
    }

    public async Task<bool> DeleteAsync(Guid groupId)
    {
        var group = await _context.Groups.FindAsync(groupId);
        if (group is null) return false;

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
        return true;
    }
}
