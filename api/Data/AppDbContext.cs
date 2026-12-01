using Microsoft.EntityFrameworkCore;
using NexusAcademico.Api.Models;

namespace NexusAcademico.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<Avaliacao> Avaliacoes => Set<Avaliacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Nome).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>();
        });

        // Turma
        modelBuilder.Entity<Turma>(entity =>
        {
            entity.Property(t => t.Nome).HasMaxLength(60).IsRequired();
            entity.Property(t => t.Turno).HasConversion<string>();
        });

        // Disciplina
        modelBuilder.Entity<Disciplina>(entity =>
        {
            entity.Property(d => d.Nome).HasMaxLength(100).IsRequired();

            entity.HasOne(d => d.Turma)
                  .WithMany(t => t.Disciplinas)
                  .HasForeignKey(d => d.TurmaId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Professor)
                  .WithMany(u => u.DisciplinasMinistradas)
                  .HasForeignKey(d => d.ProfessorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Matricula (impede o mesmo aluno de se matricular 2x na mesma turma)
        modelBuilder.Entity<Matricula>(entity =>
        {
            entity.HasIndex(m => new { m.AlunoId, m.TurmaId }).IsUnique();
            entity.Property(m => m.Status).HasConversion<string>();

            entity.HasOne(m => m.Aluno)
                  .WithMany(u => u.Matriculas)
                  .HasForeignKey(m => m.AlunoId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Turma)
                  .WithMany(t => t.Matriculas)
                  .HasForeignKey(m => m.TurmaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Avaliacao (impede lançar 2 notas para o mesmo aluno/matéria/bimestre)
        modelBuilder.Entity<Avaliacao>(entity =>
        {
            entity.HasIndex(a => new { a.MatriculaId, a.DisciplinaId, a.Bimestre }).IsUnique();
            entity.Property(a => a.Nota).HasPrecision(4, 2); // Aceita até 10.00

            entity.HasOne(a => a.Matricula)
                  .WithMany(m => m.Avaliacoes)
                  .HasForeignKey(a => a.MatriculaId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.Disciplina)
                  .WithMany(d => d.Avaliacoes)
                  .HasForeignKey(a => a.DisciplinaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}