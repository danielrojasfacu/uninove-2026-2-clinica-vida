using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVida.Web.Controllers;

[Authorize(Roles = "Recepcao")]
public class PacientesController : Controller
{
    private readonly ClinicaContext _context;
    public PacientesController(ClinicaContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Pacientes.OrderBy(p => p.Nome).ToListAsync());
    public async Task<IActionResult> Details(int? id)
    {
        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        return paciente is null ? NotFound() : View(paciente);
    }
    [ActionName("Historico")]
    public async Task<IActionResult> History(int? id)
    {
        var paciente = await _context.Pacientes.Include(p => p.Consultas.OrderByDescending(c => c.Data).ThenByDescending(c => c.Horario)).ThenInclude(c => c.Medico).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return paciente is null ? NotFound() : View(paciente);
    }
    public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Cpf,DataNascimento,Telefone,Email")] Paciente paciente)
    {
        if (await _context.Pacientes.AnyAsync(p => p.Cpf == paciente.Cpf)) ModelState.AddModelError(nameof(Paciente.Cpf), "CPF já cadastrado.");
        if (!ModelState.IsValid) return View(paciente);
        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Paciente {paciente.Nome} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int? id)
    {
        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        return paciente is null ? NotFound() : View(paciente);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Cpf,DataNascimento,Telefone,Email")] Paciente paciente)
    {
        if (id != paciente.Id) return NotFound();
        if (await _context.Pacientes.AnyAsync(p => p.Cpf == paciente.Cpf && p.Id != id)) ModelState.AddModelError(nameof(Paciente.Cpf), "CPF já cadastrado.");
        if (!ModelState.IsValid) return View(paciente);
        if (!await _context.Pacientes.AnyAsync(p => p.Id == id)) return NotFound();
        _context.Update(paciente);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Cadastro atualizado.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int? id)
    {
        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        return paciente is null ? NotFound() : View(paciente);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is null) return NotFound();
        _context.Pacientes.Remove(paciente);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { TempData["Erro"] = "Não é possível excluir um paciente com consultas."; return RedirectToAction(nameof(Index)); }
        TempData["Sucesso"] = "Paciente excluído.";
        return RedirectToAction(nameof(Index));
    }
}
