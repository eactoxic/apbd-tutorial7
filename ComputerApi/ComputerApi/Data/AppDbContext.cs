using Microsoft.EntityFrameworkCore;
using ComputerApi.Models;

namespace ComputerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pc> Pcs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pc>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.Property(x => x.Weight).HasColumnType("float");
            e.Property(x => x.CreatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Abbreviation).HasMaxLength(30).IsRequired();
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Abbreviation).HasMaxLength(30).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(300).IsRequired();
            e.Property(x => x.FoundationDate).HasColumnType("date");
        });

        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasColumnType("char(10)");
            e.Property(x => x.Name).HasMaxLength(300).IsRequired();
            e.Property(x => x.Description).HasColumnType("nvarchar(max)");

            e.HasOne(x => x.ComponentType)
             .WithMany(x => x.Components)
             .HasForeignKey(x => x.ComponentTypesId);

            e.HasOne(x => x.ComponentManufacturer)
             .WithMany(x => x.Components)
             .HasForeignKey(x => x.ComponentManufacturersId);
        });

        modelBuilder.Entity<PcComponent>(e =>
        {
            e.HasKey(x => new { x.PcId, x.ComponentCode });
            e.Property(x => x.ComponentCode).HasColumnType("char(10)");

            e.HasOne(x => x.Pc)
             .WithMany(x => x.PcComponents)
             .HasForeignKey(x => x.PcId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Component)
             .WithMany(x => x.PcComponents)
             .HasForeignKey(x => x.ComponentCode);
        });

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "RAM", Name = "Memory" },
            new ComponentType { Id = 3, Abbreviation = "GPU", Name = "Graphics Card" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "INTEL", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969, 5, 1) },
            new ComponentManufacturer { Id = 3, Abbreviation = "NVIDIA", FullName = "Nvidia Corporation", FoundationDate = new DateOnly(1993, 4, 5) }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU001    ", Name = "Intel i9", Description = "High-end CPU", ComponentTypesId = 1, ComponentManufacturersId = 1 },
            new Component { Code = "RAM001    ", Name = "DDR5 32GB", Description = "Fast RAM", ComponentTypesId = 2, ComponentManufacturersId = 2 },
            new Component { Code = "GPU001    ", Name = "RTX 4090", Description = "Top GPU", ComponentTypesId = 3, ComponentManufacturersId = 3 }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc { Id = 1, Name = "Gaming Beast X", Weight = 12.5, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new Pc { Id = 2, Name = "Office Mini Pro", Weight = 4.2, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new Pc { Id = 3, Name = "Workstation Z", Weight = 8.0, Warranty = 48, CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0), Stock = 3 }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent { PcId = 1, ComponentCode = "CPU001    ", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "RAM001    ", Amount = 2 },
            new PcComponent { PcId = 2, ComponentCode = "RAM001    ", Amount = 1 }
        );
    }
}
