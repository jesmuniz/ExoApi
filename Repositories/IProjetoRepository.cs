using ExoApi.Models;

namespace ExoApi.Repositories;

public interface IProjetoRepository
{
    Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId);

    Task<Projeto?> BuscarPorIdAsync(int id);

    Task<Projeto> CriarAsync(Projeto projeto);

    Task<bool> AtualizarAsync(int id, Projeto projeto);

    Task<bool> ExcluirAsync(int id);
}