using Microsoft.EntityFrameworkCore;
using ReportesMVC.Models;

namespace ReportesMVC.Data
{
    public class ReportesDbContext : DbContext
    {
        public ReportesDbContext(DbContextOptions<ReportesDbContext> options)
            : base(options)
        {
        }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Sexo> Sexos { get; set; }
        public DbSet<TipoDocumentoIdentificacion> TipoDocumentoIdentificacion { get; set; }
    }
}
