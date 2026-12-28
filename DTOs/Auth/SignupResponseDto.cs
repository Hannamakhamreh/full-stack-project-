namespace TaskManagement.API.DTOs.Auth;

public class SignupResponseDto
{
    public long UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = "User registered successfully.";
}
