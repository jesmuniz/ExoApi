
using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

/// <summary>
/// Representa os dados necessários para autenticar um usuário.
/// </summary>
public class LoginUsuarioDto
{
    /// <summary>
    /// Endereço de e-mail utilizado na autenticação.
    /// </summary>
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha utilizada na autenticação.
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}
