using System.ComponentModel.DataAnnotations;

namespace PracticasPoliciaMVC.Models;

public class OrdenTaller
{
    public int Id { get; set; }

    public int VehiculoId { get; set; }
    public Vehiculo Vehiculo { get; set; } = null!;

    public DateTime FechaIngreso { get; set; } = DateTime.Now;
    public DateTime? FechaEgreso { get; set; }
    public int KilometrajeIngreso { get; set; }

    [Required, StringLength(500)]
    public string FallaReportada { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? TrabajoRealizado { get; set; }

    [Required, StringLength(20)]
    public string EstadoOrden { get; set; } = "Abierta"; // Abierta, Finalizada

    public ICollection<DetalleRepuestoOrden> RepuestosUtilizados { get; set; } = new List<DetalleRepuestoOrden>();
}