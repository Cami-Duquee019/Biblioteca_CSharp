using Biblioteca_C.Data;
using Biblioteca_C.Models;
using Microsoft.Data.Sqlite;

namespace Biblioteca_C.Repositories;

public sealed class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;

    public PrestamoRepository(Database database) => _database = database;

    public long Crear(Prestamo prestamo)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT INTO prestamos
                    (id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES
                    ($id, $libroId, $usuarioId, $fechaPrestamo, $fechaLimite, $fechaDevolucion, $estado)
                RETURNING id;
                """;
            insert.Parameters.AddWithValue("$id", prestamo.Id);
            insert.Parameters.AddWithValue("$libroId", prestamo.Libro.Id);
            insert.Parameters.AddWithValue("$usuarioId", prestamo.Usuario.Id);
            insert.Parameters.AddWithValue("$fechaPrestamo", prestamo.FechaPrestamo.ToString("O"));
            insert.Parameters.AddWithValue("$fechaLimite", prestamo.FechaVencimiento.ToString("O"));
            insert.Parameters.AddWithValue("$fechaDevolucion",
                prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("O") : DBNull.Value);
            insert.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
            var id = Convert.ToInt64(insert.ExecuteScalar());

            using var update = connection.CreateCommand();
            update.Transaction = transaction;
            update.CommandText = "UPDATE libros SET disponible = 0 WHERE id = $libroId";
            update.Parameters.AddWithValue("$libroId", prestamo.Libro.Id);
            if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("El libro no existe.");

            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = ConsultaBase();
        using var reader = command.ExecuteReader();
        var prestamos = new List<Prestamo>();
        while (reader.Read()) prestamos.Add(MapearPrestamo(reader));
        return prestamos;
    }

    public Prestamo? ObtenerPorId(int id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = ConsultaBase() + " WHERE p.id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearPrestamo(reader) : null;
    }

    public bool Actualizar(Prestamo prestamo)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE prestamos
            SET libro_id = $libroId, usuario_id = $usuarioId,
                fecha_prestamo = $fechaPrestamo, fecha_limite = $fechaLimite,
                fecha_devolucion = $fechaDevolucion, estado = $estado
            WHERE id = $id
            """;
        command.Parameters.AddWithValue("$id", prestamo.Id);
        command.Parameters.AddWithValue("$libroId", prestamo.Libro.Id);
        command.Parameters.AddWithValue("$usuarioId", prestamo.Usuario.Id);
        command.Parameters.AddWithValue("$fechaPrestamo", prestamo.FechaPrestamo.ToString("O"));
        command.Parameters.AddWithValue("$fechaLimite", prestamo.FechaVencimiento.ToString("O"));
        command.Parameters.AddWithValue("$fechaDevolucion",
            prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("O") : DBNull.Value);
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
        return command.ExecuteNonQuery() > 0;
    }

    public bool RegistrarDevolucion(int id)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var updatePrestamo = connection.CreateCommand();
            updatePrestamo.Transaction = transaction;
            updatePrestamo.CommandText = """
                UPDATE prestamos
                SET estado = 'Devuelto', fecha_devolucion = $fecha
                WHERE id = $id AND estado != 'Devuelto'
                RETURNING libro_id;
                """;
            updatePrestamo.Parameters.AddWithValue("$id", id);
            updatePrestamo.Parameters.AddWithValue("$fecha", DateTime.Today.ToString("O"));
            var result = updatePrestamo.ExecuteScalar();
            if (result is null)
            {
                transaction.Rollback();
                return false;
            }

            using var updateLibro = connection.CreateCommand();
            updateLibro.Transaction = transaction;
            updateLibro.CommandText = "UPDATE libros SET disponible = 1 WHERE id = $libroId";
            updateLibro.Parameters.AddWithValue("$libroId", Convert.ToInt32(result));
            if (updateLibro.ExecuteNonQuery() != 1) throw new InvalidOperationException("El libro no existe.");

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool Eliminar(int id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM prestamos WHERE id = $id AND estado = 'Devuelto'";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public int ContarActivos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo'";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static string ConsultaBase() => """
        SELECT p.id,
               l.id, l.isbn, l.titulo, l.autor, l.anio, l.categoria, l.disponible,
               u.id, u.documento, u.nombre, u.correo, u.telefono, u.activo,
               p.fecha_prestamo, p.fecha_limite, p.fecha_devolucion, p.estado
        FROM prestamos p
        JOIN libros l ON l.id = p.libro_id
        JOIN usuarios u ON u.id = p.usuario_id
        """;

    private static Prestamo MapearPrestamo(SqliteDataReader reader)
    {
        var libro = new Libro(
            reader.GetInt32(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetInt32(5),
            reader.GetString(6),
            reader.GetInt32(7) == 1);
        var usuario = new Usuario(
            reader.GetInt32(8),
            reader.GetString(9),
            reader.GetString(10),
            reader.GetString(11),
            reader.GetString(12),
            reader.GetInt32(13) == 1);
        var prestamo = new Prestamo(
            reader.GetInt32(0),
            libro,
            usuario,
            DateTime.Parse(reader.GetString(14)),
            DateTime.Parse(reader.GetString(15)))
        {
            FechaDevolucion = reader.IsDBNull(16) ? null : DateTime.Parse(reader.GetString(16)),
            Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(17))
        };
        return prestamo;
    }
}
