
namespace ExoApi.DTOs;

/// <summary>
/// Representa a resposta de autenticação do usuário.
/// </summary>
public class LoginRespostaDto
{
    /// <summary>
    /// Mensagem de confirmação do login.
    /// </summary>
    public string Mensagem { get; set; } = string.Empty;

    /// <summary>
    /// Token JWT utilizado na autenticação.
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
