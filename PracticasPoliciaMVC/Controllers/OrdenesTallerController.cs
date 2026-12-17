using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PracticasPoliciaMVC.DTOs;
using PracticasPoliciaMVC.Models;
using PracticasPoliciaMVC.Repositories;

namespace PracticasPoliciaMVC.Controllers;

public class OrdenesTallerController : Controller
{
    private readonly IOrdenTallerRepository _ordenRepo;
    private readonly IVehiculoRepository _vehiculoRepo;
    private readonly IRepuestoRepository _repuestoRepo;
    private readonly IMapper _mapper;

    public OrdenesTallerController(
        IOrdenTallerRepository ordenRepo,
        IVehiculoRepository vehiculoRepo,
        IRepuestoRepository repuestoRepo,
        IMapper mapper)
    {
        _ordenRepo = ordenRepo;
        _vehiculoRepo = vehiculoRepo;
        _repuestoRepo = repuestoRepo;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var ordenes = await _ordenRepo.GetAllAsync();
        return View(_mapper.Map<IEnumerable<OrdenTallerDto>>(ordenes));
    }

    public async Task<IActionResult> Create()
    {
        var vehiculos = await _vehiculoRepo.GetAllAsync();
        ViewBag.Vehiculos = new SelectList(
            vehiculos.Select(v => new { v.Id, Texto = $"{v.Patente} - {v.Marca} {v.Modelo}" }),
            "Id", "Texto");
        return View(new OrdenTallerDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdenTallerDto dto)
    {
        if (!ModelState.IsValid)
        {
            var vehiculos = await _vehiculoRepo.GetAllAsync();
            ViewBag.Vehiculos = new SelectList(
                vehiculos.Select(v => new { v.Id, Texto = $"{v.Patente} - {v.Marca} {v.Modelo}" }),
                "Id", "Texto");
            return View(dto);
        }

        var orden = _mapper.Map<OrdenTaller>(dto);
        await _ordenRepo.AddAsync(orden);
        TempData["Success"] = "Orden de taller abierta. El vehículo pasó a estado 'En Taller'.";
        return RedirectToAction(nameof(Details), new { id = orden.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var orden = await _ordenRepo.GetByIdConDetallesAsync(id);
        if (orden == null) return NotFound();

        var repuestos = await _repuestoRepo.GetAllAsync();
        ViewBag.Repuestos = new SelectList(
            repuestos.Where(r => r.StockActual > 0)
                     .Select(r => new { r.Id, Texto = $"{r.Codigo} - {r.Nombre} (Stock: {r.StockActual})" }),
            "Id", "Texto");

        return View(_mapper.Map<OrdenTallerDto>(orden));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarRepuesto(int ordenId, int repuestoId, int cantidad)
    {
        var ok = await _ordenRepo.AgregarRepuestoAsync(ordenId, repuestoId, cantidad);
        if (ok)
            TempData["Success"] = "Repuesto agregado y stock descontado.";
        else
            TempData["Error"] = "No hay stock suficiente o la cantidad es inválida.";

        return RedirectToAction(nameof(Details), new { id = ordenId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cerrar(int id, string trabajoRealizado)
    {
        await _ordenRepo.CerrarOrdenAsync(id, trabajoRealizado ?? "Sin observaciones");
        TempData["Success"] = "Orden finalizada. El vehículo volvió a estado 'Operativo'.";
        return RedirectToAction(nameof(Details), new { id });
    }
}