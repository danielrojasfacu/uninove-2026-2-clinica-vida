using System.ComponentModel.DataAnnotations;
namespace ClinicaVida.Web.Models;
public class Especialidade
{
    public int Id { get; set; }
    [Required, StringLength(80)]
    public string Nome { get; set; } = string.Empty;
    [StringLength(200)]
    public string? Descricao { get; set; }
    public ICollection<Medico> Medicos { get; set; } = new List<Medico>();
}
