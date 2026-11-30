using Biblioteca_C.Models;

namespace Biblioteca_C.Repositories;

public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(int id);
    bool Actualizar(Prestamo prestamo);
    bool Eliminar(int id);
    bool RegistrarDevolucion(int id);
    int ContarActivos();
}
