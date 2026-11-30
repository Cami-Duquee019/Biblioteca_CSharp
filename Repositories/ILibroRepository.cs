using Biblioteca_C.Models;

namespace Biblioteca_C.Repositories;

public interface ILibroRepository
{
    long Crear(Libro libro);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(int id);
    bool Actualizar(Libro libro);
    bool Eliminar(int id);
    int Contar();
}
