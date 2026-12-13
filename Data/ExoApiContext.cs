
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data;

/// <summary>
/// Representa o contexto de acesso ao banco de dados da ExoApi.
/// </summary>
public class ExoApiContext : DbContext
{
    /// <summary>
    /// Inicializa o contexto com as opções de configuração do Entity Framework Core.
    /// </summary>
    /// <param name="options">Opções de configuração do contexto.</param>
    public ExoApiContext(DbContextOptions<ExoApiContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Representa a coleção de usuários armazenados no banco de dados.
    /// </summary>
    public DbSet<Usuario> Usuarios { get; set; }

    /// <summary>
    /// Representa a coleção de projetos armazenados no banco de dados.
    /// </summary>
    public DbSet<Projeto> Projetos { get; set; }
}
