using ClinicaVida.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ClinicaVida.Web.Data;

public class ClinicaContext(DbContextOptions<ClinicaContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Medico> Medicos => Set<Medico>();
    public DbSet<Especialidade> Especialidades => Set<Especialidade>();
    public DbSet<Consulta> Consultas => Set<Consulta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Especialidade>().HasData(
            new Especialidade { Id = 1, Nome = "Clínica Geral", Descricao = "Rotina e encaminhamentos" },
            new Especialidade { Id = 2, Nome = "Cardiologia", Descricao = "Coração e circulação" },
            new Especialidade { Id = 3, Nome = "Pediatria", Descricao = "Crianças e adolescentes" },
            new Especialidade { Id = 4, Nome = "Dermatologia", Descricao = "Pele, cabelos e unhas" });
        modelBuilder.Entity<Medico>().HasData(
            new Medico { Id = 1, Nome = "Dra. Helena Braga", Crm = "SP-100234", EspecialidadeId = 1 },
            new Medico { Id = 2, Nome = "Dr. Paulo Nakano", Crm = "SP-118907", EspecialidadeId = 2 },
            new Medico { Id = 3, Nome = "Dra. Renata Vasques", Crm = "SP-127450", EspecialidadeId = 3 },
            new Medico { Id = 4, Nome = "Dr. Caio Bertoldi", Crm = "SP-133098", EspecialidadeId = 4 });
    }
}
