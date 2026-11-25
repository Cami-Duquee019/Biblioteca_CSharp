using System;
using Biblioteca_C.Models;
using Biblioteca_C.Services;

void ShowMainMenu()
{
    Console.WriteLine("\n--------- MENÚ PRINCIPAL ---------");
    Console.WriteLine("1. Libros");
    Console.WriteLine("2. Usuarios");
    Console.WriteLine("3. Préstamos");
    Console.WriteLine("4. Búsquedas y reportes");
    Console.WriteLine("5. Guardar / Cargar datos");
    Console.WriteLine("6. Salir");
    Console.WriteLine("7. Demostrar modelos (EV-07)");
    Console.WriteLine("8. Demostrar colecciones y servicios (EV-08)");
}

void ShowBooksMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- MENÚ LIBROS ---------");
        Console.WriteLine("1.1 Registrar libro");
        Console.WriteLine("1.2 Listar libros");
        Console.WriteLine("1.3 Ver detalle (por ID/ISBN)");
        Console.WriteLine("1.4 Actualizar libro");
        Console.WriteLine("1.5 Eliminar libro");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "1.1":
                RegisterBook();
                break;
            case "1.2":
                ListBooksMenu();
                break;
            case "1.3":
                ViewBookDetail();
                break;
            case "1.4":
                UpdateBookMenu();
                break;
            case "1.5":
                DeleteBook();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void ListBooksMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- LISTAR LIBROS ---------");
        Console.WriteLine("1.2.1 Listar todos");
        Console.WriteLine("1.2.2 Listar disponibles");
        Console.WriteLine("1.2.3 Listar prestados");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "1.2.1":
                ListBooksAll();
                break;
            case "1.2.2":
                ListBooksAvailable();
                break;
            case "1.2.3":
                ListBooksBorrowed();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void UpdateBookMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- ACTUALIZAR LIBRO ---------");
        Console.WriteLine("1.4.1 Editar título");
        Console.WriteLine("1.4.2 Editar autor");
        Console.WriteLine("1.4.3 Editar año / categoría");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "1.4.1":
                EditBookTitle();
                break;
            case "1.4.2":
                EditBookAuthor();
                break;
            case "1.4.3":
                EditBookYearCategory();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void RegisterBook() => Console.WriteLine("Acción seleccionada: registrar libro.");
void ListBooksAll() => Console.WriteLine("Acción seleccionada: listar todos los libros.");
void ListBooksAvailable() => Console.WriteLine("Acción seleccionada: listar libros disponibles.");
void ListBooksBorrowed() => Console.WriteLine("Acción seleccionada: listar libros prestados.");
void ViewBookDetail() => Console.WriteLine("Acción seleccionada: ver detalle del libro por ID/ISBN.");
void EditBookTitle() => Console.WriteLine("Acción seleccionada: editar título del libro.");
void EditBookAuthor() => Console.WriteLine("Acción seleccionada: editar autor del libro.");
void EditBookYearCategory() => Console.WriteLine("Acción seleccionada: editar año/categoría del libro.");
void DeleteBook() => Console.WriteLine("Acción seleccionada: eliminar libro. Validar no permitir si está prestado.");

void ShowUsersMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- MENÚ USUARIOS ---------");
        Console.WriteLine("2.1 Registrar usuario");
        Console.WriteLine("2.2 Listar usuarios");
        Console.WriteLine("2.3 Ver detalle (por ID/documento)");
        Console.WriteLine("2.4 Actualizar usuario");
        Console.WriteLine("2.5 Eliminar usuario");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "2.1":
                RegisterUser();
                break;
            case "2.2":
                ListUsers();
                break;
            case "2.3":
                ViewUserDetail();
                break;
            case "2.4":
                UpdateUserMenu();
                break;
            case "2.5":
                DeleteUser();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void UpdateUserMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- ACTUALIZAR USUARIO ---------");
        Console.WriteLine("2.4.1 Editar nombre");
        Console.WriteLine("2.4.2 Editar contacto");
        Console.WriteLine("2.4.3 Activar / desactivar");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "2.4.1":
                EditUserName();
                break;
            case "2.4.2":
                EditUserContact();
                break;
            case "2.4.3":
                ToggleUserActiveStatus();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void RegisterUser() => Console.WriteLine("Acción seleccionada: registrar usuario.");
