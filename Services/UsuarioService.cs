using Biblioteca_C.Models;

namespace Biblioteca_C.Services;

public class UsuarioService
{
    private readonly List<Usuario> usuarios = new();

    public bool AgregarUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        if (usuarios.Any(u => u.Id == usuario.Id ||
                              u.Documento.Equals(usuario.Documento, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        usuarios.Add(usuario);
        return true;
    }

    public bool EliminarUsuario(int id)
    {
        var usuario = BuscarPorId(id);
        return usuario is not null && usuarios.Remove(usuario);
    }

    public void Vaciar() => usuarios.Clear();

    public IReadOnlyList<Usuario> ObtenerTodos() => usuarios.AsReadOnly();

    public Usuario? BuscarPorId(int id) =>
        usuarios.FirstOrDefault(u => u.Id == id);

    public Usuario? BuscarPorDocumento(string documento) =>
        usuarios.FirstOrDefault(u => u.Documento.Equals(documento, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Usuario> BuscarPorNombre(string nombre) =>
        usuarios.Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Usuario> BuscarPorEstado(bool activo) =>
        usuarios.Where(u => u.Activo == activo).ToList();

    public IReadOnlyList<Usuario> OrdenarPorNombre() =>
        usuarios.OrderBy(u => u.Nombre, StringComparer.OrdinalIgnoreCase).ToList();

    public int TotalUsuarios => usuarios.Count;
    public int UsuariosActivos => usuarios.Count(u => u.Activo);
    public int UsuariosInactivos => usuarios.Count(u => !u.Activo);
}
