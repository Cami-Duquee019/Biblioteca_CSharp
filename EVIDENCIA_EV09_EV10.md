# Evidencia EV09 y EV10

## Lista de chequeo

### EV09 - Interfaces y manejo de excepciones

- [x] Interfaz `IMediaPlayer` con `Play`, `Pause`, `Stop` y `GetCurrentTrack`.
- [x] Clase `MusicPlayer` implementa la interfaz y carga pistas.
- [x] Clase `EdadInvalidaException` hereda de `Exception`.
- [x] Validacion de edad entera entre 0 y 120.
- [x] Captura de `FormatException` para entradas no numericas.
- [x] Bloque `finally` que informa el cierre del proceso.
- [x] Prueba interactiva desde el menu de consola.

### EV10 - Persistencia SQLite y repositorios

- [x] Paquete `Microsoft.Data.Sqlite` configurado.
- [x] Clase `Database` con conexion, ruta local y inicializacion.
- [x] Esquema SQLite con tablas `STRICT`, claves foraneas y restricciones.
- [x] Interfaces e implementaciones de repositorio para libros, usuarios y prestamos.
- [x] Consultas parametrizadas y liberacion de recursos con `using`.
- [x] Servicios desacoplados mediante repositorios inyectados.
- [x] Transacciones para registrar prestamos y devolverlos.
- [x] Manejo controlado de restricciones SQLite y excepciones de dominio.
- [x] Persistencia confirmada mediante la base `biblioteca.db`.
- [x] Archivo `.gitignore` excluye carpetas de compilacion y archivos `*.db`.

## Rúbrica cuantitativa

| Criterio | Peso | Evidencia | Resultado |
|---|---:|---|---:|
| Interfaz y implementacion de reproductor | 15 % | `Models/IMediaPlayer.cs`, `Models/MusicPlayer.cs` | 15 |
| Excepciones y validacion de edad | 15 % | `Models/Exceptions.cs`, opcion 6 de `Program.cs` | 15 |
| Conexion e inicializacion SQLite | 12 % | `Data/Database.cs` | 12 |
| Esquema con integridad referencial | 12 % | Tablas SQLite en `Database.Initialize()` | 12 |
| Patron repositorio | 16 % | Carpeta `Repositories/` | 16 |
| Servicios y consultas SQL seguras | 10 % | Carpeta `Services/` y parametros SQL | 10 |
| Transacciones de prestamo/devolucion | 10 % | `PrestamoRepository.cs` | 10 |
| Persistencia y manejo de errores | 10 % | Base SQLite y bloques de captura | 10 |
| **Total** | **100 %** | | **100** |
