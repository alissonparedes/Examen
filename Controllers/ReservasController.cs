using HotelApp.Data;
using HotelApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Controllers;

public class ReservasController : Controller
{
    private readonly HotelContext _db;
    public ReservasController(HotelContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Reservas
            .Include(r => r.Habitacion).Include(r => r.Huesped)
            .OrderByDescending(r => r.FechaEntrada).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await CargarListas();
        return View(new Reserva { FechaEntrada = DateTime.Today, FechaSalida = DateTime.Today.AddDays(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("HabitacionId,HuespedId,FechaEntrada,FechaSalida")] Reserva reserva)
    {
        var hab = await _db.Habitaciones.FindAsync(reserva.HabitacionId);

        if (reserva.FechaSalida <= reserva.FechaEntrada)
            ModelState.AddModelError("", "La fecha de salida debe ser posterior a la de entrada.");
        else if (reserva.FechaEntrada < DateTime.Today)
            ModelState.AddModelError("", "La fecha de entrada no puede estar en el pasado.");

        if (hab == null || !hab.Disponible)
            ModelState.AddModelError("", "La habitación no está habilitada para reservas.");
        else if (await HayCruce(reserva.HabitacionId, reserva.FechaEntrada, reserva.FechaSalida))
            ModelState.AddModelError("", "La habitación ya está reservada en esas fechas.");

        if (!ModelState.IsValid)
        {
            await CargarListas();
            return View(reserva);
        }

        reserva.Total = (reserva.FechaSalida - reserva.FechaEntrada).Days * hab.Precio;
        reserva.Estado = "Activa";
        _db.Reservas.Add(reserva);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var r = await _db.Reservas.FindAsync(id);
        if (r != null) { r.Estado = "Cancelada"; await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    // Dos rangos se cruzan si: entrada_nueva < salida_existente Y salida_nueva > entrada_existente
    private Task<bool> HayCruce(int habitacionId, DateTime entrada, DateTime salida) =>
        _db.Reservas.AnyAsync(r => r.HabitacionId == habitacionId
            && r.Estado != "Cancelada"
            && entrada < r.FechaSalida && salida > r.FechaEntrada);

    private async Task CargarListas()
    {
        var habs = (await _db.Habitaciones.Where(h => h.Disponible).OrderBy(h => h.Numero).ToListAsync())
            .Select(h => new { h.HabitacionId, Texto = $"{h.Numero} - {h.Tipo} (${h.Precio}/noche)" });
        var hues = (await _db.Huespedes.OrderBy(h => h.Apellido).ToListAsync())
            .Select(h => new { h.HuespedId, Texto = $"{h.Apellido} {h.Nombre}" });
        ViewBag.Habitaciones = new SelectList(habs, "HabitacionId", "Texto");
        ViewBag.Huespedes = new SelectList(hues, "HuespedId", "Texto");
    }
}
