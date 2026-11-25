using System.Text.Json;
using Biblioteca_C.Models;
using Biblioteca_C.Services;

var libros = new LibroService();
var usuarios = new UsuarioService();
var prestamos = new PrestamoService();
const string ArchivoDatos = "biblioteca.json";

CargarDatosIniciales();
EjecutarAplicacion();

void CargarDatosIniciales()
{
    var libro1 = new Libro(1, "978-958-42-1234-5", "Cien años de soledad", "Gabriel García Márquez", 1967, "Novela");
    var libro2 = new Libro(2, "978-84-376-0494-7", "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, "Clásico", false);
    var usuario1 = new Usuario(1, "1020304050", "Ana Pérez", "ana.perez@example.com", "3001234567");
    var usuario2 = new Usuario(2, "5060708090", "Luis Gómez", "luis.gomez@example.com", "3107654321");

    libros.AgregarLibro(libro1);
    libros.AgregarLibro(libro2);
    usuarios.AgregarUsuario(usuario1);
    usuarios.AgregarUsuario(usuario2);
    prestamos.AgregarPrestamo(new Prestamo(
        1,
        libro2,
        usuario1,
        DateTime.Today.AddDays(-17),
        DateTime.Today.AddDays(-3)));
}

void EjecutarAplicacion()
{
    while (true)
    {
        Console.WriteLine("\n========== SISTEMA DE BIBLIOTECA ==========");
        Console.WriteLine("1. Libros");
        Console.WriteLine("2. Usuarios");
        Console.WriteLine("3. Préstamos");
        Console.WriteLine("4. Búsquedas y reportes");
        Console.WriteLine("5. Guardar datos");
        Console.WriteLine("6. Cargar datos");
        Console.WriteLine("7. Reiniciar datos");
        Console.WriteLine("8. Demostrar Array vs List<T>");
        Console.WriteLine("0. Salir");

        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                MenuLibros();
                break;
            case 2:
                MenuUsuarios();
                break;
            case 3:
                MenuPrestamos();
                break;
            case 4:
                MenuReportes();
                break;
            case 5:
                GuardarDatos();
                break;
            case 6:
                CargarDatos();
                break;
            case 7:
                ReiniciarDatos();
                break;
            case 8:
                CompararArrayYList();
                break;
            case 0:
                if (Confirmar("¿Desea salir?"))
                {
                    return;
                }
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
}

void MenuLibros()
{
    while (true)
    {
        Console.WriteLine("\n--- LIBROS ---");
        Console.WriteLine("1. Registrar");
        Console.WriteLine("2. Listar");
        Console.WriteLine("3. Buscar");
        Console.WriteLine("4. Editar");
        Console.WriteLine("5. Eliminar");
        Console.WriteLine("6. Ordenar por título");
        Console.WriteLine("0. Volver");

        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                RegistrarLibro();
                break;
            case 2:
                ListarLibros(libros.ObtenerTodos());
                break;
            case 3:
                BuscarLibro();
                break;
            case 4:
                EditarLibro();
                break;
            case 5:
                EliminarLibro();
                break;
            case 6:
                ListarLibros(libros.OrdenarPorTitulo());
                break;
            case 0:
                return;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
}

void RegistrarLibro()
{
    var libro = new Libro
    {
        Id = LeerEntero("ID"),
        Isbn = LeerTexto("ISBN"),
        Titulo = LeerTexto("Título"),
        Autor = LeerTexto("Autor"),
        AnioPublicacion = LeerEntero("Año de publicación"),
        Categoria = LeerTexto("Categoría"),
        Disponible = true
    };

    Console.WriteLine(libros.AgregarLibro(libro)
        ? "Libro registrado correctamente."
        : "No fue posible registrar: el ID o ISBN ya existen.");
}

void BuscarLibro()
{
    Console.WriteLine("1. Por ID");
    Console.WriteLine("2. Por ISBN");
    Console.WriteLine("3. Por título");
    Console.WriteLine("4. Por autor");
    Console.Write("Criterio: ");
    var criterio = Console.ReadLine()?.Trim();

    if (criterio == "1")
    {
        var libro = libros.BuscarPorId(LeerEntero("ID"));
        Console.WriteLine(libro?.DetalleCompleto() ?? "Libro no encontrado.");
    }
    else
    {
        var texto = LeerTexto("Texto a buscar");
        IReadOnlyList<Libro> resultados = criterio switch
        {
            "2" => libros.BuscarPorIsbn(texto),
            "3" => libros.BuscarPorTitulo(texto),
            "4" => libros.BuscarPorAutor(texto),
            _ => Array.Empty<Libro>()
        };
        ListarLibros(resultados);
    }
}

void EditarLibro()
{
    var libro = libros.BuscarPorId(LeerEntero("ID del libro a editar"));
    if (libro is null)
    {
        Console.WriteLine("Libro no encontrado.");
        return;
    }

    Console.WriteLine("Campos actuales:");
    Console.WriteLine(libro.DetalleCompleto());
    libro.Isbn = LeerTexto($"ISBN [{libro.Isbn}]");
    libro.Titulo = LeerTexto($"Título [{libro.Titulo}]");
    libro.Autor = LeerTexto($"Autor [{libro.Autor}]");
    libro.AnioPublicacion = LeerEntero($"Año [{libro.AnioPublicacion}]");
    libro.Categoria = LeerTexto($"Categoría [{libro.Categoria}]");
    Console.WriteLine("Libro actualizado correctamente.");
}

void EliminarLibro()
{
    var id = LeerEntero("ID del libro");
    var libro = libros.BuscarPorId(id);
    if (libro is null)
    {
        Console.WriteLine("Libro no encontrado.");
        return;
    }

    if (!libro.Disponible || prestamos.ObtenerTodos().Any(p => p.Libro.Id == id && p.Estado != EstadoPrestamo.Devuelto))
    {
        Console.WriteLine("No se puede eliminar: el libro tiene un préstamo activo.");
        return;
    }

    Console.WriteLine(libros.EliminarLibro(id)
        ? "Libro eliminado correctamente."
        : "No fue posible eliminar el libro.");
}

void MenuUsuarios()
{
    while (true)
    {
        Console.WriteLine("\n--- USUARIOS ---");
        Console.WriteLine("1. Registrar");
        Console.WriteLine("2. Listar");
        Console.WriteLine("3. Buscar");
        Console.WriteLine("4. Editar");
        Console.WriteLine("5. Activar o desactivar");
        Console.WriteLine("6. Eliminar");
        Console.WriteLine("7. Ordenar por nombre");
        Console.WriteLine("0. Volver");

        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                RegistrarUsuario();
                break;
            case 2:
                ListarUsuarios(usuarios.ObtenerTodos());
                break;
            case 3:
                BuscarUsuario();
                break;
            case 4:
                EditarUsuario();
                break;
            case 5:
                CambiarEstadoUsuario();
                break;
            case 6:
                EliminarUsuario();
                break;
            case 7:
                ListarUsuarios(usuarios.OrdenarPorNombre());
                break;
            case 0:
                return;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
}

void RegistrarUsuario()
{
    var usuario = new Usuario
    {
        Id = LeerEntero("ID"),
        Documento = LeerTexto("Documento"),
        Nombre = LeerTexto("Nombre"),
        Correo = LeerTexto("Correo"),
        Telefono = LeerTexto("Teléfono"),
        Activo = true
    };

    Console.WriteLine(usuarios.AgregarUsuario(usuario)
        ? "Usuario registrado correctamente."
        : "No fue posible registrar: el ID o documento ya existen.");
}

void BuscarUsuario()
{
    Console.WriteLine("1. Por ID");
    Console.WriteLine("2. Por documento");
    Console.WriteLine("3. Por nombre");
    var criterio = LeerEntero("Criterio");

    if (criterio == 1)
    {
        var usuario = usuarios.BuscarPorId(LeerEntero("ID"));
        Console.WriteLine(usuario?.DetalleCompleto() ?? "Usuario no encontrado.");
    }
    else if (criterio == 2)
    {
        var usuario = usuarios.BuscarPorDocumento(LeerTexto("Documento"));
        Console.WriteLine(usuario?.DetalleCompleto() ?? "Usuario no encontrado.");
    }
    else
    {
        ListarUsuarios(usuarios.BuscarPorNombre(LeerTexto("Nombre")));
    }
}

void EditarUsuario()
{
    var usuario = usuarios.BuscarPorId(LeerEntero("ID del usuario a editar"));
    if (usuario is null)
    {
        Console.WriteLine("Usuario no encontrado.");
        return;
    }

    usuario.Nombre = LeerTexto($"Nombre [{usuario.Nombre}]");
    usuario.Correo = LeerTexto($"Correo [{usuario.Correo}]");
    usuario.Telefono = LeerTexto($"Teléfono [{usuario.Telefono}]");
    Console.WriteLine("Usuario actualizado correctamente.");
}

void CambiarEstadoUsuario()
{
    var usuario = usuarios.BuscarPorId(LeerEntero("ID del usuario"));
    if (usuario is null)
    {
        Console.WriteLine("Usuario no encontrado.");
        return;
    }

    usuario.Activo = !usuario.Activo;
    Console.WriteLine($"Usuario {(usuario.Activo ? "activado" : "desactivado")} correctamente.");
}

void EliminarUsuario()
{
    var id = LeerEntero("ID del usuario");
    if (prestamos.ObtenerTodos().Any(p => p.Usuario.Id == id && p.Estado != EstadoPrestamo.Devuelto))
    {
        Console.WriteLine("No se puede eliminar: el usuario tiene préstamos activos.");
        return;
    }

    Console.WriteLine(usuarios.EliminarUsuario(id)
        ? "Usuario eliminado correctamente."
        : "Usuario no encontrado.");
}

void MenuPrestamos()
{
    while (true)
    {
        Console.WriteLine("\n--- PRÉSTAMOS ---");
        Console.WriteLine("1. Crear");
        Console.WriteLine("2. Listar");
        Console.WriteLine("3. Buscar por ID o estado");
        Console.WriteLine("4. Registrar devolución");
        Console.WriteLine("5. Eliminar");
        Console.WriteLine("6. Ordenar por fecha límite");
        Console.WriteLine("0. Volver");
        
        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                CrearPrestamo();
                break;
            case 2:
                ListarPrestamos(prestamos.ObtenerTodos());
                break;
            case 3:
                BuscarPrestamo();
                break;
            case 4:
                RegistrarDevolucion();
                break;
            case 5:
                EliminarPrestamo();
                break;
            case 6:
                ListarPrestamos(prestamos.OrdenarPorFechaVencimiento());
                break;
            case 0:
                return;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
}

void CrearPrestamo()
{
    var usuario = usuarios.BuscarPorId(LeerEntero("ID del usuario"));
    if (usuario is null)
    {
        Console.WriteLine("Usuario no encontrado.");
        return;
    }
    if (!usuario.Activo)
    {
        Console.WriteLine("El usuario está inactivo.");
        return;
    }

    var libro = libros.BuscarPorId(LeerEntero("ID del libro"));
    if (libro is null)
    {
        Console.WriteLine("Libro no encontrado.");
        return;
    }
    if (!libro.Disponible)
    {
        Console.WriteLine("El libro no está disponible.");
        return;
    }

    var fecha = DateTime.Today;
    var prestamo = new Prestamo(
        LeerEntero("ID del préstamo"),
        libro,
        usuario,
        fecha,
        fecha.AddDays(LeerEntero("Días de préstamo")));

    if (prestamos.AgregarPrestamo(prestamo))
    {
        libro.Disponible = false;
        Console.WriteLine("Préstamo creado correctamente.");
    }
    else
    {
        Console.WriteLine("No fue posible crear: el ID del préstamo ya existe.");
    }
}

void BuscarPrestamo()
{
    Console.WriteLine("1. Por ID");
    Console.WriteLine("2. Activos");
    Console.WriteLine("3. Vencidos");
    Console.WriteLine("4. Devueltos");
    switch (LeerEntero("Criterio"))
    {
        case 1:
            var prestamo = prestamos.BuscarPorId(LeerEntero("ID"));
            Console.WriteLine(prestamo?.DetalleCompleto() ?? "Préstamo no encontrado.");
            break;
        case 2:
            ListarPrestamos(prestamos.BuscarPorEstado(EstadoPrestamo.Activo));
            break;
        case 3:
            ListarPrestamos(prestamos.BuscarVencidos());
            break;
        case 4:
            ListarPrestamos(prestamos.BuscarPorEstado(EstadoPrestamo.Devuelto));
            break;
        default:
            Console.WriteLine("Criterio no válido.");
            break;
    }
}

void RegistrarDevolucion()
{
    var prestamo = prestamos.BuscarPorId(LeerEntero("ID del préstamo"));
    if (prestamo is null)
    {
        Console.WriteLine("Préstamo no encontrado.");
        return;
    }
    if (prestamo.Estado == EstadoPrestamo.Devuelto)
    {
        Console.WriteLine("El préstamo ya fue devuelto.");
        return;
    }

    prestamo.FechaDevolucion = DateTime.Today;
    prestamo.Estado = EstadoPrestamo.Devuelto;
    prestamo.Libro.Disponible = true;
    Console.WriteLine("Devolución registrada correctamente.");
}

void EliminarPrestamo()
{
    var prestamo = prestamos.BuscarPorId(LeerEntero("ID del préstamo"));
    if (prestamo is null)
    {
        Console.WriteLine("Préstamo no encontrado.");
        return;
    }
    if (prestamo.Estado != EstadoPrestamo.Devuelto)
    {
        Console.WriteLine("No se puede eliminar un préstamo activo.");
        return;
    }

    Console.WriteLine(prestamos.EliminarPrestamo(prestamo.Id)
        ? "Préstamo eliminado correctamente."
        : "No fue posible eliminar el préstamo.");
}

void MenuReportes()
{
    Console.WriteLine("\n--- BÚSQUEDAS Y REPORTES ---");
    Console.WriteLine($"Libros: total={libros.TotalLibros}, disponibles={libros.LibrosDisponibles}, prestados={libros.LibrosPrestados}");
    Console.WriteLine($"Usuarios: total={usuarios.TotalUsuarios}, activos={usuarios.UsuariosActivos}, inactivos={usuarios.UsuariosInactivos}");
    Console.WriteLine($"Préstamos: total={prestamos.TotalPrestamos}, activos={prestamos.PrestamosActivos}, vencidos={prestamos.PrestamosVencidos}, devueltos={prestamos.PrestamosDevueltos}");
    Console.WriteLine($"Promedio de días de préstamo: {prestamos.PromedioDiasPrestamo():0.0}");
    Console.WriteLine("\nPréstamos vencidos:");
    ListarPrestamos(prestamos.BuscarVencidos());
}

void GuardarDatos()
{
    try
    {
        var datos = new DatosPersistencia
        {
            Libros = libros.ObtenerTodos().ToList(),
            Usuarios = usuarios.ObtenerTodos().ToList(),
            Prestamos = prestamos.ObtenerTodos().ToList()
        };
        File.WriteAllText(ArchivoDatos, JsonSerializer.Serialize(datos, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Datos guardados en {ArchivoDatos}.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No fue posible guardar los datos: {ex.Message}");
    }
}

void CargarDatos()
{
    if (!File.Exists(ArchivoDatos))
    {
        Console.WriteLine("No existe un archivo de datos guardado.");
        return;
    }

    try
    {
        var datos = JsonSerializer.Deserialize<DatosPersistencia>(File.ReadAllText(ArchivoDatos));
        if (datos is null)
        {
            Console.WriteLine("El archivo no contiene datos válidos.");
            return;
        }

        ReiniciarDatosInternos();
        foreach (var libro in datos.Libros) libros.AgregarLibro(libro);
        foreach (var usuario in datos.Usuarios) usuarios.AgregarUsuario(usuario);
        foreach (var prestamo in datos.Prestamos) prestamos.AgregarPrestamo(prestamo);
        Console.WriteLine("Datos cargados correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"No fue posible cargar los datos: {ex.Message}");
    }
}

void ReiniciarDatos()
{
    if (!Confirmar("¿Desea eliminar los datos actuales y restaurar los ejemplos?"))
    {
        Console.WriteLine("Operación cancelada.");
        return;
    }

    ReiniciarDatosInternos();
    CargarDatosIniciales();
    Console.WriteLine("Datos reiniciados.");
}

void ReiniciarDatosInternos()
{
    libros.Vaciar();
    usuarios.Vaciar();
    prestamos.Vaciar();
}

void CompararArrayYList()
{
    var arreglo = new[] { "Cien años de soledad", "Don Quijote" };
    var lista = new List<string>(arreglo);

    lista.Add("El coronel no tiene quien le escriba");
    Console.WriteLine("Array: longitud fija; para agregar o eliminar se debe crear un arreglo nuevo.");
    Console.WriteLine($"Array actual: {arreglo.Length} elementos.");
    Console.WriteLine("List<T>: longitud dinámica; agrega, elimina, busca, ordena y filtra directamente.");
    Console.WriteLine($"List<T> actual: {lista.Count} elementos.");
}

void ListarLibros(IReadOnlyList<Libro> items)
{
    if (items.Count == 0)
    {
        Console.WriteLine("No hay libros que mostrar.");
        return;
    }
    foreach (var item in items) Console.WriteLine(item.DetalleCompleto());
}

void ListarUsuarios(IReadOnlyList<Usuario> items)
{
    if (items.Count == 0)
    {
        Console.WriteLine("No hay usuarios que mostrar.");
        return;
    }
    foreach (var item in items) Console.WriteLine(item.DetalleCompleto());
}

void ListarPrestamos(IReadOnlyList<Prestamo> items)
{
    if (items.Count == 0)
    {
        Console.WriteLine("No hay préstamos que mostrar.");
        return;
    }
    foreach (var item in items) Console.WriteLine(item.DetalleCompleto());
}

int LeerOpcion(string mensaje)
{
    Console.Write($"{mensaje}: ");
    return int.TryParse(Console.ReadLine(), out var valor) ? valor : -1;
}

int LeerEntero(string mensaje)
{
    while (true)
    {
        Console.Write($"{mensaje}: ");
        if (int.TryParse(Console.ReadLine(), out var valor)) return valor;
        Console.WriteLine("Ingrese un número entero válido.");
    }
}

string LeerTexto(string mensaje)
{
    while (true)
    {
        Console.Write($"{mensaje}: ");
        var valor = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(valor)) return valor;
        Console.WriteLine("El valor no puede estar vacío.");
    }
}

bool Confirmar(string mensaje)
{
    Console.Write($"{mensaje} (S/N): ");
    var respuesta = Console.ReadLine()?.Trim().ToUpperInvariant();
    return respuesta == "S";
}

sealed class DatosPersistencia
{
    public List<Libro> Libros { get; set; } = new();
    public List<Usuario> Usuarios { get; set; } = new();
    public List<Prestamo> Prestamos { get; set; } = new();
}
