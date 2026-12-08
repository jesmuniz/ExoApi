using ExoApi.Models;

namespace ExoApi.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario> CriarAsync(Usuario usuario);

    Task<bool> EmailExisteAsync(string email);

    Task<Usuario?> BuscarPorEmailAsync(string email);
}