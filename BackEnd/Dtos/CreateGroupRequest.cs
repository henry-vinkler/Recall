using System.ComponentModel.DataAnnotations;

namespace RecallApi.Dtos;

public class CreateGroupRequest
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = "";

    [MaxLength(500)]
    public string? Description { get; set; }
}