void ListUsers() => Console.WriteLine("Acción seleccionada: listar usuarios.");
void ViewUserDetail() => Console.WriteLine("Acción seleccionada: ver detalle del usuario por ID/documento.");
void EditUserName() => Console.WriteLine("Acción seleccionada: editar nombre del usuario.");
void EditUserContact() => Console.WriteLine("Acción seleccionada: editar contacto del usuario.");
void ToggleUserActiveStatus() => Console.WriteLine("Acción seleccionada: activar/desactivar usuario.");
void DeleteUser() => Console.WriteLine("Acción seleccionada: eliminar usuario. Validar no permitir si tiene préstamos activos.");

void ShowLoansMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- MENÚ PRÉSTAMOS ---------");
        Console.WriteLine("3.1 Crear préstamo");
        Console.WriteLine("3.2 Listar préstamos");
        Console.WriteLine("3.3 Ver detalle de préstamo (por ID)");
        Console.WriteLine("3.4 Registrar devolución");
        Console.WriteLine("3.5 Eliminar préstamo");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "3.1":
                CreateLoan();
                break;
            case "3.2":
                ListLoansMenu();
                break;
            case "3.3":
                ViewLoanDetail();
                break;
            case "3.4":
                RegisterReturn();
                break;
            case "3.5":
                DeleteLoan();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void ListLoansMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- LISTAR PRÉSTAMOS ---------");
        Console.WriteLine("3.2.1 Listar todos");
        Console.WriteLine("3.2.2 Listar activos");
        Console.WriteLine("3.2.3 Listar cerrados");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "3.2.1":
                ListLoansAll();
                break;
            case "3.2.2":
                ListLoansActive();
                break;
            case "3.2.3":
                ListLoansClosed();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void CreateLoan()
{
    Console.WriteLine("Acción seleccionada: crear préstamo.");
    Console.WriteLine("Validaciones sugeridas: usuario activo, libro disponible, límites de préstamos y fecha de vencimiento.");
}

void ListLoansAll() => Console.WriteLine("Acción seleccionada: listar todos los préstamos.");
void ListLoansActive() => Console.WriteLine("Acción seleccionada: listar préstamos activos.");
void ListLoansClosed() => Console.WriteLine("Acción seleccionada: listar préstamos cerrados.");
void ViewLoanDetail() => Console.WriteLine("Acción seleccionada: ver detalle del préstamo por ID.");
void RegisterReturn() => Console.WriteLine("Acción seleccionada: registrar devolución, marcar préstamo devuelto y libro disponible.");
void DeleteLoan() => Console.WriteLine("Acción seleccionada: eliminar préstamo. Validar que no esté activo y conservar el historial.");

void ShowSearchReportsMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- BÚSQUEDAS Y REPORTES ---------");
        Console.WriteLine("4.1 Buscar libro (título/autor/ID/categoría)");
        Console.WriteLine("4.2 Buscar usuario (nombre/ID)");
        Console.WriteLine("4.3 Reportes");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "4.1":
                SearchBook();
                break;
            case "4.2":
                SearchUser();
                break;
            case "4.3":
                ReportsMenu();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void ReportsMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- REPORTES ---------");
        Console.WriteLine("4.3.1 Reporte por usuario");
        Console.WriteLine("4.3.2 Reporte por libro");
        Console.WriteLine("4.3.3 Préstamos vencidos");
        Console.WriteLine("4.3.4 Resumen");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "4.3.1":
                ReportByUser();
                break;
            case "4.3.2":
                ReportByBook();
                break;
            case "4.3.3":
                ReportOverdue();
                break;
            case "4.3.4":
                ReportSummary();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void SearchBook() => Console.WriteLine("Acción seleccionada: buscar libro por título, autor, ID o categoría.");
void SearchUser() => Console.WriteLine("Acción seleccionada: buscar usuario por nombre o ID.");
void ReportByUser() => Console.WriteLine("Acción seleccionada: generar reporte por usuario.");
void ReportByBook() => Console.WriteLine("Acción seleccionada: generar reporte por libro.");
void ReportOverdue() => Console.WriteLine("Acción seleccionada: generar reporte de préstamos vencidos.");
void ReportSummary() => Console.WriteLine("Acción seleccionada: generar resumen de la biblioteca.");

