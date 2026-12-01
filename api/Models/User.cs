namespace NexusAcademico.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public ICollection<Disciplina> DisciplinasMinistradas { get; set; } = new List<Disciplina>();
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}