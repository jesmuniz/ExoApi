using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

public class ProjetoRepository : IProjetoRepository
{
    private readonly ExoApiContext _context;

    public ProjetoRepository(ExoApiContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Projeto>> ListarTodosAsync(int usuarioId)
{
    return await _context.Projetos
        .Where(p => p.UsuarioId == usuarioId)
        .ToListAsync();
}

    public async Task<Projeto?> BuscarPorIdAsync(int id)
    {
        return await _context.Projetos.FindAsync(id);
    }

    public async Task<Projeto> CriarAsync(Projeto projeto)
    {
        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync();

        return projeto;
    }

    public async Task<bool> AtualizarAsync(int id, Projeto projeto)
    {
        var projetoExistente = await _context.Projetos.FindAsync(id);

        if (projetoExistente == null)
            return false;

        projetoExistente.Nome = projeto.Nome;
        projetoExistente.Descricao = projeto.Descricao;
        projetoExistente.DataInicio = projeto.DataInicio;
        projetoExistente.DataFim = projeto.DataFim;
        projetoExistente.Status = projeto.Status;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var projeto = await _context.Projetos.FindAsync(id);

        if (projeto == null)
            return false;

        _context.Projetos.Remove(projeto);
        await _context.SaveChangesAsync();

        return true;
    }
}