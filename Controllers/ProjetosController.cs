
using ExoApi.DTOs;
using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace ExoApi.Controllers;

/// <summary>
/// Gerencia as operações de criação, consulta, atualização
/// e exclusão de projetos dos usuários autenticados.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController : ControllerBase
{
    private readonly IProjetoService _service;

    /// <summary>
    /// Inicializa o controlador de projetos.
    /// </summary>
    /// <param name="service">Serviço responsável pelas operações de projetos.</param>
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
    [Produces("application/json")]
    [ProducesResponseType(typeof(IEnumerable<Projeto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ListarTodos()
    {
        var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var projetos = await _service.ListarTodosAsync(usuarioId);

        return Ok(projetos);
    }

    /// <summary>
    /// Busca um projeto específico pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <returns>Dados do projeto solicitado.</returns>
    /// <response code="200">Projeto encontrado.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
    [HttpGet("{id}")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(Projeto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound, "text/plain")]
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
    /// <param name="projetoDto">Dados do projeto a ser cadastrado.</param>
    /// <returns>Projeto criado com seu identificador.</returns>
    /// <response code="201">Projeto criado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Usuário não autenticado.</response>
    [HttpPost]
    [Produces("application/json")]
    [ProducesResponseType(typeof(Projeto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Criar(CriarProjetoDto projetoDto)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (usuarioId == null)
            return Unauthorized("Usuário não identificado.");

        var projeto = new Projeto
        {
            UsuarioId = int.Parse(usuarioId),
            Nome = projetoDto.Nome,
            Descricao = projetoDto.Descricao,
            DataInicio = projetoDto.DataInicio,
            DataFim = projetoDto.DataFim,
            Status = projetoDto.Status
        };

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
    /// <param name="projetoDto">Novos dados do projeto.</param>
    /// <returns>Resultado da atualização.</returns>
    /// <response code="204">Projeto atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
    [HttpPut("{id}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound, "text/plain")]
    public async Task<IActionResult> Atualizar(
        int id,
        AtualizarProjetoDto projetoDto)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var projetoExistente = await _service.BuscarPorIdAsync(id);

        if (projetoExistente == null ||
            projetoExistente.UsuarioId.ToString() != usuarioId)
            return NotFound("Projeto não encontrado.");

        var projeto = new Projeto
        {
            UsuarioId = projetoExistente.UsuarioId,
            Nome = projetoDto.Nome,
            Descricao = projetoDto.Descricao,
            DataInicio = projetoDto.DataInicio,
            DataFim = projetoDto.DataFim,
            Status = projetoDto.Status
        };

        var atualizado = await _service.AtualizarAsync(id, projeto);

        if (!atualizado)
            return NotFound("Projeto não encontrado.");

        return NoContent();
    }

    /// <summary>
    /// Atualiza parcialmente os dados de um projeto.
    /// </summary>
    /// <param name="id">Identificador do projeto.</param>
    /// <param name="alteracoes">Campos que serão atualizados parcialmente.</param>
    /// <returns>Resultado da atualização parcial.</returns>
    /// <response code="204">Projeto atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos ou nenhum campo informado.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="404">Projeto não encontrado ou sem permissão de acesso.</response>
    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarParcial(
        int id,
        [FromBody] AtualizarProjetoParcialDto alteracoes)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var projeto = await _service.BuscarPorIdAsync(id);

        if (projeto == null || projeto.UsuarioId.ToString() != usuarioId)
            return NotFound("Projeto não encontrado.");

        if (alteracoes.Nome == null &&
            alteracoes.Descricao == null &&
            alteracoes.Status == null)
        {
            return BadRequest("Informe pelo menos um campo para atualizar.");
        }

        if (alteracoes.Nome != null)
            projeto.Nome = alteracoes.Nome;

        if (alteracoes.Descricao != null)
            projeto.Descricao = alteracoes.Descricao;

        if (alteracoes.Status != null)
            projeto.Status = alteracoes.Status;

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
    [ProducesResponseType(typeof(void), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound, "text/plain")]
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
