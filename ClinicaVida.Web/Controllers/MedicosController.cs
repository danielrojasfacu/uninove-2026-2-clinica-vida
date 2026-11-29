using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace ClinicaVida.Web.Controllers;
public class MedicosController(ClinicaContext context) : Controller
{
    public async Task<IActionResult> Index(int? especialidadeId)
    {
        var medicos = context.Medicos.Include(m => m.Especialidade).AsNoTracking().AsQueryable();
        if (especialidadeId is not null) medicos = medicos.Where(m => m.EspecialidadeId == especialidadeId);
        ViewBag.Especialidades = await context.Especialidades.ToListAsync();
        return View(await medicos.OrderBy(m => m.Nome).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var medico = await context.Medicos.Include(m => m.Especialidade).FirstOrDefaultAsync(m => m.Id == id);
        if (medico is null) return NotFound();
        return View(medico);
    }

    [Authorize(Roles = "Recepcao"), HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var medico = await context.Medicos.FindAsync(id);
        return medico is null ? NotFound() : View(medico);
    }

    [Authorize(Roles = "Recepcao"), HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medico = await context.Medicos.FindAsync(id);
        if (medico is null) return NotFound();
        context.Medicos.Remove(medico);
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir um médico que já tem consultas.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Sucesso"] = "Médico excluído.";
        return RedirectToAction(nameof(Index));
    }
}
