
using ExoApi.DTOs;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace ExoApi.Controllers;

/// <summary>
/// Gerencia o cadastro e a autenticação dos usuários da API.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    /// <summary>
    /// Inicializa o controlador de usuários.
    /// </summary>
    /// <param name="service">Serviço responsável pelas operações dos usuários.</param>
    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    /// <summary>
    /// Cadastra um novo usuário na API.
    /// </summary>
    /// <param name="usuarioDto">Dados do usuário, incluindo nome, e-mail e senha.</param>
    /// <returns>Confirmação do cadastro ou informação sobre o conflito.</returns>
    /// <response code="200">Usuário cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="409">E-mail já cadastrado.</response>
    [HttpPost]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(CriarUsuarioDto usuarioDto)
    {
        bool criado = await _service.CriarAsync(usuarioDto);

        if (!criado)
            return Conflict("Este e-mail já está cadastrado.");

        return Ok("Usuário cadastrado com sucesso!");
    }

    /// <summary>
    /// Autentica um usuário e gera um token JWT.
    /// </summary>
    /// <param name="loginDto">E-mail e senha do usuário.</param>
    /// <returns>Mensagem de sucesso e token de autenticação.</returns>
    /// <response code="200">Login realizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">E-mail ou senha incorretos.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginUsuarioDto loginDto)
    {
        var token = await _service.LoginAsync(loginDto);

        if (token == null)
            return Unauthorized("E-mail ou senha incorretos.");

        return Ok(new LoginRespostaDto
        {
            Mensagem = "Login realizado com sucesso!",
            Token = token
        });
    }
}
