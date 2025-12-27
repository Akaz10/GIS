using GeoLog.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GeoLog.API.Data
{
    public class GeoLogDbContext : DbContext
    {
        public GeoLogDbContext(DbContextOptions<GeoLogDbContext> options) : base(options)
        {
        }

        public DbSet<LocationPoint> Locations { get; set; }

        public DbSet<OperationZone> OperationZones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("postgis");

            base.OnModelCreating(modelBuilder);
        }
    }
}