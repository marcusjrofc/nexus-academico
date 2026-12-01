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
public class MatriculasController : ControllerBase
{
    private readonly AppDbContext _context;

    public MatriculasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatriculaResponse>>> GetAll([FromQuery] int? turmaId, [FromQuery] int? alunoId)
    {
        var query = _context.Matriculas.AsQueryable();

        if (turmaId.HasValue)
            query = query.Where(m => m.TurmaId == turmaId.Value);

        if (alunoId.HasValue)
            query = query.Where(m => m.AlunoId == alunoId.Value);

        var matriculas = await query
            .OrderByDescending(m => m.DataMatricula)
            .Select(m => new MatriculaResponse(
                m.Id,
                m.AlunoId,
                m.Aluno.Nome,
                m.Aluno.Email,
                m.TurmaId,
                m.Turma.Nome,
                m.Turma.AnoLetivo,
                m.Status.ToString(),
                m.DataMatricula
            ))
            .ToListAsync();

        return Ok(matriculas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MatriculaResponse>> GetById(int id)
    {
        var matricula = await _context.Matriculas
            .Where(m => m.Id == id)
            .Select(m => new MatriculaResponse(
                m.Id,
                m.AlunoId,
                m.Aluno.Nome,
                m.Aluno.Email,
                m.TurmaId,
                m.Turma.Nome,
                m.Turma.AnoLetivo,
                m.Status.ToString(),
                m.DataMatricula
            ))
            .FirstOrDefaultAsync();

        if (matricula is null)
            return NotFound(new { message = "Matrícula não encontrada." });

        return Ok(matricula);
    }

    [HttpPost]
    public async Task<ActionResult<MatriculaResponse>> Create(CreateMatriculaRequest request)
    {
        var aluno = await _context.Users.FindAsync(request.AlunoId);
        if (aluno is null)
            return NotFound(new { message = "Aluno não encontrado" });

        if (aluno.Role != UserRole.Aluno)
            return BadRequest(new { message = "O usuário selecionado não possui o perfil de Aluno." });

        var turma = await _context.Turmas.FindAsync(request.TurmaId);
        if (turma is null)
            return NotFound(new { message = "Turma não encontrada." });

        var jaMatriculado = await _context.Matriculas
            .AnyAsync(m => m.AlunoId == request.AlunoId && m.TurmaId == request.TurmaId);

        if(jaMatriculado)
            return Conflict(new{message = "Este aluno já está matriculado nesta turma." });

        var matricula = new Matricula
        {
            AlunoId = request.AlunoId,
            TurmaId = request.TurmaId
        };

        _context.Matriculas.Add(matricula);
        await _context.SaveChangesAsync();

        var response = new MatriculaResponse(
            matricula.Id,
            aluno.Id,
            aluno.Nome,
            aluno.Email,
            turma.Id,
            turma.Nome,
            turma.AnoLetivo,
            matricula.Status.ToString(),
            matricula.DataMatricula
        );

        return CreatedAtAction(nameof(GetById), new {id = matricula.Id}, response);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<MatriculaResponse>> UpdateStatus(int id, UpdateMatriculaStatusRequest request)
    {
        var matricula = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Turma)
            .FirstOrDefaultAsync(m => m.Id == id);

        if(matricula is null)
            return NotFound(new{message = "Matrícula não encontrada."});

        if(!Enum.TryParse<StatusMatricula>(request.Status, ignoreCase: true , out var status) || !Enum.IsDefined(status))
        {
            var validos = string.Join(", ", Enum.GetNames<StatusMatricula>());
            return BadRequest(new { message = $"Status inválido. Valores aceitos: {validos}." });
        }

        matricula.Status = status;
        await _context.SaveChangesAsync();

        return Ok(new MatriculaResponse(
            matricula.Id,
            matricula.AlunoId,
            matricula.Aluno.Nome,
            matricula.Aluno.Email,
            matricula.TurmaId,
            matricula.Turma.Nome,
            matricula.Turma.AnoLetivo,
            matricula.Status.ToString(),
            matricula.DataMatricula
        ));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var matricula = await _context.Matriculas.FindAsync(id);
        if(matricula is null)
            return NotFound(new { message = "Matrícula não encontrada." });

        _context.Matriculas.Remove(matricula);
        await _context.SaveChangesAsync();
        return NoContent();
    }   
}