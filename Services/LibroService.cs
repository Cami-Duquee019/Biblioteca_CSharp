using Biblioteca_C.Repositories;
using Biblioteca_C.Models;

namespace Biblioteca_C.Services;

public class LibroService
{
    private readonly ILibroRepository _repositorio;
    public LibroService(ILibroRepository repositorio) => _repositorio = repositorio;

    public bool AgregarLibro(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);
        ValidarLibro(libro);

        try { _repositorio.Crear(libro); return true; }
        catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 19) { throw new InvalidOperationException("El ID o ISBN del libro ya existe.", ex); }
    }

    public bool EliminarLibro(int id)
    {
        return _repositorio.Eliminar(id);
    }

    public void Vaciar()
    {
        foreach (var libro in ObtenerTodos().ToList()) _repositorio.Eliminar(libro.Id);
    }

    public IReadOnlyList<Libro> ObtenerTodos() => _repositorio.ObtenerTodos();

    public Libro? BuscarPorId(int id) =>
        _repositorio.ObtenerPorId(id);

    public IReadOnlyList<Libro> BuscarPorIsbn(string isbn) =>
        ObtenerTodos().Where(l => l.Isbn.Contains(isbn, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> BuscarPorTitulo(string titulo) =>
        ObtenerTodos().Where(l => l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> BuscarPorAutor(string autor) =>
        ObtenerTodos().Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> BuscarPorCategoria(string categoria) =>
        ObtenerTodos().Where(l => l.Categoria.Contains(categoria, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> OrdenarPorTitulo() =>
        ObtenerTodos().OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase).ToList();

    public IReadOnlyList<Libro> OrdenarPorAnio() =>
        ObtenerTodos().OrderBy(l => l.AnioPublicacion).ToList();

    public int TotalLibros => _repositorio.Contar();
    public int LibrosDisponibles => ObtenerTodos().Count(l => l.Disponible);
    public int LibrosPrestados => ObtenerTodos().Count(l => !l.Disponible);
    public bool Actualizar(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);
        ValidarLibro(libro);
        return _repositorio.Actualizar(libro);
    }

    private static void ValidarLibro(Libro libro)
    {
        if (libro.Id <= 0) throw new InvalidOperationException("El ID del libro debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(libro.Isbn)) throw new InvalidOperationException("El ISBN no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(libro.Titulo)) throw new InvalidOperationException("El título no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(libro.Autor)) throw new InvalidOperationException("El autor no puede estar vacío.");
        if (libro.AnioPublicacion <= 0) throw new InvalidOperationException("El año de publicación debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(libro.Categoria)) throw new InvalidOperationException("La categoría no puede estar vacía.");
    }
}
