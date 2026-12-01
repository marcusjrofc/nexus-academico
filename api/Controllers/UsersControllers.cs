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
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll([FromQuery] string? role)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
        {
            if (!Enum.TryParse<UserRole>(role, ignoreCase: true, out var parsedRole) || !Enum.IsDefined(parsedRole))
            {
                var validos = string.Join(", ", Enum.GetNames<UserRole>());
                return BadRequest(new { message = $"Role inválida. Valores aceitos: {validos}." });
            }

            query = query.Where(u => u.Role == parsedRole);
        }

        var users = await query
            .OrderBy(u => u.Nome)
            .Select(u => new UserResponse(u.Id, u.Nome, u.Email, u.Role.ToString(), u.CriadoEm))
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return NotFound(new { message = "Usuário não encontrado." });

        return Ok(new UserResponse(user.Id, user.Nome, user.Email, user.Role.ToString(), user.CriadoEm));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserResponse>> Update(int id, UpdateUserRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return NotFound(new { message = "Usuário não encontrado." });

        var email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(request.Nome) || string.IsNullOrWhiteSpace(email))
            return BadRequest(new { message = "Nome e e-mail são obrigatórios." });

        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role) || !Enum.IsDefined(role))
        {
            var validos = string.Join(", ", Enum.GetNames<UserRole>());
            return BadRequest(new { message = $"Role inválida. Valores aceitos: {validos}." });
        }

        if (await _context.Users.AnyAsync(u => u.Email == email && u.Id != id))
            return Conflict(new { message = "Já existe outro usuário utilizando este e-mail." });

        user.Nome = request.Nome.Trim();
        user.Email = email;
        user.Role = role;

        await _context.SaveChangesAsync();

        return Ok(new UserResponse(user.Id, user.Nome, user.Email, user.Role.ToString(), user.CriadoEm));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return NotFound(new { message = "Usuário não encontrado." });

        try
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Não é possível excluir este usuário pois ele possui disciplinas ou matrículas vinculadas." });
        }
    }
}