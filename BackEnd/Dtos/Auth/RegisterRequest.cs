using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RecallApi.Models.Enums;
using RecallApi.Utils;

namespace RecallApi.Dtos.Auth;

public class RegisterRequest
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(255)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Username is required")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
    [MaxLength(50, ErrorMessage = "Username must not exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = "";

    [Required(ErrorMessage = "First name is required")]
    [MaxLength(255)]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last name is required")]
    [MaxLength(255)]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Role is required")]
    [DisallowEnumValue(UserRole.Admin, ErrorMessage = "Admin role is not allowed")]
    [JsonConverter(typeof(StringEnumConverter))]
    public UserRole Role { get; set; }
}
