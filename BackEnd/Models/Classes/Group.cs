using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class Group
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = "";

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public Guid OwnerId { get; set; }

    public User? Owner { get; set; }

    public ICollection<User> Users { get; set; } = [];

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
