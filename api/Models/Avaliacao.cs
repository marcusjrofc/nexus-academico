namespace NexusAcademico.Api.Models;

public class Avaliacao
{
    public int Id {get;set;}

    public int MatriculaId {get;set;}
    public Matricula Matricula {get;set;} = null!;

    public int DisciplinaId {get;set;}
    public Disciplina Disciplina {get;set;} = null!;

    public int Bimestre {get;set;} // 1 a 4
    public decimal Nota {get;set;}
    public int Faltas {get;set;}
}