
using System.Net;
using System.Text.Json;

namespace ExoApi.Middlewares;

public class TratamentoExcecoesMiddleware
{
    private readonly RequestDelegate _next;

    public TratamentoExcecoesMiddleware(RequestDelegate next)
    {
        _next = next;
    }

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
