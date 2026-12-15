using Microsoft.EntityFrameworkCore;

namespace Core.DataCloud.Herramientas
{
    public class AutoUpdateDbContext : DbContext
    {
        public AutoUpdateDbContext(DbContextOptions<AutoUpdateDbContext> options) : base(options)
        {
        }

        public DbSet<AdmUsuario> AdmUsuario { get; set; } = null!;
    }
}
