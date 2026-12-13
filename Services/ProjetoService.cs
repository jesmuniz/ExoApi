
using ExoApi.Models;
using ExoApi.Repositories;

namespace ExoApi.Services;

/// <summary>
/// Implementa as regras de serviço relacionadas ao gerenciamento de projetos.
/// </summary>
public class ProjetoService : IProjetoService
{
    private readonly IProjetoRepository _repository;

    /// <summary>
    /// Inicializa o serviço de projetos.
    /// </summary>
    /// <param name="repository">Repositório responsável pelo acesso aos dados dos projetos.</param>
    public ProjetoService(IProjetoRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Lista todos os projetos pertencentes a um usuário.
    /// </summary>
    /// <param name="usuarioId">Identificador do usuário proprietário dos projetos.</param>
    /// <returns>Uma coleção de projetos do usuário.</returns>
    public async Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId)
    {
        return await _repository.ListarTodosAsync(usuarioId);
    }

    /// <summary>
    /// Busca um projeto pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <returns>O projeto encontrado ou null caso não exista.</returns>
    public async Task<Projeto?> BuscarPorIdAsync(int id)
    {
        return await _repository.BuscarPorIdAsync(id);
    }

    /// <summary>
    /// Cadastra um novo projeto.
    /// </summary>
    /// <param name="projeto">Dados do projeto a ser cadastrado.</param>
    /// <returns>O projeto criado.</returns>
    public async Task<Projeto> CriarAsync(Projeto projeto)
    {
        return await _repository.CriarAsync(projeto);
    }

    /// <summary>
    /// Atualiza os dados de um projeto existente.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <param name="projeto">Novos dados do projeto.</param>
    /// <returns>True se a atualização for realizada; caso contrário, false.</returns>
    public async Task<bool> AtualizarAsync(int id, Projeto projeto)
    {
        return await _repository.AtualizarAsync(id, projeto);
    }

    /// <summary>
    /// Exclui um projeto pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do projeto a ser excluído.</param>
    /// <returns>True se a exclusão for realizada; caso contrário, false.</returns>
    public async Task<bool> ExcluirAsync(int id)
    {
        return await _repository.ExcluirAsync(id);
    }
}
