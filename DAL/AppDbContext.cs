using Microsoft.EntityFrameworkCore;

namespace Cwiczenia10.DAL;
using Cwiczenia10.Entities;

public class AppDbContext : DbContext
{
    public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code)
            .HasColumnType("char(10)")
            .IsRequired();

            e.Property(c => c.Name)
            .HasMaxLength(300)
            .IsRequired();

            e.Property(c => c.Description)
            .HasColumnType("nvarchar(max)");

            e.HasOne(c => c.Manufacturer)
            .WithMany(m => m.Components)
             .HasForeignKey(c => c.ManufacturerId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(c => c.ComponentType)
             .WithMany(t => t.Components)
             .HasForeignKey(c => c.ComponentTypeId)
              .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(c => c.Id);

            e.Property(t => t.Abbreviation)
            .HasMaxLength(30);

            e.Property(t => t.Name)
            .HasMaxLength(150);
        });

        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(m => m.Id);

            e.Property(m => m.Abbreviation)
            .HasMaxLength(30);

            e.Property(m => m.FullName)
            .HasMaxLength(300);
        });

        modelBuilder.Entity<PCComponent>(e =>
        {
            e.HasKey(p => new {p.PCId, p.ComponentCode});

            e.Property(p => p.ComponentCode)
            .HasColumnType("char(10)");

            e.HasOne(p => p.PC)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(p => p.PCId);

            e.HasOne(p => p.Component)
            .WithMany(c => c.PCComponent)
            .HasForeignKey(p => p.ComponentCode);


        });

        modelBuilder.Entity<PC>(e =>
        {
            e.HasKey(p => p.Id);

            e.Property(p => p.Name)
            .HasMaxLength(50);

            e.Property(p => p.Weight)
            .HasColumnType("float(5)");
        });
        modelBuilder.Entity<PC>().HasData(
            new PC
            {
                Id = 1,
                Name = "komputer 1",
                Weight = 11.3f,
                Warranty = 3,
                CreatedAt = new DateTime(2026, 05, 13),
                Stock = 4
            },
            new PC
            {
                Id = 2,
                Name = "eniac",
                Weight = 11.3f,
                Warranty = 2,
                CreatedAt = DateTime.MinValue,
                Stock = 1
            },
            new PC
            {
                Id = 3,
                Name = "komputer 3",
                Weight =20,
                Warranty = 1,
                CreatedAt = new DateTime(2026, 05, 13),
                Stock = 5
            }
        );
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id = 1,
                Abbreviation = "Ram",
                Name = "ram1"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "CPU",
                Name = "cpu1"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "mobo",
                Name = "motherboard1"
            }
        );
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "NV",
                FullName ="Nvidia corporation",
                FoundationDate = new DateTime(1993, 04, 05)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "AMD",
                FullName ="ADVANCED MICRO SERVICES",
                FoundationDate = new DateTime(1993, 04, 05)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "COR",
                FullName ="Corsair gaming",
                FoundationDate = new DateTime(1993, 04, 05)
            }
        );
        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "000012F",
                Name = "ryzen 1",
                Description = "mocny niezawodny procesor",
                ComponentTypeId = 2,
                ManufacturerId = 1
            },
            new Component
            {
                Code = "00120012F",
                Name = "Corsair ram",
                Description = "mocny niezawodny ram",
                ComponentTypeId = 1,
                ManufacturerId = 2
            },
            new Component
            {
                Code = "0020012F",
                Name = "ryzen 2",
                Description = "mocny niezawodny procesor2",
                ComponentTypeId = 2,
                ManufacturerId = 3
            }
        );
        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent
            {
                PCId = 1,
                ComponentCode = "0020012F",
                Amount = 2
            },
            new PCComponent
            {
                PCId = 2,
                ComponentCode = "0020012F",
                Amount = 3
            },
            new PCComponent
            {
                PCId = 3,
                ComponentCode = "0020012F",
                Amount = 2
            },new PCComponent
            {
                PCId = 1,
                ComponentCode = "000012F",
                Amount = 23
            }
        );
    }
}