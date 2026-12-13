
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExoApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace ExoApi.Services;

/// <summary>
/// Responsável pela geração de tokens JWT para autenticação dos usuários.
/// </summary>
public class TokenService
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Inicializa o serviço de geração de tokens.
    /// </summary>
    /// <param name="configuration">Configurações da aplicação utilizadas na geração do token.</param>
    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Gera um token JWT contendo as informações de identificação do usuário.
    /// </summary>
    /// <param name="usuario">Usuário para o qual o token será gerado.</param>
    /// <returns>Token JWT assinado e serializado.</returns>
    public string GerarToken(Usuario usuario)
    {
        var chave = _configuration["Jwt:Key"]!;

        var chaveSeguranca = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chave)
        );

        var credenciais = new SigningCredentials(
            chaveSeguranca,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.Parse(_configuration["Jwt:ExpiresInMinutes"]!)
            ),
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
