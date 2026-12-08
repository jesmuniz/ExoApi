
using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

public class Projeto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }

    [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Planejado";
}
