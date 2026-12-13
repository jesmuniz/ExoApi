
using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

/// <summary>
/// Representa um projeto cadastrado na API.
/// </summary>
public class Projeto
{
    /// <summary>
    /// Identificador único do projeto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador do usuário proprietário do projeto.
    /// </summary>
    public int UsuarioId { get; set; }

    /// <summary>
    /// Nome do projeto.
    /// </summary>
    [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Descrição detalhada do projeto.
    /// </summary>
    [StringLength(1000)]
    public string? Descricao { get; set; }

    /// <summary>
    /// Data e horário de criação do projeto em UTC.
    /// </summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data prevista para o início do projeto.
    /// </summary>
    public DateTime? DataInicio { get; set; }

    /// <summary>
    /// Data prevista para o término do projeto.
    /// </summary>
    public DateTime? DataFim { get; set; }

    /// <summary>
    /// Situação atual do projeto.
    /// </summary>
    [StringLength(30)]
    public string Status { get; set; } = "Planejado";
}
