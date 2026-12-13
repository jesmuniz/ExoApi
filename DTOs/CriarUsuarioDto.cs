
using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

/// <summary>
/// Representa os dados necessários para cadastrar um novo usuário.
/// </summary>
public class CriarUsuarioDto
{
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
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha utilizada para autenticação do usuário.
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;
}
