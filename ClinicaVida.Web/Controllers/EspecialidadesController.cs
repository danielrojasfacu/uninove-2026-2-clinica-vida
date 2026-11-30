using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MySqlConnector;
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

    public async Task<IActionResult> Details(int id)
    {
        var especialidade = await context.Especialidades.FindAsync(id);
        if (especialidade is null) return NotFound();
        return View(especialidade);
    }

    [Authorize(Roles = "Recepcao"), HttpGet]
    public IActionResult Create() => View("Form", new Especialidade());

    [Authorize(Roles = "Recepcao"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Descricao")] Especialidade input)
    {
        if (!ModelState.IsValid) return View("Form", input);
        input.Nome = input.Nome.Trim();
        context.Especialidades.Add(input);
        await context.SaveChangesAsync();
        TempData["Sucesso"] = "Especialidade cadastrada.";
        return RedirectToAction(nameof(Details), new { id = input.Id });
    }

    [Authorize(Roles = "Recepcao"), HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var specialty = await context.Especialidades.FindAsync(id);
        return specialty is null ? NotFound() : View("Form", specialty);
    }

    [Authorize(Roles = "Recepcao"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Nome,Descricao")] Especialidade input)
    {
        var specialty = await context.Especialidades.FindAsync(id);
        if (specialty is null) return NotFound();
        input.Id = id;
        if (!ModelState.IsValid) return View("Form", input);

        specialty.Nome = input.Nome.Trim();
        specialty.Descricao = input.Descricao;
        await context.SaveChangesAsync();
        TempData["Sucesso"] = "Especialidade atualizada.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Recepcao"), HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var specialty = await context.Especialidades.FindAsync(id);
        return specialty is null ? NotFound() : View(specialty);
    }

    [Authorize(Roles = "Recepcao"), HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var specialty = await context.Especialidades.FindAsync(id);
        if (specialty is null) return NotFound();
        context.Especialidades.Remove(specialty);
        try
        {
            await context.SaveChangesAsync();
            TempData["Sucesso"] = "Especialidade excluída.";
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1451 })
        {
            TempData["Erro"] = "Não é possível excluir uma especialidade que tem médicos.";
        }
        return RedirectToAction(nameof(Index));
    }
}
