using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Models;
using ClinicaVida.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController(ClinicaContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var especialidades = await context.Especialidades.Include(e => e.Medicos).AsNoTracking().ToListAsync();
        ViewBag.MedicosPorEspecialidade = especialidades.ToDictionary(e => e.Id, e => e.Medicos.Count);
        return View(especialidades);
    }

    public async Task<IActionResult> Details(int id, string? nome)
    {
        var especialidade = await context.Especialidades.FindAsync(id);
        if (especialidade is null) return NotFound();
        ViewData["Id"] = id;
        ViewData["Nome"] = especialidade.Nome;
        return View();
    }
}
