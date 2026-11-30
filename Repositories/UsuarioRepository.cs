using Biblioteca_C.Data;
using Biblioteca_C.Models;
using Microsoft.Data.Sqlite;

namespace Biblioteca_C.Repositories;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;

    public UsuarioRepository(Database database) => _database = database;

    public long Crear(Usuario usuario)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO usuarios (id, documento, nombre, correo, telefono, activo)
            VALUES ($id, $documento, $nombre, $correo, $telefono, $activo)
            RETURNING id;
            """;
        command.Parameters.AddWithValue("$id", usuario.Id);
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$correo", usuario.Correo);
        command.Parameters.AddWithValue("$telefono", usuario.Telefono);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);
        return Convert.ToInt64(command.ExecuteScalar());
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, documento, nombre, correo, telefono, activo FROM usuarios";
        using var reader = command.ExecuteReader();
        var usuarios = new List<Usuario>();
        while (reader.Read()) usuarios.Add(MapearUsuario(reader));
        return usuarios;
    }

    public Usuario? ObtenerPorId(int id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, documento, nombre, correo, telefono, activo FROM usuarios WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public bool Actualizar(Usuario usuario)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE usuarios
            SET documento = $documento, nombre = $nombre, correo = $correo,
                telefono = $telefono, activo = $activo
            WHERE id = $id
            """;
        command.Parameters.AddWithValue("$id", usuario.Id);
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$correo", usuario.Correo);
        command.Parameters.AddWithValue("$telefono", usuario.Telefono);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);
        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM usuarios WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static Usuario MapearUsuario(SqliteDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetString(1),
        reader.GetString(2),
        reader.GetString(3),
        reader.GetString(4),
        reader.GetInt32(5) == 1);
}
