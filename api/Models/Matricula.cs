namespace NexusAcademico.Api.Models;

public class Matricula
{
    public int Id { get; set; }

    public int AlunoId { get; set; }
    public User Aluno { get; set; } = null!;

    public int TurmaId { get; set; }
    public Turma Turma { get; set; } = null!;

    public StatusMatricula Status { get; set; } = StatusMatricula.Ativo;
    public DateTime DataMatricula { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public ICollection<Avaliacao> Avaliacoes { get; set; } = new List<Avaliacao>();
}