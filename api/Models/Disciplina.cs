namespace NexusAcademico.Api.Models;

public class Disciplina
{
    public int Id {get;set;}
    public string Nome {get;set;} = string.Empty;

    public int TurmaId {get;set;}
    public Turma Turma {get;set;} = null!;

    public int ProfessorId {get;set;}
    public User Professor {get;set;} = null!;

    // Relacionamentos
    public ICollection<Avaliacao> Avaliacoes {get;set;} = new List<Avaliacao>();
}