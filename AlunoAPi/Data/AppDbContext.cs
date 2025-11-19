using AlunosApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace AlunosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Aluno> Alunos { get; set; }
    }
}
