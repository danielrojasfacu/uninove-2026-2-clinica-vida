using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using ClinicaVida.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVida.Web.Controllers;

[Authorize(Roles = "Recepcao")]
public class ConsultasController(ClinicaContext context) : Controller
{
    private const string ChaveEspecialidade = "AgendamentoEspecialidadeId";
    private const string ChaveMedico = "AgendamentoMedicoId";
    private const string CookieUnidade = "unidade-preferida";
    private static readonly string[] Unidades = ["Tatuapé", "Santana", "Vila Mariana"];

    public async Task<IActionResult> Index(DateTime? data)
    {
        var dia = data?.Date ?? DateTime.Today;
        ViewData["Data"] = dia;
        return View(await context.Consultas.Include(c => c.Paciente).Include(c => c.Medico).ThenInclude(m => m!.Especialidade).Where(c => c.Data == dia).OrderBy(c => c.Horario).AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Relatorio()
    {
        var dados = await context.Consultas.GroupBy(c => c.Medico!.Especialidade!.Nome)
            .Select(g => new RelatorioItemViewModel { Especialidade = g.Key, Total = g.Count() }).OrderByDescending(x => x.Total).ToListAsync();
        return View(dados);
    }

    [AllowAnonymous]
    public IActionResult Solicitar() => View();

    [HttpGet]
    public async Task<IActionResult> Agendar(int? especialidadeId)
    {
        ViewBag.Especialidades = new SelectList(await context.Especialidades.OrderBy(e => e.Nome).ToListAsync(), "Id", "Nome", especialidadeId);
        ViewBag.Medicos = new SelectList(await context.Medicos.Where(m => especialidadeId == null || m.EspecialidadeId == especialidadeId).OrderBy(m => m.Nome).ToListAsync(), "Id", "Nome");
        ViewBag.Unidades = new SelectList(Unidades, Request.Cookies[CookieUnidade]);
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Agendar(int especialidadeId, int medicoId, string? unidade)
    {
        var medico = await context.Medicos.FindAsync(medicoId);
        if (medico is null || (especialidadeId != 0 && medico.EspecialidadeId != especialidadeId) || !Unidades.Contains(unidade))
        {
            TempData["Aviso"] = "Selecione um médico e uma unidade válidos.";
            return RedirectToAction(nameof(Agendar), new { especialidadeId });
        }
        HttpContext.Session.SetInt32(ChaveEspecialidade, medico.EspecialidadeId);
        HttpContext.Session.SetInt32(ChaveMedico, medico.Id);
        Response.Cookies.Append(CookieUnidade, unidade!, new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30), HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, IsEssential = true });
        return RedirectToAction(nameof(AgendarHorario));
    }

    [HttpGet]
    public async Task<IActionResult> AgendarHorario()
    {
        var medicoId = HttpContext.Session.GetInt32(ChaveMedico);
        if (medicoId is null) { TempData["Aviso"] = "Comece pela escolha do médico."; return RedirectToAction(nameof(Agendar)); }
        await CarregarEtapa2(medicoId.Value);
        return View(new Consulta { Data = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AgendarHorario(Consulta consulta)
    {
        var medicoId = HttpContext.Session.GetInt32(ChaveMedico);
        if (medicoId is null) { TempData["Aviso"] = "Sua sessão expirou. Comece de novo."; return RedirectToAction(nameof(Agendar)); }
        consulta.MedicoId = medicoId.Value;
        ModelState.Remove(nameof(Consulta.MedicoId));
        if (consulta.Data.Date <= DateTime.Today) ModelState.AddModelError("Data", "A consulta precisa ser em uma data futura.");
        if (consulta.Horario < TimeSpan.FromHours(7) || consulta.Horario >= TimeSpan.FromHours(19)) ModelState.AddModelError("Horario", "A Clínica Vida+ atende das 07h às 19h.");
        if (await context.Consultas.AnyAsync(c => c.MedicoId == medicoId && c.Data == consulta.Data.Date && c.Horario == consulta.Horario))
            ModelState.AddModelError("Horario", "Este horário já está ocupado.");
        if (!await context.Pacientes.AnyAsync(p => p.Id == consulta.PacienteId)) ModelState.AddModelError("PacienteId", "Selecione um paciente válido.");
        if (!ModelState.IsValid) { await CarregarEtapa2(medicoId.Value); return View(consulta); }
        context.Consultas.Add(consulta);
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            ModelState.AddModelError("Horario", "Este horário já está ocupado.");
            await CarregarEtapa2(medicoId.Value);
            return View(consulta);
        }
        HttpContext.Session.Remove(ChaveEspecialidade);
        HttpContext.Session.Remove(ChaveMedico);
        TempData["Sucesso"] = "Consulta agendada com sucesso.";
        return RedirectToAction(nameof(Confirmacao), new { id = consulta.Id });
    }

    public async Task<IActionResult> Confirmacao(int id)
    {
        var consulta = await context.Consultas.FirstOrDefaultAsync(c => c.Id == id);
        if (consulta is null) return NotFound();
        ViewBag.PacienteNome = (await context.Pacientes.FindAsync(consulta.PacienteId))?.Nome;
        ViewBag.MedicoNome = (await context.Medicos.FindAsync(consulta.MedicoId))?.Nome;
        return View(consulta);
    }

    private async Task CarregarEtapa2(int medicoId)
    {
        ViewBag.MedicoId = medicoId;
        ViewBag.MedicoNome = (await context.Medicos.FindAsync(medicoId))?.Nome;
        ViewBag.Pacientes = new SelectList(await context.Pacientes.OrderBy(p => p.Nome).ToListAsync(), "Id", "Nome");
    }

    [HttpGet]
    public async Task<JsonResult> MedicosPorEspecialidade(int especialidadeId)
    {
        var medicos = await context.Medicos.Where(m => m.EspecialidadeId == especialidadeId)
            .OrderBy(m => m.Nome).Select(m => new { id = m.Id, nome = m.Nome, crm = m.Crm }).ToListAsync();
        return Json(medicos);
    }

    [HttpGet]
    public async Task<JsonResult> HorariosDisponiveis(int medicoId, DateTime data)
    {
        var ocupados = await context.Consultas.Where(c => c.MedicoId == medicoId && c.Data == data.Date)
            .Select(c => c.Horario).ToListAsync();
        var livres = new List<string>();
        for (var hora = TimeSpan.FromHours(7); hora < TimeSpan.FromHours(19); hora += TimeSpan.FromMinutes(30))
            if (!ocupados.Contains(hora)) livres.Add(hora.ToString(@"hh\:mm"));
        return Json(livres);
    }
}
