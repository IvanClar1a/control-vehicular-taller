using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PracticasPoliciaMVC.DTOs;
using PracticasPoliciaMVC.Models;
using PracticasPoliciaMVC.Repositories;

namespace PracticasPoliciaMVC.Controllers;

public class RepuestosController : Controller
{
    private readonly IRepuestoRepository _repository;
    private readonly IMapper _mapper;

    public RepuestosController(IRepuestoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var repuestos = await _repository.GetAllAsync();
        return View(_mapper.Map<IEnumerable<RepuestoDto>>(repuestos));
    }

    public IActionResult Create()
    {
        return View(new RepuestoDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RepuestoDto dto)
    {
        if (await _repository.ExisteCodigoAsync(dto.Codigo))
        {
            ModelState.AddModelError("Codigo", "Ya existe un repuesto con ese código.");
        }

        if (!ModelState.IsValid)
            return View(dto);

        var repuesto = _mapper.Map<Repuesto>(dto);
        repuesto.Codigo = repuesto.Codigo.ToUpper().Trim();

        await _repository.AddAsync(repuesto);
        TempData["Success"] = "Repuesto cargado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var repuesto = await _repository.GetByIdAsync(id);
        if (repuesto == null) return NotFound();

        return View(_mapper.Map<RepuestoDto>(repuesto));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RepuestoDto dto)
    {
        if (id != dto.Id) return BadRequest();

        if (await _repository.ExisteCodigoAsync(dto.Codigo, id))
        {
            ModelState.AddModelError("Codigo", "Ya existe otro repuesto con ese código.");
        }

        if (!ModelState.IsValid)
            return View(dto);

        var repuesto = _mapper.Map<Repuesto>(dto);
        repuesto.Codigo = repuesto.Codigo.ToUpper().Trim();

        await _repository.UpdateAsync(repuesto);
        TempData["Success"] = "Repuesto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.DeleteAsync(id);
        TempData["Success"] = "Repuesto eliminado.";
        return RedirectToAction(nameof(Index));
    }
}