namespace UtilitariosCore.Application.Features.Auth.Dtos;

public record AuthMeDto
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? DisplayName { get; set; }
    public IEnumerable<string> Permissions { get; set; } = [];
}