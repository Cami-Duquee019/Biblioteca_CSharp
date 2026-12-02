using Biblioteca_C.Repositories;
using Biblioteca_C.Models;

namespace Biblioteca_C.Services;

public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;
    public PrestamoService(IPrestamoRepository repositorio) => _repositorio = repositorio;

    public bool AgregarPrestamo(Prestamo prestamo)
    {
        ArgumentNullException.ThrowIfNull(prestamo);
        ValidarPrestamo(prestamo);

        try { _repositorio.Crear(prestamo); return true; }
        catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 19) { throw new InvalidOperationException("El ID del préstamo ya existe.", ex); }
    }

    public bool EliminarPrestamo(int id)
    {
        return _repositorio.Eliminar(id);
    }

    public void Vaciar()
    {
        foreach (var prestamo in ObtenerTodos().Where(p => p.Estado == EstadoPrestamo.Devuelto).ToList())
            _repositorio.Eliminar(prestamo.Id);
    }

    public IReadOnlyList<Prestamo> ObtenerTodos() => _repositorio.ObtenerTodos();

    public Prestamo? BuscarPorId(int id) =>
        _repositorio.ObtenerPorId(id);

    public IReadOnlyList<Prestamo> BuscarPorEstado(EstadoPrestamo estado) =>
        ObtenerTodos().Where(p => p.Estado == estado).ToList();

    public IReadOnlyList<Prestamo> BuscarVencidos() =>
        ObtenerTodos().Where(p => p.EstaVencido()).ToList();

    public IReadOnlyList<Prestamo> OrdenarPorFechaVencimiento() =>
        ObtenerTodos().OrderBy(p => p.FechaVencimiento).ToList();

    public int TotalPrestamos => ObtenerTodos().Count;
    public int PrestamosActivos => _repositorio.ContarActivos();
    public int PrestamosVencidos => ObtenerTodos().Count(p => p.EstaVencido());
    public int PrestamosDevueltos => ObtenerTodos().Count(p => p.Estado == EstadoPrestamo.Devuelto);

    public double PromedioDiasPrestamo()
    {
        var todos = ObtenerTodos();
        if (todos.Count == 0)
        {
            return 0;
        }

        return todos.Average(p => p.DiasTranscurridos());
    }
    public bool Actualizar(Prestamo prestamo)
    {
        ArgumentNullException.ThrowIfNull(prestamo);
        return _repositorio.Actualizar(prestamo);
    }
    public bool RegistrarDevolucion(int id) => _repositorio.RegistrarDevolucion(id);

    private static void ValidarPrestamo(Prestamo prestamo)
    {
        if (prestamo.Id <= 0) throw new InvalidOperationException("El ID del préstamo debe ser mayor que cero.");
        if (prestamo.Libro.Id <= 0) throw new InvalidOperationException("El libro seleccionado no es válido.");
        if (!prestamo.Libro.Disponible) throw new LibroNoDisponibleException("El libro no está disponible.");
        if (prestamo.Usuario.Id <= 0) throw new InvalidOperationException("El usuario seleccionado no es válido.");
        if (!prestamo.Usuario.Activo) throw new UsuarioInactivoException("El usuario está inactivo.");
        if (prestamo.FechaVencimiento.Date <= prestamo.FechaPrestamo.Date)
            throw new InvalidOperationException("La fecha límite debe ser posterior a la fecha de préstamo.");
    }
}
