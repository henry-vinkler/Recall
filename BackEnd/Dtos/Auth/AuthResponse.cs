namespace RecallApi.Dtos.Auth;

public class AuthResponse
{
    public string Token { get; set; } = "";
    public UserDto User { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
