using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace ClinicaVida.Web.Controllers;
public class ConsultasController : Controller
{
    [HttpGet]
    public IActionResult Agendar()
    {
        CarregarListas();
        return View(new Consulta { Data = DateTime.Today });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Agendar(Consulta consulta)
    {
        foreach (var (campo, mensagem) in new[]
        {
            ("PacienteId", "Selecione o paciente."),
            ("MedicoId", "Selecione o médico."),
            ("Data", "Informe a data da consulta."),
            ("Horario", "Informe o horário da consulta.")
        })
        {
            if (string.IsNullOrWhiteSpace(Request.Form[campo]))
            {
                ModelState.Remove(campo);
                ModelState.AddModelError(campo, mensagem);
            }
        }
        if (consulta.Data.Date <= DateTime.Today) ModelState.AddModelError("Data", "A consulta precisa ser em uma data futura.");
        if (consulta.Horario < TimeSpan.FromHours(7) || consulta.Horario >= TimeSpan.FromHours(19)) ModelState.AddModelError("Horario", "A Clínica Vida+ atende das 07h às 19h.");
        if (!ClinicaEmMemoria.Pacientes.Any(p => p.Id == consulta.PacienteId)) ModelState.AddModelError("PacienteId", "Selecione um paciente válido.");
        if (!ClinicaEmMemoria.Medicos.Any(m => m.Id == consulta.MedicoId)) ModelState.AddModelError("MedicoId", "Selecione um médico válido.");
        if (!ModelState.IsValid)
        {
            CarregarListas();
            return View(consulta);
        }
        consulta.Id = ClinicaEmMemoria.Consultas.Count + 1;
        ClinicaEmMemoria.Consultas.Add(consulta);
        return RedirectToAction(nameof(Confirmacao), new { id = consulta.Id });
    }
    [HttpGet]
    public IActionResult Confirmacao(int id)
    {
        var consulta = ClinicaEmMemoria.Consultas.FirstOrDefault(c => c.Id == id);
        if (consulta is null) return NotFound();
        ViewBag.NomePaciente = ClinicaEmMemoria.Pacientes.First(p => p.Id == consulta.PacienteId).Nome;
        ViewBag.NomeMedico = ClinicaEmMemoria.Medicos.First(m => m.Id == consulta.MedicoId).Nome;
        return View(consulta);
    }
    private void CarregarListas()
    {
        ViewBag.Pacientes = new SelectList(ClinicaEmMemoria.Pacientes, "Id", "Nome");
        ViewBag.Medicos = new SelectList(ClinicaEmMemoria.Medicos, "Id", "Nome");
    }
}
