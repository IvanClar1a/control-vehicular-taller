using Microsoft.EntityFrameworkCore;
using PracticasPoliciaMVC.Data;
using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Repositories;

public class OrdenTallerRepository : IOrdenTallerRepository
{
    private readonly ApplicationDbContext _context;

    public OrdenTallerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrdenTaller>> GetAllAsync()
    {
        return await _context.OrdenesTaller
            .Include(o => o.Vehiculo)
            .Include(o => o.RepuestosUtilizados)
                .ThenInclude(d => d.Repuesto)
            .OrderByDescending(o => o.FechaIngreso)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<OrdenTaller?> GetByIdConDetallesAsync(int id)
    {
        return await _context.OrdenesTaller
            .Include(o => o.Vehiculo)
            .Include(o => o.RepuestosUtilizados)
                .ThenInclude(d => d.Repuesto)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task AddAsync(OrdenTaller orden)
    {
        await _context.OrdenesTaller.AddAsync(orden);

        // Actualiza el estado del vehículo a "En Taller"
        var vehiculo = await _context.Vehiculos.FindAsync(orden.VehiculoId);
        if (vehiculo != null)
        {
            vehiculo.Estado = "En Taller";
            if (orden.KilometrajeIngreso > vehiculo.KilometrajeActual)
                vehiculo.KilometrajeActual = orden.KilometrajeIngreso;
        }

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(OrdenTaller orden)
    {
        _context.OrdenesTaller.Update(orden);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> AgregarRepuestoAsync(int ordenId, int repuestoId, int cantidad)
    {
        var repuesto = await _context.Repuestos.FindAsync(repuestoId);
        if (repuesto == null || repuesto.StockActual < cantidad || cantidad <= 0)
            return false;

        // Descuenta stock
        repuesto.StockActual -= cantidad;

        var detalle = new DetalleRepuestoOrden
        {
            OrdenTallerId = ordenId,
            RepuestoId = repuestoId,
            CantidadUsada = cantidad,
            PrecioHistorico = repuesto.PrecioUnitario
        };

        await _context.DetallesRepuestosOrden.AddAsync(detalle);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task CerrarOrdenAsync(int id, string trabajoRealizado)
    {
        var orden = await _context.OrdenesTaller
            .Include(o => o.Vehiculo)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (orden == null) return;

        orden.TrabajoRealizado = trabajoRealizado;
        orden.FechaEgreso = DateTime.Now;
        orden.EstadoOrden = "Finalizada";

        if (orden.Vehiculo != null)
            orden.Vehiculo.Estado = "Operativo";

        await _context.SaveChangesAsync();
    }
}