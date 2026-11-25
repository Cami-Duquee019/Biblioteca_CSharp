namespace Biblioteca_C.Models;

public class Prestamo
{
    public int Id { get; set; }
    public Libro Libro { get; set; } = new();
    public Usuario Usuario { get; set; } = new();
    public DateTime FechaPrestamo { get; set; } = DateTime.Today;
    public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddDays(14);
    public DateTime? FechaDevolucion { get; set; }
    public EstadoPrestamo Estado { get; set; } = EstadoPrestamo.Activo;

    public Prestamo()
    {
    }

    public Prestamo(int id, Libro libro, Usuario usuario, DateTime fechaPrestamo, DateTime fechaVencimiento)
    {
        Id = id;
        Libro = libro;
        Usuario = usuario;
        FechaPrestamo = fechaPrestamo;
        FechaVencimiento = fechaVencimiento;
        FechaDevolucion = null;
        Estado = EstadoPrestamo.Activo;
    }

    public bool EstaVencido() =>
        Estado == EstadoPrestamo.Vencido ||
        (Estado == EstadoPrestamo.Activo && FechaDevolucion is null && FechaVencimiento.Date < DateTime.Today);

    public int DiasTranscurridos()
    {
        var fechaFin = FechaDevolucion?.Date ?? DateTime.Today;
        return Math.Max(0, (fechaFin - FechaPrestamo.Date).Days);
    }

    public string ResumenCorto() =>
        $"Préstamo #{Id}: {Libro.Titulo} para {Usuario.Nombre} - {Estado}";

    public string DetalleCompleto() =>
        $"Préstamo #{Id}{Environment.NewLine}" +
        $"Libro: {Libro.Titulo}{Environment.NewLine}" +
        $"Usuario: {Usuario.Nombre}{Environment.NewLine}" +
        $"Fecha de préstamo: {FechaPrestamo:dd/MM/yyyy}{Environment.NewLine}" +
        $"Fecha de vencimiento: {FechaVencimiento:dd/MM/yyyy}{Environment.NewLine}" +
        $"Fecha de devolución: {(FechaDevolucion.HasValue ? FechaDevolucion.Value.ToString("dd/MM/yyyy") : "Pendiente")}{Environment.NewLine}" +
        $"Estado: {Estado}{Environment.NewLine}" +
        $"Vencido: {(EstaVencido() ? "Sí" : "No")}{Environment.NewLine}" +
        $"Días transcurridos: {DiasTranscurridos()}";

    public override string ToString() => ResumenCorto();
}
