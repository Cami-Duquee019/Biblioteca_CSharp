namespace Biblioteca_C.Models;

public class Libro
{
    public int Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int AnioPublicacion { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;

    public Libro()
    {
    }

    public Libro(int id, string isbn, string titulo, string autor, int anioPublicacion, string categoria, bool disponible = true)
    {
        Id = id;
        Isbn = isbn;
        Titulo = titulo;
        Autor = autor;
        AnioPublicacion = anioPublicacion;
        Categoria = categoria;
        Disponible = disponible;
    }

    public string ResumenCorto() => $"Libro #{Id}: {Titulo} - {Autor} ({(Disponible ? "Disponible" : "Prestado")})";

    public string DetalleCompleto() =>
        $"Libro #{Id}{Environment.NewLine}" +
        $"ISBN: {Isbn}{Environment.NewLine}" +
        $"Título: {Titulo}{Environment.NewLine}" +
        $"Autor: {Autor}{Environment.NewLine}" +
        $"Año de publicación: {AnioPublicacion}{Environment.NewLine}" +
        $"Categoría: {Categoria}{Environment.NewLine}" +
        $"Disponible: {(Disponible ? "Sí" : "No")}";

    public override string ToString() => ResumenCorto();
}
