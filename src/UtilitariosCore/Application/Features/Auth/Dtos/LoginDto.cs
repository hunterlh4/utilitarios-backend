namespace UtilitariosCore.Application.Features.Auth.Dtos;

public record LoginDto
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public int ExpiresIn { get; set; }
    public string TokenType { get; set; } = "Bearer";
}