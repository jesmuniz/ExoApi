
using ExoApi.Models;

namespace ExoApi.Services;

/// <summary>
/// Define as operações de negócio relacionadas ao gerenciamento de projetos.
/// </summary>
public interface IProjetoService
{
    /// <summary>
    /// Lista todos os projetos pertencentes a um usuário.
    /// </summary>
    /// <param name="usuarioId">Identificador do usuário proprietário dos projetos.</param>
    /// <returns>Uma coleção de projetos do usuário.</returns>
    Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId);

    /// <summary>
    /// Busca um projeto pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <returns>O projeto encontrado ou null caso não exista.</returns>
    Task<Projeto?> BuscarPorIdAsync(int id);

    /// <summary>
    /// Cadastra um novo projeto.
    /// </summary>
    /// <param name="projeto">Dados do projeto a ser cadastrado.</param>
    /// <returns>O projeto criado.</returns>
    Task<Projeto> CriarAsync(Projeto projeto);

    /// <summary>
    /// Atualiza os dados de um projeto existente.
    /// </summary>
    /// <param name="id">Identificador do projeto a ser atualizado.</param>
    /// <param name="projeto">Novos dados do projeto.</param>
    /// <returns>True se a atualização for realizada; caso contrário, false.</returns>
    Task<bool> AtualizarAsync(int id, Projeto projeto);

    /// <summary>
    /// Exclui um projeto pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do projeto a ser excluído.</param>
    /// <returns>True se a exclusão for realizada; caso contrário, false.</returns>
    Task<bool> ExcluirAsync(int id);
}
