using Biblioteca_C.Models;

namespace Biblioteca_C.Services;

public class LibroService
{
    private readonly List<Libro> libros = new();

    public bool AgregarLibro(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro);

        if (libros.Any(l => l.Id == libro.Id ||
                            l.Isbn.Equals(libro.Isbn, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        libros.Add(libro);
        return true;
    }

    public bool EliminarLibro(int id)
    {
        var libro = BuscarPorId(id);
        return libro is not null && libros.Remove(libro);
    }

    public void Vaciar() => libros.Clear();

    public IReadOnlyList<Libro> ObtenerTodos() => libros.AsReadOnly();

    public Libro? BuscarPorId(int id) =>
        libros.FirstOrDefault(l => l.Id == id);

    public IReadOnlyList<Libro> BuscarPorIsbn(string isbn) =>
        libros.Where(l => l.Isbn.Contains(isbn, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> BuscarPorTitulo(string titulo) =>
        libros.Where(l => l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> BuscarPorAutor(string autor) =>
        libros.Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> BuscarPorCategoria(string categoria) =>
        libros.Where(l => l.Categoria.Contains(categoria, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Libro> OrdenarPorTitulo() =>
        libros.OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase).ToList();

    public IReadOnlyList<Libro> OrdenarPorAnio() =>
        libros.OrderBy(l => l.AnioPublicacion).ToList();

    public int TotalLibros => libros.Count;
    public int LibrosDisponibles => libros.Count(l => l.Disponible);
    public int LibrosPrestados => libros.Count(l => !l.Disponible);
}
