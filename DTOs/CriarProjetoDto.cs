
using System;
using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

/// <summary>
/// Representa os dados necessários para cadastrar um novo projeto.
/// </summary>
public class CriarProjetoDto
{
    /// <summary>
    /// Nome do projeto. Campo obrigatório, limitado a 150 caracteres.
    /// </summary>
    [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Descrição do projeto, limitada a 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Descricao { get; set; }

    /// <summary>
    /// Data prevista para o início do projeto.
    /// </summary>
    public DateTime? DataInicio { get; set; }

    /// <summary>
    /// Data prevista para o término do projeto.
    /// </summary>
    public DateTime? DataFim { get; set; }

    /// <summary>
    /// Situação atual do projeto. Por padrão, recebe "Planejado".
    /// </summary>
    [StringLength(30)]
    public string Status { get; set; } = "Planejado";
}
