using Biblioteca_C.Data;
using Biblioteca_C.Models;
using Biblioteca_C.Repositories;
using Biblioteca_C.Services;
using Microsoft.Data.Sqlite;

var database = new Database();
database.Initialize();

ILibroRepository libroRepository = new LibroRepository(database);
IUsuarioRepository usuarioRepository = new UsuarioRepository(database);
IPrestamoRepository prestamoRepository = new PrestamoRepository(database);

var libros = new LibroService(libroRepository);
var usuarios = new UsuarioService(usuarioRepository);
var prestamos = new PrestamoService(prestamoRepository);

SembrarDatosSiEstaVacio();
EjecutarAplicacion();

void EjecutarAplicacion()
{
    while (true)
    {
        Console.WriteLine("\n========== SISTEMA DE BIBLIOTECA ==========");
        Console.WriteLine("Base de datos: " + database.DatabasePath);
        Console.WriteLine("1. Libros");
        Console.WriteLine("2. Usuarios");
        Console.WriteLine("3. Préstamos");
        Console.WriteLine("4. Búsquedas y reportes");
        Console.WriteLine("5. Reiniciar datos");
        Console.WriteLine("6. Validar edad");
        Console.WriteLine("7. Probar reproductor");
        Console.WriteLine("0. Salir");

        try
        {
            switch (LeerOpcion("Seleccione una opción"))
            {
                case 1: MenuLibros(); break;
                case 2: MenuUsuarios(); break;
                case 3: MenuPrestamos(); break;
                case 4: MenuReportes(); break;
                case 5: ReiniciarDatos(); break;
                case 6: ValidarEdad(); break;
                case 7: ProbarReproductor(); break;
                case 0: return;
                default: Console.WriteLine("Opción no válida."); break;
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            Console.WriteLine("Los datos incumplen una restricción. El ISBN, documento o identificador ya existe.");
        }
        catch (LibroNoDisponibleException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (UsuarioInactivoException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (EdadInvalidaException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error controlado: {ex.Message}");
        }
    }
}

void SembrarDatosSiEstaVacio()
{
    if (libros.TotalLibros > 0 || usuarios.TotalUsuarios > 0) return;

    var libro1 = new Libro(1, "978-958-42-1234-5", "Cien años de soledad", "Gabriel García Márquez", 1967, "Novela");
    var libro2 = new Libro(2, "978-84-376-0494-7", "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, "Clásico");
    var usuario1 = new Usuario(1, "1020304050", "Ana Pérez", "ana.perez@example.com", "3001234567");
    var usuario2 = new Usuario(2, "5060708090", "Luis Gómez", "luis.gomez@example.com", "3107654321");
    libros.AgregarLibro(libro1);
    libros.AgregarLibro(libro2);
    usuarios.AgregarUsuario(usuario1);
    usuarios.AgregarUsuario(usuario2);
}

void MenuLibros()
{
    while (true)
    {
        Console.WriteLine("\n--- LIBROS ---");
        Console.WriteLine("1. Registrar");
        Console.WriteLine("2. Listar");
        Console.WriteLine("3. Buscar por título");
        Console.WriteLine("4. Buscar por ISBN");
        Console.WriteLine("5. Actualizar");
        Console.WriteLine("6. Eliminar");
        Console.WriteLine("7. Ordenar por título");
        Console.WriteLine("0. Volver");

        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                var libro = new Libro
                {
                    Id = LeerEntero("ID"),
                    Isbn = LeerTexto("ISBN"),
                    Titulo = LeerTexto("Título"),
                    Autor = LeerTexto("Autor"),
                    AnioPublicacion = LeerEntero("Año"),
                    Categoria = LeerTexto("Categoría"),
                    Disponible = true
                };
                if (libro.AnioPublicacion <= 0) throw new InvalidOperationException("El año debe ser mayor que cero.");
                Console.WriteLine(libros.AgregarLibro(libro) ? "Libro registrado." : "No fue posible registrar.");
                break;
            case 2: ListarLibros(libros.ObtenerTodos()); break;
            case 3: ListarLibros(libros.BuscarPorTitulo(LeerTexto("Título"))); break;
            case 4:
                var isbn = LeerTexto("ISBN");
                var encontrado = libros.BuscarPorIsbn(isbn);
                ListarLibros(encontrado);
                break;
            case 5:
                var libroEditar = libros.BuscarPorId(LeerEntero("ID"));
                if (libroEditar is null) { Console.WriteLine("Libro no encontrado."); break; }
                libroEditar.Titulo = LeerTexto($"Título [{libroEditar.Titulo}]");
                libroEditar.Autor = LeerTexto($"Autor [{libroEditar.Autor}]");
                libroEditar.AnioPublicacion = LeerEntero($"Año [{libroEditar.AnioPublicacion}]");
                Console.WriteLine(libros.Actualizar(libroEditar) ? "Libro actualizado." : "No fue posible actualizar.");
                break;
            case 6:
                var idEliminar = LeerEntero("ID");
                var libroEliminar = libros.BuscarPorId(idEliminar);
                if (libroEliminar is null) { Console.WriteLine("Libro no encontrado."); break; }
                if (!libroEliminar.Disponible || prestamos.ObtenerTodos().Any(p => p.Libro.Id == idEliminar && p.Estado != EstadoPrestamo.Devuelto))
                    throw new InvalidOperationException("No se puede eliminar: el libro tiene un préstamo activo.");
                Console.WriteLine(libros.EliminarLibro(idEliminar) ? "Libro eliminado." : "No fue posible eliminar.");
                break;
            case 7: ListarLibros(libros.OrdenarPorTitulo()); break;
            case 0: return;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
}

void MenuUsuarios()
{
    while (true)
    {
        Console.WriteLine("\n--- USUARIOS ---");
        Console.WriteLine("1. Registrar");
        Console.WriteLine("2. Listar");
        Console.WriteLine("3. Buscar por nombre");
        Console.WriteLine("4. Actualizar");
        Console.WriteLine("5. Activar/desactivar");
        Console.WriteLine("6. Eliminar");
        Console.WriteLine("0. Volver");

        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                var usuario = new Usuario
                {
                    Id = LeerEntero("ID"),
                    Documento = LeerTexto("Documento"),
                    Nombre = LeerTexto("Nombre"),
                    Correo = LeerTexto("Correo"),
                    Telefono = LeerTexto("Teléfono"),
                    Activo = true
                };
                Console.WriteLine(usuarios.AgregarUsuario(usuario) ? "Usuario registrado." : "No fue posible registrar.");
                break;
            case 2: ListarUsuarios(usuarios.ObtenerTodos()); break;
            case 3: ListarUsuarios(usuarios.BuscarPorNombre(LeerTexto("Nombre"))); break;
            case 4:
                var usuarioEditar = usuarios.BuscarPorId(LeerEntero("ID"));
                if (usuarioEditar is null) { Console.WriteLine("Usuario no encontrado."); break; }
                usuarioEditar.Nombre = LeerTexto($"Nombre [{usuarioEditar.Nombre}]");
                usuarioEditar.Correo = LeerTexto($"Correo [{usuarioEditar.Correo}]");
                Console.WriteLine(usuarios.Actualizar(usuarioEditar) ? "Usuario actualizado." : "No fue posible actualizar.");
                break;
            case 5:
                var usuarioEstado = usuarios.BuscarPorId(LeerEntero("ID"));
                if (usuarioEstado is null) { Console.WriteLine("Usuario no encontrado."); break; }
                usuarioEstado.Activo = !usuarioEstado.Activo;
                usuarios.Actualizar(usuarioEstado);
                Console.WriteLine($"Usuario {(usuarioEstado.Activo ? "activado" : "desactivado")}.");
                break;
            case 6:
                var idUsuario = LeerEntero("ID");
                if (prestamos.ObtenerTodos().Any(p => p.Usuario.Id == idUsuario && p.Estado != EstadoPrestamo.Devuelto))
                    throw new InvalidOperationException("No se puede eliminar: el usuario tiene préstamos activos.");
                Console.WriteLine(usuarios.EliminarUsuario(idUsuario) ? "Usuario eliminado." : "Usuario no encontrado.");
                break;
            case 0: return;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
}

void MenuPrestamos()
{
    while (true)
    {
        Console.WriteLine("\n--- PRÉSTAMOS ---");
        Console.WriteLine("1. Crear");
        Console.WriteLine("2. Listar");
        Console.WriteLine("3. Buscar por ID");
        Console.WriteLine("4. Registrar devolución");
        Console.WriteLine("5. Eliminar devuelto");
        Console.WriteLine("0. Volver");

        switch (LeerOpcion("Seleccione una opción"))
        {
            case 1:
                var usuario = usuarios.BuscarPorId(LeerEntero("ID de usuario"));
                if (usuario is null) { Console.WriteLine("Usuario no encontrado."); break; }
                if (!usuario.Activo) throw new UsuarioInactivoException("El usuario está inactivo.");
                var libro = libros.BuscarPorId(LeerEntero("ID de libro"));
                if (libro is null) { Console.WriteLine("Libro no encontrado."); break; }
                if (!libro.Disponible) throw new LibroNoDisponibleException("El libro no está disponible.");

                var fecha = DateTime.Today;
                var dias = LeerEntero("Días de préstamo");
                if (dias <= 0) throw new InvalidOperationException("Los días deben ser mayores que cero.");
                var prestamo = new Prestamo(LeerEntero("ID del préstamo"), libro, usuario, fecha, fecha.AddDays(dias));
                Console.WriteLine(prestamos.AgregarPrestamo(prestamo) ? "Préstamo registrado." : "No fue posible registrar.");
                break;
            case 2: ListarPrestamos(prestamos.ObtenerTodos()); break;
            case 3:
                var encontrado = prestamos.BuscarPorId(LeerEntero("ID"));
                Console.WriteLine(encontrado?.DetalleCompleto() ?? "Préstamo no encontrado.");
                break;
            case 4:
                Console.WriteLine(prestamos.RegistrarDevolucion(LeerEntero("ID del préstamo"))
                    ? "Devolución registrada."
                    : "El préstamo no existe o ya fue devuelto.");
                break;
            case 5:
                Console.WriteLine(prestamos.EliminarPrestamo(LeerEntero("ID"))
                    ? "Préstamo eliminado."
                    : "Solo pueden eliminarse préstamos devueltos.");
                break;
            case 0: return;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
}

void MenuReportes()
{
    Console.WriteLine("\n--- BÚSQUEDAS Y REPORTES ---");
    Console.WriteLine($"Libros: total={libros.TotalLibros}, disponibles={libros.LibrosDisponibles}, prestados={libros.LibrosPrestados}");
    Console.WriteLine($"Usuarios: total={usuarios.TotalUsuarios}, activos={usuarios.UsuariosActivos}, inactivos={usuarios.UsuariosInactivos}");
    Console.WriteLine($"Préstamos: total={prestamos.TotalPrestamos}, activos={prestamos.PrestamosActivos}, vencidos={prestamos.PrestamosVencidos}, devueltos={prestamos.PrestamosDevueltos}");
    Console.WriteLine($"Promedio de días de préstamo: {prestamos.PromedioDiasPrestamo():0.0}");
    Console.WriteLine("Préstamos vencidos:");
    ListarPrestamos(prestamos.BuscarVencidos());
}

void ReiniciarDatos()
{
    if (!Confirmar("¿Eliminar todos los datos y restaurar los ejemplos?")) return;
    foreach (var prestamo in prestamos.ObtenerTodos().Where(p => p.Estado == EstadoPrestamo.Devuelto).ToList())
        prestamos.EliminarPrestamo(prestamo.Id);
    foreach (var prestamo in prestamos.ObtenerTodos().ToList())
        throw new InvalidOperationException("Primero devuelva o elimine los préstamos activos.");
    foreach (var libro in libros.ObtenerTodos().ToList()) libros.EliminarLibro(libro.Id);
    foreach (var usuario in usuarios.ObtenerTodos().ToList()) usuarios.EliminarUsuario(usuario.Id);
    SembrarDatosSiEstaVacio();
    Console.WriteLine("Datos reiniciados.");
}

void ValidarEdad()
{
    try
    {
        Console.Write("Ingrese la edad: ");
        var entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out var edad))
            throw new FormatException("La edad debe ser un valor numérico.");

        if (edad < 0 || edad > 120)
            throw new EdadInvalidaException("La edad debe estar entre 0 y 120 años.");

        Console.WriteLine($"Edad válida: {edad} años.");
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Entrada no válida: {ex.Message}");
    }
    catch (EdadInvalidaException ex)
    {
        Console.WriteLine($"Entrada fuera de rango: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Cierre del proceso de validación de edad.");
    }
}

void ProbarReproductor()
{
    var reproductor = new MusicPlayer();
    reproductor.LoadTrack("Biblioteca - Pista de prueba");
    IMediaPlayer contrato = reproductor;

    Console.WriteLine("Pista cargada: " + contrato.GetCurrentTrack());
    contrato.Play();
    contrato.Pause();
    contrato.Stop();
}

void ListarLibros(IReadOnlyList<Libro> items)
{
    if (items.Count == 0) Console.WriteLine("No hay libros.");
    foreach (var item in items) Console.WriteLine(item.DetalleCompleto());
}

void ListarUsuarios(IReadOnlyList<Usuario> items)
{
    if (items.Count == 0) Console.WriteLine("No hay usuarios.");
    foreach (var item in items) Console.WriteLine(item.DetalleCompleto());
}

void ListarPrestamos(IReadOnlyList<Prestamo> items)
{
    if (items.Count == 0) Console.WriteLine("No hay préstamos.");
    foreach (var item in items) Console.WriteLine(item.DetalleCompleto());
}

int LeerOpcion(string mensaje)
{
    Console.Write(mensaje + ": ");
    return int.TryParse(Console.ReadLine(), out var valor) ? valor : -1;
}

int LeerEntero(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje + ": ");
        if (int.TryParse(Console.ReadLine(), out var valor)) return valor;
        Console.WriteLine("Ingrese un número entero válido.");
    }
}

string LeerTexto(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje + ": ");
        var valor = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(valor)) return valor;
        Console.WriteLine("El valor no puede estar vacío.");
    }
}

bool Confirmar(string mensaje)
{
    Console.Write(mensaje + " (S/N): ");
    return Console.ReadLine()?.Trim().ToUpperInvariant() == "S";
}
