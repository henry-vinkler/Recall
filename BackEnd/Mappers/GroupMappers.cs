using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Mappers;

public static class GroupMappers
{
    public static GroupDto ToGroupDto(this Group group)
    {
        return new GroupDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            OwnerId = group.OwnerId,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            MemberCount = group.Users?.Count ?? 0,
            UserIds = group.Users?.Select(u => u.Id).ToList() ?? []
        };
    }
}
