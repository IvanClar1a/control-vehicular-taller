using System.ComponentModel.DataAnnotations;

namespace PracticasPoliciaMVC.DTOs;

public class VehiculoDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La patente es obligatoria"), StringLength(15)]
    public string Patente { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marca es obligatoria"), StringLength(50)]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio"), StringLength(50)]
    public string Modelo { get; set; } = string.Empty;

    [Range(1990, 2030, ErrorMessage = "Ingresá un año válido")]
    public int Anio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo")]
    public int KilometrajeActual { get; set; }

    [Required]
    public string Estado { get; set; } = "Operativo";

    // Campo calculado para el historial
    public int CantidadIngresosTaller { get; set; }
}