using Biblioteca_C.Repositories;
using Biblioteca_C.Models;

namespace Biblioteca_C.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;
    public UsuarioService(IUsuarioRepository repositorio) => _repositorio = repositorio;

    public bool AgregarUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ValidarUsuario(usuario);

        try { _repositorio.Crear(usuario); return true; }
        catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 19) { throw new InvalidOperationException("El ID o documento del usuario ya existe.", ex); }
    }

    public bool EliminarUsuario(int id)
    {
        return _repositorio.Eliminar(id);
    }

    public void Vaciar()
    {
        foreach (var usuario in ObtenerTodos().ToList()) _repositorio.Eliminar(usuario.Id);
    }

    public IReadOnlyList<Usuario> ObtenerTodos() => _repositorio.ObtenerTodos();

    public Usuario? BuscarPorId(int id) =>
        _repositorio.ObtenerPorId(id);

    public Usuario? BuscarPorDocumento(string documento) =>
        ObtenerTodos().FirstOrDefault(u => u.Documento.Equals(documento, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Usuario> BuscarPorNombre(string nombre) =>
        ObtenerTodos().Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Usuario> BuscarPorEstado(bool activo) =>
        ObtenerTodos().Where(u => u.Activo == activo).ToList();

    public IReadOnlyList<Usuario> OrdenarPorNombre() =>
        ObtenerTodos().OrderBy(u => u.Nombre, StringComparer.OrdinalIgnoreCase).ToList();

    public int TotalUsuarios => ObtenerTodos().Count;
    public int UsuariosActivos => ObtenerTodos().Count(u => u.Activo);
    public int UsuariosInactivos => ObtenerTodos().Count(u => !u.Activo);
    public bool Actualizar(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ValidarUsuario(usuario);
        return _repositorio.Actualizar(usuario);
    }

    private static void ValidarUsuario(Usuario usuario)
    {
        if (usuario.Id <= 0) throw new InvalidOperationException("El ID del usuario debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(usuario.Documento)) throw new InvalidOperationException("El documento no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(usuario.Nombre)) throw new InvalidOperationException("El nombre no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(usuario.Correo)) throw new InvalidOperationException("El correo no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(usuario.Telefono)) throw new InvalidOperationException("El teléfono no puede estar vacío.");
    }
}
