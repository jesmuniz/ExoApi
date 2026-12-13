
using ExoApi.DTOs;
using ExoApi.Models;
using ExoApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ExoApi.Services;

/// <summary>
/// Implementa as regras de negócio relacionadas ao cadastro e à autenticação de usuários.
/// </summary>
public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly PasswordHasher<Usuario> _passwordHasher;
    private readonly TokenService _tokenService;

    /// <summary>
    /// Inicializa o serviço de usuários.
    /// </summary>
    /// <param name="repository">Repositório responsável pelo acesso aos dados dos usuários.</param>
    /// <param name="tokenService">Serviço responsável pela geração de tokens JWT.</param>
    public UsuarioService(
        IUsuarioRepository repository,
        TokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    /// <summary>
    /// Realiza o cadastro de um novo usuário, armazenando a senha em formato de hash.
    /// </summary>
    /// <param name="usuarioDto">Dados necessários para cadastrar o usuário.</param>
    /// <returns>True se o cadastro for realizado; caso contrário, false.</returns>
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

    /// <summary>
    /// Autentica um usuário e gera um token JWT quando as credenciais são válidas.
    /// </summary>
    /// <param name="loginDto">Dados utilizados para realizar a autenticação.</param>
    /// <returns>Token JWT gerado ou null caso as credenciais sejam inválidas.</returns>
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
