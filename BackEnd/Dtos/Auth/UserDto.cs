using RecallApi.Models.Enums;

namespace RecallApi.Dtos.Auth;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
