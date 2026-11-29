using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Models;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController : Controller
{
    public IActionResult Index()
    {
        ViewBag.MedicosPorEspecialidade = ClinicaEmMemoria.Especialidades.ToDictionary(e => e.Id, e => ClinicaEmMemoria.Medicos.Count(m => m.EspecialidadeId == e.Id));
        return View(ClinicaEmMemoria.Especialidades);
    }

    public IActionResult Details(int id, string? nome)
    {
        if (id < 1 || id > 3) return NotFound();
        ViewData["Id"] = id;
        ViewData["Nome"] = nome;
        return View();
    }
}
