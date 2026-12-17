using Microsoft.EntityFrameworkCore;
using PracticasPoliciaMVC.Data;
using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Repositories;

public class RepuestoRepository : IRepuestoRepository
{
    private readonly ApplicationDbContext _context;

    public RepuestoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Repuesto>> GetAllAsync()
    {
        return await _context.Repuestos
            .OrderBy(r => r.Nombre)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Repuesto?> GetByIdAsync(int id)
    {
        return await _context.Repuestos.FindAsync(id);
    }

    public async Task<bool> ExisteCodigoAsync(string codigo, int? excludeId = null)
    {
        return await _context.Repuestos
            .AnyAsync(r => r.Codigo.ToLower() == codigo.ToLower()
                           && (!excludeId.HasValue || r.Id != excludeId.Value));
    }

    public async Task AddAsync(Repuesto repuesto)
    {
        await _context.Repuestos.AddAsync(repuesto);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Repuesto repuesto)
    {
        _context.Repuestos.Update(repuesto);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var repuesto = await _context.Repuestos.FindAsync(id);
        if (repuesto != null)
        {
            _context.Repuestos.Remove(repuesto);
            await _context.SaveChangesAsync();
        }
    }
}