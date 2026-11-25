using Biblioteca_C.Models;

namespace Biblioteca_C.Services;

public class PrestamoService
{
    private readonly List<Prestamo> prestamos = new();

    public bool AgregarPrestamo(Prestamo prestamo)
    {
        ArgumentNullException.ThrowIfNull(prestamo);

        if (prestamos.Any(p => p.Id == prestamo.Id))
        {
            return false;
        }

        prestamos.Add(prestamo);
        return true;
    }

    public bool EliminarPrestamo(int id)
    {
        var prestamo = BuscarPorId(id);
        return prestamo is not null && prestamos.Remove(prestamo);
    }

    public void Vaciar() => prestamos.Clear();

    public IReadOnlyList<Prestamo> ObtenerTodos() => prestamos.AsReadOnly();

    public Prestamo? BuscarPorId(int id) =>
        prestamos.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Prestamo> BuscarPorEstado(EstadoPrestamo estado) =>
        prestamos.Where(p => p.Estado == estado).ToList();

    public IReadOnlyList<Prestamo> BuscarVencidos() =>
        prestamos.Where(p => p.EstaVencido()).ToList();

    public IReadOnlyList<Prestamo> OrdenarPorFechaVencimiento() =>
        prestamos.OrderBy(p => p.FechaVencimiento).ToList();

    public int TotalPrestamos => prestamos.Count;
    public int PrestamosActivos => prestamos.Count(p => p.Estado == EstadoPrestamo.Activo);
    public int PrestamosVencidos => prestamos.Count(p => p.EstaVencido());
    public int PrestamosDevueltos => prestamos.Count(p => p.Estado == EstadoPrestamo.Devuelto);

    public double PromedioDiasPrestamo()
    {
        if (prestamos.Count == 0)
        {
            return 0;
        }

        return prestamos.Average(p => p.DiasTranscurridos());
    }
}
