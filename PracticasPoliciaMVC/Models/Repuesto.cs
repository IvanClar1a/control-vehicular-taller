using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticasPoliciaMVC.Models;

public class Repuesto
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public int StockActual { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioUnitario { get; set; }

    public ICollection<DetalleRepuestoOrden> OrdenesDondeSeUso { get; set; } = new List<DetalleRepuestoOrden>();
}