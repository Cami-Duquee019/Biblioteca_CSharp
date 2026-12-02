namespace Biblioteca_C.Models;

public class LibroNoDisponibleException : InvalidOperationException
{
    public LibroNoDisponibleException(string message) : base(message) { }
}

public class UsuarioInactivoException : InvalidOperationException
{
    public UsuarioInactivoException(string message) : base(message) { }
}
