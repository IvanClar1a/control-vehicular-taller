using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PracticasPoliciaMVC.DTOs;
using PracticasPoliciaMVC.Models;
using PracticasPoliciaMVC.Repositories;

namespace PracticasPoliciaMVC.Controllers;

public class VehiculosController : Controller
{
    private readonly IVehiculoRepository _repository;
    private readonly IMapper _mapper;

    public VehiculosController(IVehiculoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var vehiculos = await _repository.GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<VehiculoDto>>(vehiculos);
        return View(dtos);
    }

    public IActionResult Create()
    {
        return View(new VehiculoDto { Anio = DateTime.Now.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehiculoDto dto)
    {
        if (await _repository.ExistePatenteAsync(dto.Patente))
        {
            ModelState.AddModelError("Patente", "Ya existe un vehículo registrado con esa patente.");
        }

        if (!ModelState.IsValid)
            return View(dto);

        var vehiculo = _mapper.Map<Vehiculo>(dto);
        vehiculo.Patente = vehiculo.Patente.ToUpper().Trim();

        await _repository.AddAsync(vehiculo);
        TempData["Success"] = "Vehículo registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);
        if (vehiculo == null) return NotFound();

        return View(_mapper.Map<VehiculoDto>(vehiculo));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VehiculoDto dto)
    {
        if (id != dto.Id) return BadRequest();

        if (await _repository.ExistePatenteAsync(dto.Patente, id))
        {
            ModelState.AddModelError("Patente", "Ya existe otro vehículo con esa patente.");
        }

        if (!ModelState.IsValid)
            return View(dto);

        var vehiculo = _mapper.Map<Vehiculo>(dto);
        vehiculo.Patente = vehiculo.Patente.ToUpper().Trim();

        await _repository.UpdateAsync(vehiculo);
        TempData["Success"] = "Vehículo actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.DeleteAsync(id);
        TempData["Success"] = "Vehículo eliminado.";
        return RedirectToAction(nameof(Index));
    }
}