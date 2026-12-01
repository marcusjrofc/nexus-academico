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
public class TurmasController : ControllerBase
{
    private readonly AppDbContext _context;

    public TurmasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TurmaResponse>>> GetAll([FromQuery] int? anoLetivo)
    {
        var query = _context.Turmas.AsQueryable();

        if (anoLetivo.HasValue)
            query = query.Where(t => t.AnoLetivo == anoLetivo.Value);

        var turmas = await query
            .OrderByDescending(t => t.AnoLetivo)
            .ThenBy(t => t.Nome)
            .Select(t => new TurmaResponse(
                t.Id,
                t.Nome,
                t.AnoLetivo,
                t.Turno.ToString(),
                t.Disciplinas.Count,
                t.Matriculas.Count
            ))
            .ToListAsync();

        return Ok(turmas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TurmaResponse>> GetById(int id)
    {
        var turma = await _context.Turmas
            .Where(t => t.Id == id)
            .Select(t => new TurmaResponse(
                t.Id,
                t.Nome,
                t.AnoLetivo,
                t.Turno.ToString(),
                t.Disciplinas.Count,
                t.Matriculas.Count
            ))
            .FirstOrDefaultAsync();

        if (turma is null)
            return NotFound(new { message = "Turma não encontrada." });

        return Ok(turma);
    }

    [HttpPost]
    public async Task<ActionResult<TurmaResponse>> Create(CreateTurmaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            return BadRequest(new { message = "O nome da turma é obrigatório." });

        if (!Enum.TryParse<Turno>(request.Turno, ignoreCase: true, out var turno) || !Enum.IsDefined(turno))
        {
            var validos = string.Join(",", Enum.GetNames<Turno>());
            return BadRequest(new { message = $"Turno inválido. Valores aceitos: {validos}." });
        }

        var turma = new Turma
        {
            Nome = request.Nome.Trim(),
            AnoLetivo = request.AnoLetivo,
            Turno = turno
        };

        _context.Turmas.Add(turma);
        await _context.SaveChangesAsync();

        var reponse = new TurmaResponse(turma.Id, turma.Nome, turma.AnoLetivo, turma.Turno.ToString(), 0, 0);
        return CreatedAtAction(nameof(GetById), new { id = turma.Id }, reponse);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TurmaResponse>> Update(int id, UpdateTurmaRequest request)
    {
        var turma = await _context.Turmas
            .Include(t => t.Disciplinas)
            .Include(t => t.Matriculas)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (turma is null)
            return NotFound(new { message = "Turma não encontrada." });

        if (string.IsNullOrWhiteSpace(request.Nome))
            return BadRequest(new { message = "O nome da turma é obrigatório." });

        if (!Enum.TryParse<Turno>(request.Turno, ignoreCase: true, out var turno) || !Enum.IsDefined(turno))
        {
            var validos = string.Join(",", Enum.GetNames<Turno>());
            return BadRequest(new { message = $"Turno inválido. Valores aceitos: {validos}." });
        }

        turma.Nome = request.Nome.Trim();
        turma.AnoLetivo = request.AnoLetivo;
        turma.Turno = turno;

        await _context.SaveChangesAsync();

        return Ok(new TurmaResponse(
            turma.Id,
            turma.Nome,
            turma.AnoLetivo,
            turma.Turno.ToString(),
            turma.Disciplinas.Count,
            turma.Matriculas.Count
        ));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var turma = await _context.Turmas.FindAsync(id);
        if(turma is null)
            return NotFound(new {message = "Turma mão encontrada."});
        
        try
        {
            _context.Turmas.Remove(turma);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch( DbUpdateException)
        {
            return Conflict(new { message = "Não é possível excluir esta turma pois existem alunos matriculados nela." });
        }
    }
}