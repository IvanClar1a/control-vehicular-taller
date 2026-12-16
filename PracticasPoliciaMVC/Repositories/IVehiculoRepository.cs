using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Repositories;

public interface IVehiculoRepository
{
    Task<IEnumerable<Vehiculo>> GetAllAsync();
    Task<Vehiculo?> GetByIdAsync(int id);
    Task<bool> ExistePatenteAsync(string patente, int? excludeId = null);
    Task AddAsync(Vehiculo vehiculo);
    Task UpdateAsync(Vehiculo vehiculo);
    Task DeleteAsync(int id);
}