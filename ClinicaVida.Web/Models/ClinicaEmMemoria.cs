namespace ClinicaVida.Web.Models;
public static class ClinicaEmMemoria
{
    public static List<Especialidade> Especialidades { get; } = new()
    {
        new() { Id = 1, Nome = "Cardiologia", Descricao = "Coração e vasos" },
        new() { Id = 2, Nome = "Pediatria", Descricao = "Crianças e adolescentes" },
        new() { Id = 3, Nome = "Dermatologia", Descricao = "Pele, cabelos e unhas" },
        new() { Id = 4, Nome = "Ortopedia", Descricao = "Ossos, músculos e articulações" }
    };
    public static List<Medico> Medicos { get; } = new()
    {
        new() { Id = 1, Nome = "Dra. Marta Lisboa", Crm = "55307", EspecialidadeId = 1 },
        new() { Id = 2, Nome = "Dr. Caio Nunes", Crm = "41880", EspecialidadeId = 2 },
        new() { Id = 3, Nome = "Dra. Helena Prado", Crm = "34211", EspecialidadeId = 1 },
        new() { Id = 4, Nome = "Dr. Ivo Reis", Crm = "60912", EspecialidadeId = 4 },
        new() { Id = 5, Nome = "Dra. Sofia Brandão", Crm = "62145", EspecialidadeId = 2 },
        new() { Id = 6, Nome = "Dr. Otávio Lemos", Crm = "70233", EspecialidadeId = 3 }
    };
}
