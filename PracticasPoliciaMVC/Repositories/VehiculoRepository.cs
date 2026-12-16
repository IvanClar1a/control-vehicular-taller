using Microsoft.EntityFrameworkCore;
using PracticasPoliciaMVC.Data;
using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly ApplicationDbContext _context;

    public VehiculoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vehiculo>> GetAllAsync()
    {
        return await _context.Vehiculos
            .Include(v => v.OrdenesTaller)
            .OrderBy(v => v.Patente)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Vehiculo?> GetByIdAsync(int id)
    {
        return await _context.Vehiculos
            .Include(v => v.OrdenesTaller)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> ExistePatenteAsync(string patente, int? excludeId = null)
    {
        return await _context.Vehiculos
            .AnyAsync(v => v.Patente.ToLower() == patente.ToLower()
                           && (!excludeId.HasValue || v.Id != excludeId.Value));
    }

    public async Task AddAsync(Vehiculo vehiculo)
    {
        await _context.Vehiculos.AddAsync(vehiculo);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Vehiculo vehiculo)
    {
        _context.Vehiculos.Update(vehiculo);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(id);
        if (vehiculo != null)
        {
            _context.Vehiculos.Remove(vehiculo);
            await _context.SaveChangesAsync();
        }
    }
}