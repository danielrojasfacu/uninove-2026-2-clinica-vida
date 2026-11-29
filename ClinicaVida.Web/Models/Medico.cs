using System.ComponentModel.DataAnnotations;
namespace ClinicaVida.Web.Models;
public class Medico
{
    public int Id { get; set; }
    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Crm { get; set; } = string.Empty;
    public int EspecialidadeId { get; set; }
    public Especialidade? Especialidade { get; set; }
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
