using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projeto.Domain.Entidades;

namespace Projeto.Data.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Aluno> Aluno { get; set; }
        public DbSet<Curso> Curso { get; set; }
        public DbSet<Matricula> Matricula { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("AulaH1Dev");
            
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Aluno>(entity =>
            {
                entity.ToTable("Aluno");
                entity.HasKey(e => e.idAluno);
                entity.Property(e => e.nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.cpf).IsRequired().HasMaxLength(11);
                entity.Property(e => e.matricula).IsRequired();
                entity.Property(e => e.email).IsRequired().HasMaxLength(50);
            });
            modelBuilder.Entity<Curso>(entity =>
            {
                entity.ToTable("Curso");
                entity.HasKey(e => e.IdCurso);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NomeCoordenador).HasMaxLength(100);
            });

            modelBuilder.Entity<Matricula>(entity =>
            {
                entity.ToTable("Matricula");
                entity.HasKey(e => new { e.IdAluno, e.IdCurso });
                entity.HasOne(e => e.Aluno)
                      .WithMany()
                      .HasForeignKey(e => e.IdAluno)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Curso)
                        .WithMany()
                        .HasForeignKey(e => e.IdCurso)
                        .OnDelete(DeleteBehavior.Cascade);
                entity.Property(e => e.DataMatricula).IsRequired();

            });
        }
    }
}
