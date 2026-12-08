using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ExoApiContext _context;

    public UsuarioRepository(ExoApiContext context)
    {
        _context = context;
    }

    public async Task<Usuario> CriarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return usuario;
    }

    public async Task<bool> EmailExisteAsync(string email)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Email == email);
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
{
    return await _context.Usuarios
        .FirstOrDefaultAsync(u => u.Email == email);
}
}