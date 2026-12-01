namespace NexusAcademico.Api.Dtos;

public record RegisterRequest(string Nome, string Email, string Senha, string Role);
public record LoginRequest(string Email, string Senha);
public record AuthResponse(string Token, int Id, string Nome, string Email, string Role);