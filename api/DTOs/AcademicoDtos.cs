namespace NexusAcademico.Api.DTOs;

// Users
public record UserResponse(int Id,string Nome,string Email, string Role, DateTime CriadoEm);
public record UpdateUserRequest(string Nome, string Email, string Role);

// Turmas
public record CreateTurmaRequest(string Nome, int AnoLetivo, string Turno);
public record UpdateTurmaRequest(string Nome, int AnoLetivo, string Turno);
public record TurmaResponse(int Id, string Nome, int AnoLetivo, string Turno, int TotalDisciplinas, int TotalAlunos);

// Disciplinas
public record CreateDisciplinaRequest(string Nome, int TurmaId, int ProfessorId);
public record UpdateDisciplinaRequest(string Nome, int TurmaId, int ProfessorId);
public record DisciplinaResponse(int Id, string Nome, int TurmaId, string TurmaNome, int ProfessorId, string ProfessorNome);

// Matriculas
public record CreateMatriculaRequest(int AlunoId, int TurmaId);
public record UpdateMatriculaStatusRequest(string Status);
public record MatriculaResponse(
    int Id,
    int AlunoId,
    string AlunoNome,
    string AlunoEmail,
    int TurmaId,
    string TurmaNome,
    int AnoLetivo,
    string Status,
    DateTime DataMatricula
);

// Avaliacoes e Boletim
public record CreateAvaliacaoRequest(int MatriculaId, int DisciplinaId, int Bimestre, decimal Nota, int Faltas);
public record UpdateAvaliacaoRequest(decimal Nota, int Faltas);
public record AvaliacaoResponse(
    int Id,
    int MatriculaId,
    string AlunoNome,
    int DisciplinaId,
    string DisciplinaNome,
    int Bimestre,
    decimal Nota,
    int Faltas
);

public record NotaBimestreDto(int AvaliacaoId, int Bimestre , decimal Nota, int Faltas);
public record BoletimDisciplinaDto(
    int DisciplinaId,
    string DisciplinaNome,
    string ProfessorNome,
    List<NotaBimestreDto> Notas,
    decimal Media,
    int TotalFaltas,
    string Situacao
);
public record BoletimResponse(
    int MatriculaId,
    string AlunoNome,
    string TurmaNome,
    int AnoLetivo,
    string StatusMatricula,
    List<BoletimDisciplinaDto> Disciplinas
);