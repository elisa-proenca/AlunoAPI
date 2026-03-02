using AlunoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlunoApi.Infrastructure.Data.Context
{
    public class BaseContext : DbContext
    {
        public BaseContext(DbContextOptions<BaseContext> options) : base(options) { }

        public DbSet<Aluno> Alunos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Aluno>().HasKey(a => a.Id);
            base.OnModelCreating(modelBuilder);
        }
    }
}