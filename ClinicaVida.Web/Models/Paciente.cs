using System.ComponentModel.DataAnnotations;
namespace ClinicaVida.Web.Models;
public class Paciente
{
    public int Id { get; set; }
    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;
    [Display(Name = "CPF")]
    [Required(ErrorMessage = "Informe o CPF do paciente.")]
    [StringLength(14, MinimumLength = 14, ErrorMessage = "O CPF tem 14 caracteres com a máscara.")]
    [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "Use o formato 000.000.000-00.")]
    public string Cpf { get; set; } = string.Empty;
    [DataType(DataType.Date)]
    public DateTime DataNascimento { get; set; }
    [StringLength(20)]
    public string? Telefone { get; set; }
    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }
    public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}
