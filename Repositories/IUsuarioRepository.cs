
using ExoApi.Models;

namespace ExoApi.Repositories;

/// <summary>
/// Define as operações de acesso aos dados dos usuários.
/// </summary>
public interface IUsuarioRepository
{
    /// <summary>
    /// Cadastra um novo usuário.
    /// </summary>
    /// <param name="usuario">Dados do usuário a ser cadastrado.</param>
    /// <returns>O usuário criado.</returns>
    Task<Usuario> CriarAsync(Usuario usuario);

    /// <summary>
    /// Verifica se já existe um usuário cadastrado com o e-mail informado.
    /// </summary>
    /// <param name="email">Endereço de e-mail a ser verificado.</param>
    /// <returns>True se o e-mail já estiver cadastrado; caso contrário, false.</returns>
    Task<bool> EmailExisteAsync(string email);

    /// <summary>
    /// Busca um usuário pelo endereço de e-mail.
    /// </summary>
    /// <param name="email">Endereço de e-mail utilizado na busca.</param>
    /// <returns>O usuário encontrado ou null caso não exista.</returns>
    Task<Usuario?> BuscarPorEmailAsync(string email);
}
