using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using ClinicaVida.Web.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ClinicaVida.Web.Controllers;

[ApiController, Route("api/consultas"), Authorize]
public class ConsultasApiController(ClinicaContext context) : ControllerBase
{
    private static ConsultaResponse ParaResposta(Consulta c) => new(c.Id, c.PacienteId, c.MedicoId, c.Data.ToString("yyyy-MM-dd"), c.Horario.ToString(@"hh\:mm"), c.Observacoes);
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConsultaResponse>>> GetAppointments([FromQuery] DateTime? data, [FromQuery] int? medicoId)
    {
        var query = context.Consultas.AsQueryable();
        if (data is not null) query = query.Where(c => c.Data == data.Value.Date);
        if (medicoId is not null) query = query.Where(c => c.MedicoId == medicoId);
        return Ok((await query.OrderBy(c => c.Data).ThenBy(c => c.Horario).ToListAsync()).Select(ParaResposta));
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ConsultaResponse>> GetAppointment(int id)
    {
        var consulta = await context.Consultas.FindAsync(id);
        return consulta is null ? NotFound() : Ok(ParaResposta(consulta));
    }
    [HttpPost]
    public async Task<ActionResult<ConsultaResponse>> CreateAppointment(ConsultaRequest dto)
    {
        if (!TimeSpan.TryParse(dto.Horario, out var horario) || horario < TimeSpan.FromHours(7) || horario >= TimeSpan.FromHours(19)) return BadRequest("Horário inválido.");
        if (!await context.Pacientes.AnyAsync(p => p.Id == dto.PacienteId) || !await context.Medicos.AnyAsync(m => m.Id == dto.MedicoId)) return BadRequest("Paciente ou médico inexistente.");
        if (dto.Data == default) return BadRequest("Informe a data.");
        var consulta = new Consulta { PacienteId = dto.PacienteId, MedicoId = dto.MedicoId, Data = dto.Data.Date, Horario = horario, Observacoes = dto.Observacoes };
        context.Consultas.Add(consulta);
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 }) { return Conflict("Este horário já está ocupado."); }
        return CreatedAtAction(nameof(GetAppointment), new { id = consulta.Id }, ParaResposta(consulta));
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAppointment(int id, ConsultaRequest dto)
    {
        var consulta = await context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound();
        if (!TimeSpan.TryParse(dto.Horario, out var horario) || horario < TimeSpan.FromHours(7) || horario >= TimeSpan.FromHours(19) || dto.Data == default) return BadRequest("Data ou horário inválido.");
        if (!await context.Pacientes.AnyAsync(p => p.Id == dto.PacienteId) || !await context.Medicos.AnyAsync(m => m.Id == dto.MedicoId)) return BadRequest("Paciente ou médico inexistente.");
        consulta.PacienteId = dto.PacienteId; consulta.MedicoId = dto.MedicoId; consulta.Data = dto.Data.Date; consulta.Horario = horario; consulta.Observacoes = dto.Observacoes;
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 }) { return Conflict("Este horário já está ocupado."); }
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAppointment(int id)
    {
        var consulta = await context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound();
        context.Consultas.Remove(consulta);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
