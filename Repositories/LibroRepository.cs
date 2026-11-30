using Biblioteca_C.Data;
using Biblioteca_C.Models;
using Microsoft.Data.Sqlite;

namespace Biblioteca_C.Repositories;

public sealed class LibroRepository : ILibroRepository
{
    private readonly Database _database;

    public LibroRepository(Database database) => _database = database;

    public long Crear(Libro libro)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO libros (id, isbn, titulo, autor, anio, categoria, disponible)
            VALUES ($id, $isbn, $titulo, $autor, $anio, $categoria, $disponible)
            RETURNING id;
            """;
        command.Parameters.AddWithValue("$id", libro.Id);
        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
        command.Parameters.AddWithValue("$categoria", libro.Categoria);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);
        return Convert.ToInt64(command.ExecuteScalar());
    }

    public IReadOnlyList<Libro> ObtenerTodos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros";
        using var reader = command.ExecuteReader();
        var libros = new List<Libro>();
        while (reader.Read()) libros.Add(MapearLibro(reader));
        return libros;
    }

    public Libro? ObtenerPorId(int id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearLibro(reader) : null;
    }

    public bool Actualizar(Libro libro)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE libros
            SET isbn = $isbn, titulo = $titulo, autor = $autor, anio = $anio,
                categoria = $categoria, disponible = $disponible
            WHERE id = $id
            """;
        command.Parameters.AddWithValue("$id", libro.Id);
        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
        command.Parameters.AddWithValue("$categoria", libro.Categoria);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);
        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM libros WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public int Contar()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM libros";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static Libro MapearLibro(SqliteDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetString(1),
        reader.GetString(2),
        reader.GetString(3),
        reader.GetInt32(4),
        reader.GetString(5),
        reader.GetInt32(6) == 1);
}
