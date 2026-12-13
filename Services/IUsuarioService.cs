
using ExoApi.DTOs;

namespace ExoApi.Services;

/// <summary>
/// Define as operações de negócio relacionadas ao cadastro e à autenticação de usuários.
/// </summary>
public interface IUsuarioService
{
    /// <summary>
    /// Realiza o cadastro de um novo usuário.
    /// </summary>
    /// <param name="usuarioDto">Dados necessários para cadastrar o usuário.</param>
    /// <returns>True se o cadastro for realizado; caso contrário, false.</returns>
    Task<bool> CriarAsync(CriarUsuarioDto usuarioDto);

    /// <summary>
    /// Autentica um usuário e gera um token JWT.
    /// </summary>
    /// <param name="loginDto">Dados necessários para realizar a autenticação.</param>
    /// <returns>O token JWT gerado ou null caso a autenticação falhe.</returns>
    Task<string?> LoginAsync(LoginUsuarioDto loginDto);
}
