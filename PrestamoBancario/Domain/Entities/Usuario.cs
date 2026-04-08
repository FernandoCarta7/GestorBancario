using PrestamoBancario.Domain.Enums;

namespace PrestamoBancario.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public RolUsuario Rol { get; private set; }

    private readonly List<Prestamo> _prestamos = new();
    public IReadOnlyCollection<Prestamo> Prestamos => _prestamos;

    public Usuario(string nombre, string email, string passwordHash, RolUsuario rol)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Email = email;
        PasswordHash = passwordHash;
        Rol = rol;
    }
}