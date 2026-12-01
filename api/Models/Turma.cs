namespace NexusAcademico.Api.Models;

public class Turma
{
    public int Id {get;set;}
    public string Nome {get;set;} = string.Empty;
    public int AnoLetivo {get;set;}
    public Turno Turno {get;set;}

    // Relacionamentos
    public ICollection<Disciplina> Disciplinas {get;set;} = new List<Disciplina>();
    public ICollection<Matricula> Matriculas {get;set;} = new List<Matricula>();
}