
using System;
using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

/// <summary>
/// Representa os dados necessários para atualizar um projeto existente.
/// </summary>
public class AtualizarProjetoDto
{
    /// <summary>
    /// Nome do projeto.
    /// </summary>
    [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Descrição do projeto.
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
    /// Situação atual do projeto.
    /// </summary>
    [Required(ErrorMessage = "O status do projeto é obrigatório.")]
    [StringLength(30)]
    public string Status { get; set; } = "Planejado";
}
