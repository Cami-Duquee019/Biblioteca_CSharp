namespace Biblioteca_C.Models;

public class LibroNoDisponibleException : InvalidOperationException
{
    public LibroNoDisponibleException(string message) : base(message) { }
}

public class UsuarioInactivoException : InvalidOperationException
{
    public UsuarioInactivoException(string message) : base(message) { }
}

public class EdadInvalidaException : Exception
{
    public EdadInvalidaException(string message) : base(message) { }
}