void ShowPersistenceMenu()
{
    var opcion = "";
    do
    {
        Console.WriteLine("\n--------- GUARDAR / CARGAR DATOS ---------");
        Console.WriteLine("5.1 Guardar datos");
        Console.WriteLine("5.2 Cargar datos");
        Console.WriteLine("5.3 Reiniciar datos");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "5.1":
                SaveData();
                break;
            case "5.2":
                LoadData();
                break;
            case "5.3":
                ConfirmResetData();
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "0");
}

void ConfirmResetData()
{
    if (ReadYesNo("¿Confirmas reiniciar los datos? (S/N): ") == "S")
    {
        ResetData();
    }
    else
    {
        Console.WriteLine("Reinicio cancelado.");
    }
}

string ReadYesNo(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var respuesta = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (respuesta is "S" or "N")
        {
            return respuesta;
        }

        Console.WriteLine("Respuesta no válida. Ingresa S o N.");
    }
}

void SaveData() => Console.WriteLine("Acción seleccionada: guardar datos (simulado, sin persistencia real).");
void LoadData() => Console.WriteLine("Acción seleccionada: cargar datos (simulado, sin persistencia real).");
void ResetData() => Console.WriteLine("Acción seleccionada: reiniciar datos (simulado, sin persistencia real).");

void DemostrarObjetosPrueba()
{
    var libro1 = new Libro(1, "Cien años de soledad", "Gabriel García Márquez", "978-0307474728", 1967, "Novela");
    var libro2 = new Libro(2, "El principito", "Antoine de Saint-Exupéry", "978-0156012195", 1943, "Literatura");
    var usuario1 = new Usuario(1, "Ana Pérez", "10203040", "ana@example.com", "3001234567");
    var usuario2 = new Usuario(2, "Luis Gómez", "50607080", "luis@example.com", "3107654321");
    var prestamo = new Prestamo(
        1,
        libro1,
        usuario1,
        DateTime.Today.AddDays(-10),
        DateTime.Today.AddDays(-5));

    Console.WriteLine("\n--------- DEMOSTRACIÓN DE MODELOS (EV-07) ---------");
    Console.WriteLine("\n--- Resúmenes de libros ---");
    Console.WriteLine(libro1.ResumenCorto());
    Console.WriteLine(libro2.ResumenCorto());
    Console.WriteLine("\n--- Detalles completos de libros ---");
    Console.WriteLine(libro1.DetalleCompleto());
    Console.WriteLine();
    Console.WriteLine(libro2.DetalleCompleto());
    Console.WriteLine("\n--- Resúmenes de usuarios ---");
    Console.WriteLine(usuario1.ResumenCorto());
    Console.WriteLine(usuario2.ResumenCorto());
    Console.WriteLine("\n--- Detalles completos de usuarios ---");
    Console.WriteLine(usuario1.DetalleCompleto());
    Console.WriteLine();
    Console.WriteLine(usuario2.DetalleCompleto());
    Console.WriteLine("\n--- Préstamo ---");
    Console.WriteLine(prestamo.ResumenCorto());
    Console.WriteLine(prestamo.DetalleCompleto());
    Console.WriteLine("\n--- Validaciones ---");
    Console.WriteLine($"Libro 1 disponible: {libro1.Disponible}");
    Console.WriteLine($"Libro 2 disponible: {libro2.Disponible}");
    Console.WriteLine($"Usuario 1 activo: {usuario1.Activo}");
    Console.WriteLine($"Usuario 2 activo: {usuario2.Activo}");
    Console.WriteLine($"Estado del préstamo: {prestamo.Estado}");
    Console.WriteLine($"¿Está vencido?: {prestamo.EstaVencido()}");
    Console.WriteLine($"Días transcurridos: {prestamo.DiasTranscurridos()}");
}

