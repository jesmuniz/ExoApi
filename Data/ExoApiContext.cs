
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data;

public class ExoApiContext : DbContext
{
    public ExoApiContext(DbContextOptions<ExoApiContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Projeto> Projetos { get; set; }
}
