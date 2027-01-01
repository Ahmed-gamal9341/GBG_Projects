using EstateFlow.src.Models;
using EstateFlow.src.Models.Properties;
using EstateFlow.src.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace EstateFlow.src.Data
{
    public class AppDbContext : DbContext
    {
        public const string DefaultConnectionString =
            "Server=(localdb)\\mssqllocaldb;Database=EstateFlowDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public DbSet<User> Users => Set<User>();
        public DbSet<Developer> Developers => Set<Developer>();
        public DbSet<Property> Properties => Set<Property>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<AvailablePropertyView> AvailablePropertyViews => Set<AvailablePropertyView>();

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DefaultConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Decimal precision for TPH subclass-specific columns
            modelBuilder.Entity<Villa>()
                .Property(v => v.GardenArea)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Duplex>()
                .Property(d => d.UpperFloorArea)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Penthouse>()
                .Property(p => p.TerraceArea)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RetailShop>()
                .Property(r => r.FrontageWidth)
                .HasPrecision(10, 2);

            // Explicit field access for encapsulated collections on subclasses
            modelBuilder.Entity<Owner>()
                .Navigation(o => o.Properties)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            modelBuilder.Entity<Buyer>()
                .Navigation(b => b.Purchases)
                .UsePropertyAccessMode(PropertyAccessMode.Field);


            modelBuilder.Entity<AvailablePropertyView>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_AvailableProperties");
            });
        }
    }
}