void DemostrarServicios()
{
    var libroService = new LibroService();
    var usuarioService = new UsuarioService();
    var prestamoService = new PrestamoService();

    var libro1 = new Libro { Id = 1, Isbn = "978-958-42-1234-5", Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", AnioPublicacion = 1967, Categoria = "Novela", Disponible = true };
    var libro2 = new Libro { Id = 2, Isbn = "978-84-376-0494-7", Titulo = "Don Quijote", Autor = "Miguel de Cervantes", AnioPublicacion = 1605, Categoria = "Clásico", Disponible = false };
    var usuario1 = new Usuario { Id = 1, Documento = "1020304050", Nombre = "Ana Pérez", Correo = "ana@example.com", Telefono = "3001234567", Activo = true };
    var usuario2 = new Usuario { Id = 2, Documento = "5060708090", Nombre = "Luis Gómez", Correo = "luis@example.com", Telefono = "3107654321", Activo = false };
    var prestamo = new Prestamo { Id = 1, Libro = libro2, Usuario = usuario1, FechaPrestamo = DateTime.Today.AddDays(-17), FechaVencimiento = DateTime.Today.AddDays(-3), FechaDevolucion = null, Estado = EstadoPrestamo.Activo };

    libroService.AgregarLibro(libro1);
    libroService.AgregarLibro(libro2);
    usuarioService.AgregarUsuario(usuario1);
    usuarioService.AgregarUsuario(usuario2);
    prestamoService.AgregarPrestamo(prestamo);

    Console.WriteLine("\n--- Colecciones con List<T> ---");
    foreach (var libro in libroService.ObtenerTodos()) Console.WriteLine(libro.ResumenCorto());

    Console.WriteLine("\n--- Búsquedas ---");
    foreach (var libro in libroService.BuscarPorAutor("García")) Console.WriteLine($"Autor encontrado: {libro.DetalleCompleto()}");
    Console.WriteLine($"Usuario por documento: {usuarioService.BuscarPorDocumento("1020304050")?.ResumenCorto() ?? "No encontrado"}");
    foreach (var activo in prestamoService.BuscarPorEstado(EstadoPrestamo.Activo)) Console.WriteLine($"Préstamo activo: {activo.ResumenCorto()}");
    foreach (var vencido in prestamoService.BuscarVencidos()) Console.WriteLine($"Préstamo vencido: {vencido.ResumenCorto()}");

    Console.WriteLine("\n--- Ordenaciones ---");
    foreach (var libro in libroService.OrdenarPorTitulo()) Console.WriteLine($"Libro: {libro.Titulo}");
    foreach (var usuario in usuarioService.OrdenarPorNombre()) Console.WriteLine($"Usuario: {usuario.Nombre}");
    foreach (var item in prestamoService.OrdenarPorFechaVencimiento()) Console.WriteLine($"Préstamo: {item.FechaVencimiento:dd/MM/yyyy}");

    Console.WriteLine("\n--- KPIs ---");
    Console.WriteLine($"Libros: total={libroService.TotalLibros}, disponibles={libroService.LibrosDisponibles}, prestados={libroService.LibrosPrestados}");
    Console.WriteLine($"Usuarios: total={usuarioService.TotalUsuarios}, activos={usuarioService.UsuariosActivos}, inactivos={usuarioService.UsuariosInactivos}");
    Console.WriteLine($"Préstamos: total={prestamoService.TotalPrestamos}, activos={prestamoService.PrestamosActivos}, vencidos={prestamoService.PrestamosVencidos}, devueltos={prestamoService.PrestamosDevueltos}");
    Console.WriteLine($"Promedio de días de préstamo: {prestamoService.PromedioDiasPrestamo():0.0}");

    Console.WriteLine("\n--- Array vs List<T> ---");
    Libro[] arreglo = { libro1, libro2 };
    List<Libro> lista = new() { libro1, libro2 };
    Console.WriteLine($"Array: tamaño fijo ({arreglo.Length}); acceso por índice y sin operaciones dinámicas integradas.");
    Console.WriteLine($"List<T>: tamaño dinámico ({lista.Count}); permite agregar, eliminar, buscar, ordenar y filtrar.");
}

void ConfirmExitAndSave()
{
    if (ReadYesNo("¿Guardar antes de salir? (S/N): ") == "S")
    {
        SaveData();
    }
    else
    {
        Console.WriteLine("Saliendo sin guardar.");
    }
}

void RunApplication()
{
    var opcion = "";
    do
    {
        ShowMainMenu();
        Console.Write("Elige una opción del menú: ");
        opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "1":
                ShowBooksMenu();
                break;
            case "2":
                ShowUsersMenu();
                break;
            case "3":
                ShowLoansMenu();
                break;
            case "4":
                ShowSearchReportsMenu();
                break;
            case "5":
                ShowPersistenceMenu();
                break;
            case "6":
                ConfirmExitAndSave();
                break;
            case "7":
                DemostrarObjetosPrueba();
                break;
            case "8":
                DemostrarServicios();
                break;
            default:
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                break;
        }
    } while (opcion != "6");
}

RunApplication();
