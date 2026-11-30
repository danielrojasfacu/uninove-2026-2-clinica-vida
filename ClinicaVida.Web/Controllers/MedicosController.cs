using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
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
    public async Task<IActionResult> Create()
    {
        await LoadSpecialties();
        return View("Form", new Medico());
    }

    [Authorize(Roles = "Recepcao"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Crm,EspecialidadeId")] Medico input)
    {
        return await SaveDoctor(new Medico(), input);
    }

    [Authorize(Roles = "Recepcao"), HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await context.Medicos.FindAsync(id);
        if (doctor is null) return NotFound();
        await LoadSpecialties();
        return View("Form", doctor);
    }

    [Authorize(Roles = "Recepcao"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Nome,Crm,EspecialidadeId")] Medico input)
    {
        var doctor = await context.Medicos.FindAsync(id);
        if (doctor is null) return NotFound();
        return await SaveDoctor(doctor, input);
    }

    private async Task<IActionResult> SaveDoctor(Medico doctor, Medico input)
    {
        input.Id = doctor.Id;
        if (!await context.Especialidades.AnyAsync(s => s.Id == input.EspecialidadeId))
            ModelState.AddModelError(nameof(Medico.EspecialidadeId), "Selecione uma especialidade válida.");

        if (ModelState.IsValid)
        {
            doctor.Nome = input.Nome.Trim();
            doctor.Crm = input.Crm.Trim();
            doctor.EspecialidadeId = input.EspecialidadeId;
            if (doctor.Id == 0) context.Medicos.Add(doctor);
            try
            {
                await context.SaveChangesAsync();
                TempData["Sucesso"] = "Médico salvo.";
                return RedirectToAction(nameof(Details), new { id = doctor.Id });
            }
            catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
            {
                ModelState.AddModelError(nameof(Medico.Crm), "CRM já cadastrado.");
            }
            catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1452 })
            {
                ModelState.AddModelError(nameof(Medico.EspecialidadeId), "Selecione uma especialidade válida.");
            }
        }

        await LoadSpecialties();
        return View("Form", input);
    }

    private async Task LoadSpecialties()
    {
        ViewBag.Especialidades = new SelectList(
            await context.Especialidades.AsNoTracking().OrderBy(s => s.Nome).ToListAsync(),
            nameof(Especialidade.Id), nameof(Especialidade.Nome));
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
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1451 })
        {
            TempData["Erro"] = "Não é possível excluir um médico que já tem consultas.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Sucesso"] = "Médico excluído.";
        return RedirectToAction(nameof(Index));
    }
}
