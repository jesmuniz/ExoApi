
using ExoApi.DTOs;

namespace ExoApi.Services;

public interface IUsuarioService
{
    Task<bool> CriarAsync(CriarUsuarioDto usuarioDto);

    Task<string?> LoginAsync(LoginUsuarioDto loginDto);
}
