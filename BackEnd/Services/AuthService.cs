using RecallApi.Data.Repos;
using RecallApi.Dtos.Auth;
using RecallApi.Models.Classes;
using RecallApi.Models.Enums;

namespace RecallApi.Services;

public class AuthService(UserRepo userRepo, IPasswordService passwordService, IJwtService jwtService)
{
    private readonly UserRepo _userRepo = userRepo;
    private readonly IPasswordService _passwordService = passwordService;
    private readonly IJwtService _jwtService = jwtService;

    public async Task<AuthResponse> RegisterUserAsync(RegisterRequest request)
    {
        await ValidateRegistrationAsync(request);

        var user = new User
        {
            Email = request.Email.ToLower(),
            Username = request.Username.ToLower(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            PasswordHash = _passwordService.HashPassword(request.Password),
            AuthProvider = "Email",
            Role = UserRole.Basic,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepo.CreateAsync(user);

        var token = _jwtService.GenerateToken(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(1440); // 24 hours

        return new AuthResponse
        {
            Token = token,
            User = MapToUserDto(user),
            ExpiresAt = expiresAt
        };
    }

    public async Task<AuthResponse> AuthenticateAsync(LoginRequest request)
    {
        var emailOrUsername = request.EmailOrUsername.ToLower();
        var user = await _userRepo.GetByEmailAsync(emailOrUsername);

        user ??= await _userRepo.GetByUsernameAsync(emailOrUsername);

        if (user == null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email/username or password");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Account is inactive");
        }

        var token = _jwtService.GenerateToken(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(1440);

        return new AuthResponse
        {
            Token = token,
            User = MapToUserDto(user),
            ExpiresAt = expiresAt
        };
    }

    public async Task ValidateRegistrationAsync(RegisterRequest request)
    {
        if (await _userRepo.EmailExistsAsync(request.Email.ToLower()))
        {
            throw new InvalidOperationException("Email already exists");
        }

        if (await _userRepo.UsernameExistsAsync(request.Username.ToLower()))
        {
            throw new InvalidOperationException("Username already exists");
        }

        if (request.Password.Length < 8)
        {
            throw new ArgumentException("Password must be at least 8 characters long");
        }

        if (request.Password != request.ConfirmPassword)
        {
            throw new ArgumentException("Passwords do not match");
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid userId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        return user != null ? MapToUserDto(user) : null;
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
