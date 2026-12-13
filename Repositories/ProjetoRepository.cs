
using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

/// <summary>
/// Implementa as operações de acesso aos dados dos projetos utilizando Entity Framework Core.
/// </summary>
public class ProjetoRepository : IProjetoRepository
{
    private readonly ExoApiContext _context;

    /// <summary>
    /// Inicializa o repositório de projetos.
    /// </summary>
    /// <param name="context">Contexto de acesso ao banco de dados.</param>
    public ProjetoRepository(ExoApiContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todos os projetos pertencentes a um usuário.
    /// </summary>
    /// <param name="usuarioId">Identificador do usuário proprietário dos projetos.</param>
    /// <returns>Uma coleção de projetos do usuário.</returns>
    public async Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId)
    {
        return await _context.Projetos
            .Where(p => p.UsuarioId == usuarioId)
            .ToListAsync();
    }

    /// <summary>
    /// Busca um projeto pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <returns>O projeto encontrado ou null caso não exista.</returns>
    public async Task<Projeto?> BuscarPorIdAsync(int id)
    {
        return await _context.Projetos.FindAsync(id);
    }

    /// <summary>
    /// Cadastra um novo projeto no banco de dados.
    /// </summary>
    /// <param name="projeto">Dados do projeto a ser cadastrado.</param>
    /// <returns>O projeto criado.</returns>
    public async Task<Projeto> CriarAsync(Projeto projeto)
    {
        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync();

        return projeto;
    }

    /// <summary>
    /// Atualiza os dados de um projeto existente.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <param name="projeto">Novos dados do projeto.</param>
    /// <returns>True se a atualização for realizada; caso contrário, false.</returns>
    public async Task<bool> AtualizarAsync(int id, Projeto projeto)
    {
        var projetoExistente = await _context.Projetos.FindAsync(id);

        if (projetoExistente == null)
            return false;

        projetoExistente.Nome = projeto.Nome;
        projetoExistente.Descricao = projeto.Descricao;
        projetoExistente.DataInicio = projeto.DataInicio;
        projetoExistente.DataFim = projeto.DataFim;
        projetoExistente.Status = projeto.Status;

        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Exclui um projeto do banco de dados.
    /// </summary>
    /// <param name="id">Identificador do projeto a ser excluído.</param>
    /// <returns>True se a exclusão for realizada; caso contrário, false.</returns>
    public async Task<bool> ExcluirAsync(int id)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            return false;

        _context.Projetos.Remove(projeto);
        await _context.SaveChangesAsync();

        return true;
    }
}
