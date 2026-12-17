using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Repositories;

public interface IOrdenTallerRepository
{
    Task<IEnumerable<OrdenTaller>> GetAllAsync();
    Task<OrdenTaller?> GetByIdConDetallesAsync(int id);
    Task AddAsync(OrdenTaller orden);
    Task UpdateAsync(OrdenTaller orden);
    Task<bool> AgregarRepuestoAsync(int ordenId, int repuestoId, int cantidad);
    Task CerrarOrdenAsync(int id, string trabajoRealizado);
}