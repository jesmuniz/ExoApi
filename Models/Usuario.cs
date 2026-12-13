
using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

/// <summary>
/// Representa um usuário cadastrado na API.
/// </summary>
public class Usuario
{
    /// <summary>
    /// Identificador único do usuário.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome do usuário.
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Endereço de e-mail do usuário.
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hash da senha do usuário, armazenado para autenticação.
    /// </summary>
    [Required]
    public string SenhaHash { get; set; } = string.Empty;

    /// <summary>
    /// Data e horário de criação do cadastro em UTC.
    /// </summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
