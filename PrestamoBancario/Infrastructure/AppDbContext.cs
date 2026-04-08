using Microsoft.EntityFrameworkCore;
using PrestamoBancario.Domain.Entities;

namespace PrestamoBancario.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
}