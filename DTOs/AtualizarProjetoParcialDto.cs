
using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

/// <summary>
/// Define os campos que podem ser atualizados parcialmente em um projeto.
/// </summary>
public class AtualizarProjetoParcialDto
{
    /// <summary>
    /// Novo nome do projeto.
    /// </summary>
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string? Nome { get; set; }

    /// <summary>
    /// Nova descrição do projeto.
    /// </summary>
    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
    public string? Descricao { get; set; }

    /// <summary>
    /// Novo status do projeto.
    /// </summary>
    [StringLength(30, ErrorMessage = "O status deve ter no máximo 30 caracteres.")]
    public string? Status { get; set; }
}
