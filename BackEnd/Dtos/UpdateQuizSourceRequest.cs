using System.ComponentModel.DataAnnotations;

namespace RecallApi.Dtos;

public class UpdateQuizSourceRequest
{
    [MaxLength(255)]
    public string? Title { get; set; }

    [MaxLength(100)]
    public string? Slug { get; set; }

    public string? Content { get; set; }

    public Guid UserId { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public string? Category { get; set; }

    public bool? IsActive { get; set; }
}
