using ExoApi.Models;

namespace ExoApi.Services;

public interface IProjetoService
{
    Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId);

    Task<Projeto?> BuscarPorIdAsync(int id);

    Task<Projeto> CriarAsync(Projeto projeto);

    Task<bool> AtualizarAsync(int id, Projeto projeto);

    Task<bool> ExcluirAsync(int id);
}