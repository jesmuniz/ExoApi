
using System.Net;
using System.Text.Json;

namespace ExoApi.Middlewares;

/// <summary>
/// Intercepta exceções não tratadas durante o processamento das requisições
/// e retorna uma resposta padronizada ao cliente.
/// </summary>
public class TratamentoExcecoesMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>
    /// Inicializa o middleware com o próximo componente do pipeline HTTP.
    /// </summary>
    /// <param name="next">Próximo componente a ser executado.</param>
    public TratamentoExcecoesMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// Executa o próximo componente do pipeline e trata possíveis exceções.
    /// </summary>
    /// <param name="context">Contexto HTTP da requisição atual.</param>
    /// <returns>Uma tarefa que representa a execução assíncrona do middleware.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var resposta = new
            {
                status = 500,
                mensagem = "Ocorreu um erro interno no servidor."
            };

            var json = JsonSerializer.Serialize(resposta);

            await context.Response.WriteAsync(json);
        }
    }
}
