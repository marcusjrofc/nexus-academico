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
public class DisciplinasController : ControllerBase
{
    private readonly AppDbContext _context;

    public DisciplinasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DisciplinaResponse>>> GetAll([FromQuery]int? turmaId, [FromQuery] int? professorId)
    {
        var query = _context.Disciplinas.AsQueryable();

        if(turmaId.HasValue)
            query = query.Where(d => d.TurmaId == turmaId.Value);

        if(professorId.HasValue)
            query = query.Where(d => d.ProfessorId == professorId.Value);

        var disciplinas = await query
            .OrderBy(d => d.Nome)
            .Select(d => new DisciplinaResponse(
                d.Id,
                d.Nome,
                d.TurmaId,
                d.Turma.Nome,
                d.ProfessorId,
                d.Professor.Nome
            ))
            .ToListAsync();

        return Ok(disciplinas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DisciplinaResponse>> GetById(int id)
    {
        var disciplina = await _context.Disciplinas
            .Where(d => d.Id == id)
            .Select(d => new DisciplinaResponse(
                d.Id,
                d.Nome,
                d.TurmaId,
                d.Turma.Nome,
                d.ProfessorId,
                d.Professor.Nome
            ))
            .FirstOrDefaultAsync();

        if(disciplina is null)
            return NotFound(new {message = "Disciplina não encontrada."});

        return Ok(disciplina);
    }

    [HttpPost]
    public async Task<ActionResult<DisciplinaResponse>> Create(CreateDisciplinaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            return BadRequest(new { message = "O nome da disciplina é obrigatório." });

        var turma = await _context.Turmas.FindAsync(request.TurmaId);
        if (turma is null)
            return NotFound(new { message = "Turma não encontrada." });

        var professor = await _context.Users.FindAsync(request.ProfessorId);
        if (professor is null)
            return NotFound(new { message = "Professor não encontrado." });

        if (professor.Role != UserRole.Professor)
            return BadRequest(new { message = "O usuário selecionado não possui o perfil de Professor." });

        var disciplina = new Disciplina
        {
            Nome = request.Nome.Trim(),
            TurmaId = request.TurmaId,
            ProfessorId = request.ProfessorId
        };

        _context.Disciplinas.Add(disciplina);
        await _context.SaveChangesAsync();

        var response = new DisciplinaResponse(
            disciplina.Id,
            disciplina.Nome,
            turma.Id,
            turma.Nome,
            professor.Id,
            professor.Nome
        );

        return CreatedAtAction(nameof(GetById), new { id = disciplina.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DisciplinaResponse>> Update(int id, UpdateDisciplinaRequest request)
    {
        var disciplina = await _context.Disciplinas.FindAsync(id);
        if(disciplina is null)
            return NotFound(new {message = "Disciplina não encontrada."});
        
        if(string.IsNullOrWhiteSpace(request.Nome))
            return BadRequest(new {message = "O nome da disciplina é obrigatório."});

        var turma = await _context.Turmas.FindAsync(request.TurmaId);
        if(turma is null)
            return NotFound(new {message = "Turma não encontrada."});

         var professor = await _context.Users.FindAsync(request.ProfessorId);
        if(professor is null)
            return NotFound(new {message = "Professor não encontrado."});

        if(professor.Role != UserRole.Professor)
            return BadRequest(new {message = "O usuário selecionado não possui o perfil de Professor."});

        disciplina.Nome = request.Nome.Trim();
        disciplina.TurmaId = request.TurmaId;
        disciplina.ProfessorId = request.ProfessorId;

        await _context.SaveChangesAsync();

        return Ok(new DisciplinaResponse(
            disciplina.Id,
            disciplina.Nome,
            turma.Id,
            turma.Nome,
            professor.Id,
            professor.Nome
        ));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var disciplina = await _context.Disciplinas.FindAsync(id);
        if(disciplina is null)
            return NotFound(new {message = "Disciplina não encontrada."});

            try
        {
            _context.Disciplinas.Remove(disciplina);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Não é possível excluir esta disciplina pois já existem avaliações lançadas nela." });
        }
    }
}