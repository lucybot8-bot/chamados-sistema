using Microsoft.EntityFrameworkCore;
using ChamadosAPI.Models;

namespace ChamadosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Chamado> Chamados { get; set; }
    }
}
