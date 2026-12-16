using System.ComponentModel.DataAnnotations;

namespace PracticasPoliciaMVC.Models;

public class Vehiculo
{
    public int Id { get; set; }

    [Required, StringLength(15)]
    public string Patente { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Marca { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Modelo { get; set; } = string.Empty;

    public int Anio { get; set; }
    public int KilometrajeActual { get; set; }

    [Required, StringLength(20)]
    public string Estado { get; set; } = "Operativo"; // Operativo, En Taller, Baja

    public ICollection<OrdenTaller> OrdenesTaller { get; set; } = new List<OrdenTaller>();
}