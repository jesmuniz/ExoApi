
using ExoApi.DTOs;
using ExoApi.Models;
using ExoApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ExoApi.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly PasswordHasher<Usuario> _passwordHasher;
    private readonly TokenService _tokenService;

    public UsuarioService(
        IUsuarioRepository repository,
        TokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public async Task<bool> CriarAsync(CriarUsuarioDto usuarioDto)
    {
        bool emailExiste = await _repository.EmailExisteAsync(usuarioDto.Email);

        if (emailExiste)
            return false;

        var usuario = new Usuario
        {
            Nome = usuarioDto.Nome,
            Email = usuarioDto.Email
        };

        usuario.SenhaHash = _passwordHasher.HashPassword(
            usuario,
            usuarioDto.Senha
        );

        await _repository.CriarAsync(usuario);

        return true;
    }

    public async Task<string?> LoginAsync(LoginUsuarioDto loginDto)
    {
        var usuario = await _repository.BuscarPorEmailAsync(loginDto.Email);

        if (usuario == null)
            return null;

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.SenhaHash,
            loginDto.Senha
        );

        if (resultado == PasswordVerificationResult.Failed)
            return null;

        return _tokenService.GerarToken(usuario);
    }
}
