using Biblioteca_C.Models;

namespace Biblioteca_C.Repositories;

public interface IUsuarioRepository
{
    long Crear(Usuario usuario);
    IReadOnlyList<Usuario> ObtenerTodos();
    Usuario? ObtenerPorId(int id);
    bool Actualizar(Usuario usuario);
    bool Eliminar(int id);
}
