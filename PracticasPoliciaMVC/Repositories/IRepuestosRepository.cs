using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Repositories;

public interface IRepuestoRepository
{
    Task<IEnumerable<Repuesto>> GetAllAsync();
    Task<Repuesto?> GetByIdAsync(int id);
    Task<bool> ExisteCodigoAsync(string codigo, int? excludeId = null);
    Task AddAsync(Repuesto repuesto);
    Task UpdateAsync(Repuesto repuesto);
    Task DeleteAsync(int id);
}