using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using CrudAPI.Models;

namespace CrudAPI.AppDataContext
{
    public class CrudDbContext : DbContext
    {
        private readonly DbSettings _dbsetting;

        public CrudDbContext(IOptions<DbSettings> dbsettings)
        {
            _dbsetting = dbsettings.Value;
        }

        public DbSet<Crud> Cruds { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_dbsetting.ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Crud>()
                .ToTable("CrudAPI")
                .HasKey(x => x.Id);
        }
    }
}