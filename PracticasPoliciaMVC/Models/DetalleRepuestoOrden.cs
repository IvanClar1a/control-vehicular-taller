using System.ComponentModel.DataAnnotations.Schema;

namespace PracticasPoliciaMVC.Models;

public class DetalleRepuestoOrden
{
    public int Id { get; set; }

    public int OrdenTallerId { get; set; }
    public OrdenTaller OrdenTaller { get; set; } = null!;

    public int RepuestoId { get; set; }
    public Repuesto Repuesto { get; set; } = null!;

    public int CantidadUsada { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioHistorico { get; set; }
}