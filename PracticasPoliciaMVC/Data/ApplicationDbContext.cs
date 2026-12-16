using Microsoft.EntityFrameworkCore;
using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<OrdenTaller> OrdenesTaller => Set<OrdenTaller>();
    public DbSet<Repuesto> Repuestos => Set<Repuesto>();
    public DbSet<DetalleRepuestoOrden> DetallesRepuestosOrden => Set<DetalleRepuestoOrden>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Evita patentes duplicadas en la base de datos
        modelBuilder.Entity<Vehiculo>()
            .HasIndex(v => v.Patente)
            .IsUnique();

        // Evita códigos de repuesto duplicados
        modelBuilder.Entity<Repuesto>()
            .HasIndex(r => r.Codigo)
            .IsUnique();
    }
}