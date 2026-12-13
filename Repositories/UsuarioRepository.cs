
using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

/// <summary>
/// Implementa as operações de acesso aos dados dos usuários utilizando Entity Framework Core.
/// </summary>
public class UsuarioRepository : IUsuarioRepository
{
    private readonly ExoApiContext _context;

    /// <summary>
    /// Inicializa o repositório de usuários.
    /// </summary>
    /// <param name="context">Contexto de acesso ao banco de dados.</param>
    public UsuarioRepository(ExoApiContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Cadastra um novo usuário no banco de dados.
    /// </summary>
    /// <param name="usuario">Dados do usuário a ser cadastrado.</param>
    /// <returns>O usuário criado.</returns>
    public async Task<Usuario> CriarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return usuario;
    }

    /// <summary>
    /// Verifica se já existe um usuário cadastrado com o e-mail informado.
    /// </summary>
    /// <param name="email">Endereço de e-mail a ser verificado.</param>
    /// <returns>True se o e-mail já estiver cadastrado; caso contrário, false.</returns>
    public async Task<bool> EmailExisteAsync(string email)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Email == email);
    }

    /// <summary>
    /// Busca um usuário pelo endereço de e-mail.
    /// </summary>
    /// <param name="email">Endereço de e-mail utilizado na busca.</param>
    /// <returns>O usuário encontrado ou null caso não exista.</returns>
    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}
