using System.ComponentModel.DataAnnotations;
using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.DTOs;

public class OrdenTallerDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Seleccioná un vehículo")]
    [Display(Name = "Vehículo")]
    public int VehiculoId { get; set; }

    public string? VehiculoInfo { get; set; }

    [Display(Name = "Fecha de Ingreso")]
    public DateTime FechaIngreso { get; set; } = DateTime.Now;

    [Display(Name = "Fecha de Egreso")]
    public DateTime? FechaEgreso { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo")]
    [Display(Name = "Km de Ingreso")]
    public int KilometrajeIngreso { get; set; }

    [Required(ErrorMessage = "Describí la falla reportada")]
    [Display(Name = "Falla Reportada")]
    public string FallaReportada { get; set; } = string.Empty;

    [Display(Name = "Trabajo Realizado")]
    public string? TrabajoRealizado { get; set; }

    public string EstadoOrden { get; set; } = "Abierta";

    // Para el detalle de repuestos usados en la orden
    public List<DetalleRepuestoOrden> DetallesRepuestos { get; set; } = new();
    public decimal TotalRepuestos => DetallesRepuestos.Sum(d => d.CantidadUsada * d.PrecioHistorico);
}