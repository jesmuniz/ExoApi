using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController : ControllerBase
{
    private readonly IProjetoService _service;

    public ProjetosController(IProjetoService service)
    {
        _service = service;
    }

/// <summary>
/// Lista todos os projetos pertencentes ao usuário autenticado.
/// </summary>
/// <returns>Lista de projetos do usuário.</returns>
/// <response code="200">Projetos encontrados ou lista vazia.</response>
/// <response code="401">Usuário não autenticado.</response>
[HttpGet]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> ListarTodos()
{
    var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    var projetos = await _service.ListarTodosAsync(usuarioId);

    return Ok(projetos);
}

/// <summary>
/// Busca um projeto específico pelo seu ID.
/// </summary>
/// <param name="id">Identificador do projeto.</param>
/// <returns>Dados do projeto solicitado.</returns>
/// <response code="200">Projeto encontrado.</response>
/// <response code="401">Usuário não autenticado.</response>
/// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
[HttpGet("{id}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> BuscarPorId(int id)
{
    var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var projeto = await _service.BuscarPorIdAsync(id);

    if (projeto == null || projeto.UsuarioId.ToString() != usuarioId)
        return NotFound("Projeto não encontrado.");

    return Ok(projeto);
}


/// <summary>
/// Cadastra um novo projeto para o usuário autenticado.
/// </summary>
/// <param name="projeto">Dados do projeto a ser cadastrado.</param>
/// <returns>Projeto criado com seu identificador.</returns>
/// <response code="201">Projeto criado com sucesso.</response>
/// <response code="400">Dados inválidos.</response>
/// <response code="401">Usuário não autenticado.</response>
[HttpPost]
[ProducesResponseType(StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> Criar(Projeto projeto)
{
    var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (usuarioId == null)
        return Unauthorized("Usuário não identificado.");

    projeto.UsuarioId = int.Parse(usuarioId);

    var novoProjeto = await _service.CriarAsync(projeto);

    return CreatedAtAction(
        nameof(BuscarPorId),
        new { id = novoProjeto.Id },
        novoProjeto
    );
}


/// <summary>
/// Atualiza todos os dados de um projeto existente.
/// </summary>
/// <param name="id">Identificador do projeto.</param>
/// <param name="projeto">Novos dados do projeto.</param>
/// <returns>Resultado da atualização.</returns>
/// <response code="204">Projeto atualizado com sucesso.</response>
/// <response code="400">Dados inválidos.</response>
/// <response code="401">Usuário não autenticado.</response>
/// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
[HttpPut("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> Atualizar(int id, Projeto projeto)
{
    var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var projetoExistente = await _service.BuscarPorIdAsync(id);

    if (projetoExistente == null ||
        projetoExistente.UsuarioId.ToString() != usuarioId)
        return NotFound("Projeto não encontrado.");

    projeto.UsuarioId = projetoExistente.UsuarioId;

    var atualizado = await _service.AtualizarAsync(id, projeto);

    if (!atualizado)
        return NotFound("Projeto não encontrado.");

    return NoContent();
}



/// <summary>
/// Atualiza parcialmente os dados de um projeto.
/// </summary>
/// <param name="id">Identificador do projeto.</param>
/// /// <param name="alteracoes">Campos que serão atualizados parcialmente.</param>
/// <returns>Resultado da atualização parcial.</returns>
/// <response code="204">Projeto atualizado com sucesso.</response>
/// <response code="400">Dados inválidos.</response>
/// <response code="401">Usuário não autenticado.</response>
/// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
[HttpPatch("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> AtualizarParcial(int id, [FromBody] Dictionary<string, JsonElement> alteracoes)
{
    var projeto = await _service.BuscarPorIdAsync(id);

    var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

if (projeto == null || projeto.UsuarioId.ToString() != usuarioId)
    return NotFound("Projeto não encontrado.");


    foreach (var campo in alteracoes)
    {
        switch (campo.Key.ToLower())
        {
            case "nome":
                projeto.Nome = campo.Value.GetString() ?? projeto.Nome;
                break;

            case "descricao":
                projeto.Descricao = campo.Value.ValueKind == JsonValueKind.Null
                    ? null
                    : campo.Value.GetString();
                break;

            case "status":
                projeto.Status = campo.Value.GetString() ?? projeto.Status;
                break;
        }
    }

    var atualizado = await _service.AtualizarAsync(id, projeto);

    if (!atualizado)
        return NotFound("Projeto não encontrado.");

    return NoContent();
}


/// <summary>
/// Exclui um projeto pertencente ao usuário autenticado.
/// </summary>
/// <param name="id">Identificador do projeto.</param>
/// <returns>Resultado da exclusão.</returns>
/// <response code="204">Projeto excluído com sucesso.</response>
/// <response code="401">Usuário não autenticado.</response>
/// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
[HttpDelete("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> Excluir(int id)
{
    var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var projeto = await _service.BuscarPorIdAsync(id);

    if (projeto == null || projeto.UsuarioId.ToString() != usuarioId)
        return NotFound("Projeto não encontrado.");

    var excluido = await _service.ExcluirAsync(id);

    if (!excluido)
        return NotFound("Projeto não encontrado.");

    return NoContent();
}





}