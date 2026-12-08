using ExoApi.Models;
using ExoApi.Repositories;

namespace ExoApi.Services;

public class ProjetoService : IProjetoService
{
    private readonly IProjetoRepository _repository;

    public ProjetoService(IProjetoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId)
{
    return await _repository.ListarTodosAsync(usuarioId);
}

    public async Task<Projeto?> BuscarPorIdAsync(int id)
    {
        return await _repository.BuscarPorIdAsync(id);
    }

    public async Task<Projeto> CriarAsync(Projeto projeto)
    {
        return await _repository.CriarAsync(projeto);
    }

    public async Task<bool> AtualizarAsync(int id, Projeto projeto)
    {
        return await _repository.AtualizarAsync(id, projeto);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        return await _repository.ExcluirAsync(id);
    }
}