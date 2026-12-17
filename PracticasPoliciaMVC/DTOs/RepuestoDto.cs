using System.ComponentModel.DataAnnotations;

namespace PracticasPoliciaMVC.DTOs;

public class RepuestoDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código es obligatorio"), StringLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int StockActual { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "Ingresá un precio válido")]
    [Display(Name = "Precio Unitario")]
    public decimal PrecioUnitario { get; set; }
}