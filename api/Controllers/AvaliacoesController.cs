using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusAcademico.Api.Data;
using NexusAcademico.Api.DTOs;
using NexusAcademico.Api.Models;

namespace NexusAcademico.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AvaliacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public AvaliacoesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AvaliacaoResponse>>> GetAll(
        [FromQuery] int? matriculaId,
        [FromQuery] int? disciplinaId,
        [FromQuery] int? turmaId)
    {
        var query = _context.Avaliacoes.AsQueryable();

        if (matriculaId.HasValue)
            query = query.Where(a => a.MatriculaId == matriculaId.Value);

        if (disciplinaId.HasValue)
            query = query.Where(a => a.DisciplinaId == disciplinaId.Value);

        if (turmaId.HasValue)
            query = query.Where(a => a.Matricula.TurmaId == turmaId.Value);

        var avaliacoes = await query
            .OrderBy(a => a.Disciplina.Nome)
            .ThenBy(a => a.Bimestre)
            .Select(a => new AvaliacaoResponse(
                a.Id,
                a.MatriculaId,
                a.Matricula.Aluno.Nome,
                a.DisciplinaId,
                a.Disciplina.Nome,
                a.Bimestre,
                a.Nota,
                a.Faltas
            ))
            .ToListAsync();

        return Ok(avaliacoes);
    }

    [HttpGet("boletim/{matriculaId:int}")]
    public async Task<ActionResult<BoletimResponse>> GetBoletim(int matriculaId)
    {
        var matricula = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Turma)
                .ThenInclude(t => t.Disciplinas)
                    .ThenInclude(d => d.Professor)
            .Include(m => m.Avaliacoes)
            .FirstOrDefaultAsync(m => m.Id == matriculaId);

        if (matricula is null)
            return NotFound(new { message = "Matrícula não encontrada." });

        var boletimDisciplinas = matricula.Turma.Disciplinas
            .OrderBy(d => d.Nome)
            .Select(d =>
            {
                var notas = matricula.Avaliacoes
                    .Where(a => a.DisciplinaId == d.Id)
                    .OrderBy(a => a.Bimestre)
                    .Select(a => new NotaBimestreDto(a.Id, a.Bimestre, a.Nota, a.Faltas))
                    .ToList();

                var media = notas.Count > 0 ? Math.Round(notas.Average(n => n.Nota), 2) : 0m;
                var totalFaltas = notas.Sum(n => n.Faltas);

                var situacao = notas.Count < 4
                    ? "Em Curso"
                    : media >= 6.0m ? "Aprovado" : "Reprovado";

                return new BoletimDisciplinaDto(
                    d.Id,
                    d.Nome,
                    d.Professor.Nome,
                    notas,
                    media,
                    totalFaltas,
                    situacao
                );
            })
            .ToList();

        return Ok(new BoletimResponse(
            matricula.Id,
            matricula.Aluno.Nome,
            matricula.Turma.Nome,
            matricula.Turma.AnoLetivo,
            matricula.Status.ToString(),
            boletimDisciplinas
        ));
    }

    [HttpPost]
    public async Task<ActionResult<AvaliacaoResponse>> Create(CreateAvaliacaoRequest request)
    {
        if (request.Bimestre is < 1 or > 4)
            return BadRequest(new { message = "O bimestre deve ser entre 1 e 4." });

        if (request.Nota is < 0 or > 10)
            return BadRequest(new { message = "A nota deve ser entre 0 e 10." });

        if (request.Faltas < 0)
            return BadRequest(new { message = "O número de faltas não pode ser negativo." });

        var matricula = await _context.Matriculas
            .Include(m => m.Aluno)
            .FirstOrDefaultAsync(m => m.Id == request.MatriculaId);

        if (matricula is null)
            return NotFound(new { message = "Matrícula não encontrada." });

        var disciplina = await _context.Disciplinas.FindAsync(request.DisciplinaId);
        if (disciplina is null)
            return NotFound(new { message = "Disciplina não encontrada." });

        if (disciplina.TurmaId != matricula.TurmaId)
            return BadRequest(new { message = "Esta disciplina não pertence à turma em que o aluno está matriculado." });

        var jaLancada = await _context.Avaliacoes.AnyAsync(a =>
            a.MatriculaId == request.MatriculaId &&
            a.DisciplinaId == request.DisciplinaId &&
            a.Bimestre == request.Bimestre);

        if (jaLancada)
            return Conflict(new { message = "Já existe uma nota lançada para este aluno, disciplina e bimestre." });

        var avaliacao = new Avaliacao
        {
            MatriculaId = request.MatriculaId,
            DisciplinaId = request.DisciplinaId,
            Bimestre = request.Bimestre,
            Nota = request.Nota,
            Faltas = request.Faltas
        };

        _context.Avaliacoes.Add(avaliacao);
        await _context.SaveChangesAsync();

        var response = new AvaliacaoResponse(
            avaliacao.Id,
            matricula.Id,
            matricula.Aluno.Nome,
            disciplina.Id,
            disciplina.Nome,
            avaliacao.Bimestre,
            avaliacao.Nota,
            avaliacao.Faltas
        );

        return Created(string.Empty, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AvaliacaoResponse>> Update(int id, UpdateAvaliacaoRequest request)
    {
        if (request.Nota is < 0 or > 10)
            return BadRequest(new { message = "A nota deve ser entre 0 e 10." });

        if (request.Faltas < 0)
            return BadRequest(new { message = "O número de faltas não pode ser negativo." });

        var avaliacao = await _context.Avaliacoes
            .Include(a => a.Matricula)
                .ThenInclude(m => m.Aluno)
            .Include(a => a.Disciplina)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (avaliacao is null)
            return NotFound(new { message = "Avaliação não encontrada." });

        avaliacao.Nota = request.Nota;
        avaliacao.Faltas = request.Faltas;

        await _context.SaveChangesAsync();

        return Ok(new AvaliacaoResponse(
            avaliacao.Id,
            avaliacao.MatriculaId,
            avaliacao.Matricula.Aluno.Nome,
            avaliacao.DisciplinaId,
            avaliacao.Disciplina.Nome,
            avaliacao.Bimestre,
            avaliacao.Nota,
            avaliacao.Faltas
        ));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var avaliacao = await _context.Avaliacoes.FindAsync(id);
        if (avaliacao is null)
            return NotFound(new { message = "Avaliação não encontrada." });

        _context.Avaliacoes.Remove(avaliacao);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}