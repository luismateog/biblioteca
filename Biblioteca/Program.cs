using Biblioteca.Models;
using Biblioteca.Services;
using Biblioteca.Data;
using Biblioteca.Repositories;
using System;

internal static class Program
{
    private static LibroService libroService = null!;
    private static UsuarioService usuarioService = null!;
    private static PrestamoService prestamoService = null!;

    private static void Main()
    {
        try
        {
            var database = new Database();
            database.Initialize();
            libroService = new LibroService(new LibroRepository(database));
            usuarioService = new UsuarioService(new UsuarioRepository(database));
            prestamoService = new PrestamoService(new PrestamoRepository(database));
            ShowMainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo iniciar la base de datos: {ex.Message}");
        }
    }

    private static void ShowMainMenu()
    {
        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE BIBLIOTECA ===");
            Console.WriteLine("1. Libros\n2. Usuarios\n3. Préstamos\n4. Búsquedas y reportes\n5. Guardar / Cargar datos\n6. Salir\n7. Demostración de modelos\n8. Demostración de servicios y colecciones");
            try
            {
                switch (ReadOption("Seleccione una opción", 1, 8))
                {
                case 1: ShowBooksMenu(); break;
                case 2: ShowUsersMenu(); break;
                case 3: ShowLoansMenu(); break;
                case 4: ShowSearchReportsMenu(); break;
                case 5: ShowPersistenceMenu(); break;
                case 6: salir = ConfirmExitAndSave(); break;
                case 7: ShowModelExamples(); break;
                case 8: ShowServicesExample(); break;
                }
            }
            catch (Exception ex) { Console.WriteLine($"No se pudo completar la operación: {ex.Message}"); WaitForUser(); }
        }
        Console.WriteLine("Gracias por utilizar el sistema. Hasta pronto.");
    }

    private static void ShowModelExamples()
    {
        Console.Clear();
        Console.WriteLine("=== DEMOSTRACIÓN DE MODELOS ===");

        var libro1 = new Libro(1, "Cien años de soledad", "Gabriel García Márquez", "978-0307474728", 1967, "Novela");
        var libro2 = new Libro(2, "El principito", "Antoine de Saint-Exupéry", "978-0156012195", 1943, "Fábula");
        var usuario1 = new Usuario(1, "Ana Pérez", "10203040", "ana@example.com", "3001234567");
        var usuario2 = new Usuario(2, "Luis Gómez", "50607080", "luis@example.com", "3109876543");
        var prestamo = new Prestamo(1, libro1, usuario1, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(12));

        Console.WriteLine("\n--- Libros: resúmenes ---");
        Console.WriteLine(libro1.ResumenCorto());
        Console.WriteLine(libro2.ResumenCorto());
        Console.WriteLine("\n--- Libros: detalles completos ---");
        Console.WriteLine(libro1.DetalleCompleto());
        Console.WriteLine(libro2.DetalleCompleto());
        Console.WriteLine($"Validación Disponible (libro 1): {libro1.Disponible}");
        Console.WriteLine($"Validación Disponible (libro 2): {libro2.Disponible}");

        Console.WriteLine("\n--- Usuarios: resúmenes ---");
        Console.WriteLine(usuario1.ResumenCorto());
        Console.WriteLine(usuario2.ResumenCorto());
        Console.WriteLine("\n--- Usuarios: detalles completos ---");
        Console.WriteLine(usuario1.DetalleCompleto());
        Console.WriteLine(usuario2.DetalleCompleto());
        Console.WriteLine($"Validación Activo (usuario 1): {usuario1.Activo}");
        Console.WriteLine($"Validación Activo (usuario 2): {usuario2.Activo}");

        Console.WriteLine("\n--- Préstamo ---");
        Console.WriteLine(prestamo.ResumenCorto());
        Console.WriteLine(prestamo.DetalleCompleto());
        Console.WriteLine($"Validación Estado: {prestamo.Estado}");
        Console.WriteLine($"Validación EstaVencido(): {prestamo.EstaVencido()}");
        Console.WriteLine($"Validación DiasTranscurridos(): {prestamo.DiasTranscurridos()}");
        WaitForUser();
    }

    private static void ShowServicesExample()
    {
        Console.Clear();
        Console.WriteLine("=== SERVICIOS Y COLECCIONES ===");

        var libroService = Program.libroService;
        var usuarioService = Program.usuarioService;
        var prestamoService = Program.prestamoService;

        Console.WriteLine("\n--- Búsquedas ---");
        Console.WriteLine($"Libros persistidos: {libroService.ObtenerTotal()}");
        Console.WriteLine($"Usuarios persistidos: {usuarioService.ObtenerTotal()}");
        Console.WriteLine($"Préstamo por estado Activo: {prestamoService.BuscarPorEstado(EstadoPrestamo.Activo).Count}");

        Console.WriteLine("\n--- Ordenaciones ---");
        Console.WriteLine("Libros por título: " + string.Join(", ", libroService.ObtenerOrdenadosPorTitulo().Select(libro => libro.Titulo)));
        Console.WriteLine("Usuarios por nombre: " + string.Join(", ", usuarioService.ObtenerOrdenadosPorNombre().Select(usuario => usuario.Nombre)));
        Console.WriteLine("Préstamos por vencimiento: " + string.Join(", ", prestamoService.ObtenerOrdenadosPorFechaVencimiento().Select(prestamo => prestamo.Id)));

        Console.WriteLine("\n--- KPIs ---");
        Console.WriteLine($"Libros: {libroService.ObtenerTotal()} total, {libroService.ObtenerDisponibles()} disponibles, {libroService.ObtenerPrestados()} prestados.");
        Console.WriteLine($"Usuarios: {usuarioService.ObtenerTotal()} total, {usuarioService.ObtenerActivos()} activos, {usuarioService.ObtenerInactivos()} inactivos.");
        Console.WriteLine($"Préstamos: {prestamoService.ObtenerTotal()} total, {prestamoService.ObtenerActivos()} activos, {prestamoService.ObtenerVencidos()} vencidos, {prestamoService.ObtenerDevueltos()} devueltos; promedio de {prestamoService.ObtenerPromedioDiasPrestamo():F1} días.");

        Console.WriteLine("\nLos cambios de los servicios se leen desde SQLite y permanecen tras reiniciar.");
        WaitForUser();
    }
    private static int ReadOption(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} ({min}-{max}): ");
            string? input = Console.ReadLine();
            if (int.TryParse(input?.Trim(), out int option) && option >= min && option <= max) return option;
            Console.WriteLine("Entrada no válida. Intente nuevamente.");
        }
    }

    private static bool Confirm(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (S/N): ");
            string answer = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (answer == "S") return true;
            if (answer == "N") return false;
            Console.WriteLine("Respuesta no válida. Escriba S o N.");
        }
    }

    private static void WaitForUser() { Console.WriteLine("\nPresione una tecla para continuar..."); Console.ReadKey(true); }

    private static void ShowBooksMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear(); Console.WriteLine("=== LIBROS ===\n1. Registrar libro\n2. Listar libros\n3. Ver detalle (ID/ISBN)\n4. Actualizar libro\n5. Eliminar libro\n0. Volver");
            switch (ReadOption("Seleccione una opción", 0, 5))
            {
                case 1: RegisterBook(); break;
                case 2: ListBooksMenu(); break;
                case 3: ViewBookDetail(); break;
                case 4: UpdateBookMenu(); break;
                case 5: DeleteBook(); break;
                case 0: volver = true; continue;
            }
            WaitForUser();
        }
    }

    private static void ListBooksMenu()
    {
        Console.Clear(); Console.WriteLine("=== LISTAR LIBROS ===\n1. Listar todos\n2. Listar disponibles\n3. Listar prestados\n0. Volver");
        switch (ReadOption("Seleccione una opción", 0, 3)) { case 1: ListBooksAll(); break; case 2: ListBooksAvailable(); break; case 3: ListBooksBorrowed(); break; }
    }

    private static void UpdateBookMenu()
    {
        Console.Clear(); Console.WriteLine("=== ACTUALIZAR LIBRO ===\n1. Editar título\n2. Editar autor\n3. Editar año / categoría\n0. Volver");
        switch (ReadOption("Seleccione una opción", 0, 3)) { case 1: EditBookTitle(); break; case 2: EditBookAuthor(); break; case 3: EditBookYearCategory(); break; }
    }

    private static void ShowUsersMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear(); Console.WriteLine("=== USUARIOS ===\n1. Registrar usuario\n2. Listar usuarios\n3. Ver detalle (ID/documento)\n4. Actualizar usuario\n5. Eliminar usuario\n0. Volver");
            switch (ReadOption("Seleccione una opción", 0, 5))
            {
                case 1: RegisterUser(); break; case 2: ListUsers(); break; case 3: ViewUserDetail(); break; case 4: UpdateUserMenu(); break; case 5: DeleteUser(); break; case 0: volver = true; continue;
            }
            WaitForUser();
        }
    }

    private static void UpdateUserMenu()
    {
        Console.Clear(); Console.WriteLine("=== ACTUALIZAR USUARIO ===\n1. Editar nombre\n2. Editar contacto\n3. Activar / desactivar\n0. Volver");
        switch (ReadOption("Seleccione una opción", 0, 3)) { case 1: EditUserName(); break; case 2: EditUserContact(); break; case 3: ToggleUserActiveStatus(); break; }
    }

    private static void ShowLoansMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear(); Console.WriteLine("=== PRÉSTAMOS ===\n1. Crear préstamo\n2. Listar préstamos\n3. Ver detalle (ID)\n4. Registrar devolución\n5. Eliminar préstamo\n0. Volver");
            switch (ReadOption("Seleccione una opción", 0, 5))
            {
                case 1: CreateLoan(); break; case 2: ListLoansMenu(); break; case 3: ViewLoanDetail(); break; case 4: RegisterReturn(); break; case 5: DeleteLoan(); break; case 0: volver = true; continue;
            }
            WaitForUser();
        }
    }

    private static void ListLoansMenu()
    {
        Console.Clear(); Console.WriteLine("=== LISTAR PRÉSTAMOS ===\n1. Todos\n2. Activos\n3. Cerrados (devueltos)\n0. Volver");
        switch (ReadOption("Seleccione una opción", 0, 3)) { case 1: ListLoansAll(); break; case 2: ListLoansActive(); break; case 3: ListLoansClosed(); break; }
        WaitForUser();
    }

    private static void ShowSearchReportsMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear(); Console.WriteLine("=== BÚSQUEDAS Y REPORTES ===\n1. Buscar libro\n2. Buscar usuario\n3. Reportes\n0. Volver");
            switch (ReadOption("Seleccione una opción", 0, 3)) { case 1: SearchBook(); break; case 2: SearchUser(); break; case 3: ReportsMenu(); break; case 0: volver = true; continue; }
            WaitForUser();
        }
    }

    private static void ReportsMenu()
    {
        Console.Clear(); Console.WriteLine("=== REPORTES ===\n1. Préstamos por usuario\n2. Préstamos por libro\n3. Préstamos vencidos\n4. Resumen general\n0. Volver");
        switch (ReadOption("Seleccione una opción", 0, 4)) { case 1: ReportByUser(); break; case 2: ReportByBook(); break; case 3: ReportOverdue(); break; case 4: ReportSummary(); break; }
        WaitForUser();
    }

    private static void ShowPersistenceMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear(); Console.WriteLine("=== GUARDAR / CARGAR DATOS ===\n1. Guardar datos\n2. Cargar datos\n3. Reiniciar datos\n0. Volver");
            switch (ReadOption("Seleccione una opción", 0, 3)) { case 1: SaveData(); break; case 2: LoadData(); break; case 3: ResetData(); break; case 0: volver = true; continue; }
            WaitForUser();
        }
    }

    private static bool ConfirmExitAndSave()
    {
        if (Confirm("¿Guardar antes de salir?")) SaveData();
        return Confirm("¿Confirma que desea salir?");
    }

    private static void RegisterBook()
    {
        Console.Clear(); Console.WriteLine("=== REGISTRAR LIBRO ===");
        string titulo = ReadRequiredText("Título");
        string autor = ReadRequiredText("Autor");
        string isbn = ReadRequiredText("ISBN");
        if (libroService.BuscarPorIsbn(isbn) is not null) { Console.WriteLine("Ya existe un libro con ese ISBN."); return; }
        int anio;
        do { Console.Write("Año de publicación: "); } while (!int.TryParse(Console.ReadLine(), out anio) || anio < 0 || anio > DateTime.Today.Year);
        string categoria = ReadRequiredText("Categoría");
        int id = checked((int)libroService.AgregarLibro(new Libro(0, titulo, autor, isbn, anio, categoria)));
        Console.WriteLine($"Libro registrado correctamente con ID {id}.");
    }
    private static void ListBooksAll() => PrintBooks(libroService.ObtenerTodos());
    private static void ListBooksAvailable() => PrintBooks(libroService.ObtenerTodos().Where(libro => libro.Disponible).ToList());
    private static void ListBooksBorrowed() => PrintBooks(libroService.ObtenerTodos().Where(libro => !libro.Disponible).ToList());
    private static void PrintBooks(List<Libro> libros)
    {
        if (libros.Count == 0) { Console.WriteLine("No hay libros para mostrar."); return; }
        foreach (Libro libro in libros) Console.WriteLine($"{libro.Id}. {libro.ResumenCorto()} — ISBN {libro.ISBN} — {(libro.Disponible ? "Disponible" : "Prestado")}");
    }
    private static Libro? FindBook()
    {
        Console.Write("Ingrese ID o ISBN: "); string dato = (Console.ReadLine() ?? "").Trim();
        return int.TryParse(dato, out int id) ? libroService.BuscarPorId(id) : libroService.BuscarPorIsbn(dato);
    }
    private static void ViewBookDetail() { Libro? libro = FindBook(); Console.WriteLine(libro?.DetalleCompleto() ?? "Libro no encontrado."); }
    private static Libro? FindBookForUpdate() { Libro? libro = FindBook(); if (libro is null) Console.WriteLine("Libro no encontrado."); return libro; }
    private static void EditBookTitle() { Libro? libro = FindBookForUpdate(); if (libro is not null) { libro.Titulo = ReadRequiredText("Nuevo título"); libroService.Actualizar(libro); Console.WriteLine("Título actualizado."); } }
    private static void EditBookAuthor() { Libro? libro = FindBookForUpdate(); if (libro is not null) { libro.Autor = ReadRequiredText("Nuevo autor"); libroService.Actualizar(libro); Console.WriteLine("Autor actualizado."); } }
    private static void EditBookYearCategory()
    {
        Libro? libro = FindBookForUpdate(); if (libro is null) return;
        int anio; do { Console.Write("Nuevo año: "); } while (!int.TryParse(Console.ReadLine(), out anio) || anio < 0 || anio > DateTime.Today.Year);
        libro.AnioPublicacion = anio; libro.Categoria = ReadRequiredText("Nueva categoría"); libroService.Actualizar(libro); Console.WriteLine("Año y categoría actualizados.");
    }
    private static void DeleteBook()
    {
        Libro? libro = FindBookForUpdate(); if (libro is null) return;
        if (!libro.Disponible) { Console.WriteLine("No se puede eliminar un libro prestado."); return; }
        if (Confirm($"¿Eliminar '{libro.Titulo}'?")) { libroService.EliminarLibro(libro.Id); Console.WriteLine("Libro eliminado."); } else Console.WriteLine("Eliminación cancelada.");
    }
    private static void RegisterUser()
    {
        Console.Clear();
        Console.WriteLine("=== REGISTRAR USUARIO ===");

        string nombre = ReadRequiredText("Nombre");
        string documento = ReadRequiredText("Documento");

        if (usuarioService.BuscarPorDocumento(documento) is not null)
        {
            Console.WriteLine("Ya existe un usuario con ese documento.");
            return;
        }

        string correo = ReadRequiredText("Correo");
        string telefono = ReadRequiredText("Teléfono");
        var usuario = new Usuario(0, nombre, documento, correo, telefono);
        usuario.Id = checked((int)usuarioService.AgregarUsuario(usuario));

        Console.WriteLine($"Usuario registrado correctamente con ID {usuario.Id}.");
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = (Console.ReadLine() ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(value)) return value;
            Console.WriteLine("Este campo es obligatorio.");
        }
    }
    private static void ListUsers()
    {
        List<Usuario> usuarios = usuarioService.ObtenerTodos();
        if (usuarios.Count == 0)
        {
            Console.WriteLine("No hay usuarios registrados.");
            return;
        }

        foreach (Usuario usuario in usuarios)
            Console.WriteLine($"{usuario.Id}. {usuario.Nombre} — documento {usuario.Documento} — {(usuario.Activo ? "Activo" : "Inactivo")}");
    }
    private static Usuario? FindUser()
    {
        Console.Write("Ingrese ID o documento: "); string dato = (Console.ReadLine() ?? "").Trim();
        return int.TryParse(dato, out int id) ? usuarioService.BuscarPorId(id) : usuarioService.BuscarPorDocumento(dato);
    }
    private static void ViewUserDetail() { Usuario? usuario = FindUser(); Console.WriteLine(usuario?.DetalleCompleto() ?? "Usuario no encontrado."); }
    private static void EditUserName() { Usuario? usuario = FindUser(); if (usuario is null) { Console.WriteLine("Usuario no encontrado."); return; } usuario.Nombre = ReadRequiredText("Nuevo nombre"); usuarioService.Actualizar(usuario); Console.WriteLine("Nombre actualizado."); }
    private static void EditUserContact() { Usuario? usuario = FindUser(); if (usuario is null) { Console.WriteLine("Usuario no encontrado."); return; } usuario.Correo = ReadRequiredText("Nuevo correo"); usuario.Telefono = ReadRequiredText("Nuevo teléfono"); usuarioService.Actualizar(usuario); Console.WriteLine("Contacto actualizado."); }
    private static void ToggleUserActiveStatus() { Usuario? usuario = FindUser(); if (usuario is null) { Console.WriteLine("Usuario no encontrado."); return; } usuario.Activo = !usuario.Activo; usuarioService.Actualizar(usuario); Console.WriteLine($"Usuario {(usuario.Activo ? "activado" : "desactivado")}."); }
    private static void DeleteUser()
    {
        Usuario? usuario = FindUser(); if (usuario is null) { Console.WriteLine("Usuario no encontrado."); return; }
        if (prestamoService.ObtenerTodos().Any(prestamo => prestamo.Usuario.Id == usuario.Id && prestamo.Estado == EstadoPrestamo.Activo)) { Console.WriteLine("No se puede eliminar: tiene préstamos activos."); return; }
        if (Confirm($"¿Eliminar a {usuario.Nombre}?")) { usuarioService.EliminarUsuario(usuario.Id); Console.WriteLine("Usuario eliminado."); } else Console.WriteLine("Eliminación cancelada.");
    }
    private static void CreateLoan()
    {
        Console.Clear(); Console.WriteLine("=== CREAR PRÉSTAMO ===");
        Console.Write("ID del usuario: "); if (!int.TryParse(Console.ReadLine(), out int usuarioId)) { Console.WriteLine("ID inválido."); return; }
        Usuario? usuario = usuarioService.BuscarPorId(usuarioId); if (usuario is null || !usuario.Activo) { Console.WriteLine("Usuario inexistente o inactivo."); return; }
        Console.Write("ID del libro: "); if (!int.TryParse(Console.ReadLine(), out int libroId)) { Console.WriteLine("ID inválido."); return; }
        Libro? libro = libroService.BuscarPorId(libroId); if (libro is null || !libro.Disponible) { Console.WriteLine("Libro inexistente o no disponible."); return; }
        int id = checked((int)prestamoService.AgregarPrestamo(new Prestamo(0, libro, usuario, DateTime.Today, DateTime.Today.AddDays(14))));
        Console.WriteLine($"Préstamo creado correctamente con ID {id}; vence el {DateTime.Today.AddDays(14):yyyy-MM-dd}.");
    }
    private static void PrintLoans(List<Prestamo> prestamos) { if (prestamos.Count == 0) { Console.WriteLine("No hay préstamos para mostrar."); return; } foreach (Prestamo prestamo in prestamos) Console.WriteLine(prestamo.ResumenCorto()); }
    private static void ListLoansAll() => PrintLoans(prestamoService.ObtenerTodos());
    private static void ListLoansActive() => PrintLoans(prestamoService.ObtenerTodos().Where(prestamo => prestamo.Estado == EstadoPrestamo.Activo).ToList());
    private static void ListLoansClosed() => PrintLoans(prestamoService.BuscarPorEstado(EstadoPrestamo.Devuelto));
    private static Prestamo? FindLoan() { Console.Write("ID del préstamo: "); return int.TryParse(Console.ReadLine(), out int id) ? prestamoService.BuscarPorId(id) : null; }
    private static void ViewLoanDetail() { Prestamo? prestamo = FindLoan(); Console.WriteLine(prestamo?.DetalleCompleto() ?? "Préstamo no encontrado."); }
    private static void RegisterReturn() { Prestamo? prestamo = FindLoan(); if (prestamo is null) { Console.WriteLine("Préstamo no encontrado."); return; } if (prestamoService.RegistrarDevolucion(prestamo.Id, DateTime.Today)) Console.WriteLine("Devolución registrada; libro disponible."); else Console.WriteLine("El préstamo ya está cerrado."); }
    private static void DeleteLoan() { Prestamo? prestamo = FindLoan(); if (prestamo is null) { Console.WriteLine("Préstamo no encontrado."); return; } if (Confirm("¿Eliminar este préstamo?")) { prestamoService.EliminarPrestamo(prestamo.Id); Console.WriteLine("Préstamo eliminado."); } else Console.WriteLine("Eliminación cancelada."); }
    private static void SearchBook() { Console.Write("Texto de búsqueda: "); string q = (Console.ReadLine() ?? "").Trim(); List<Libro> encontrados = libroService.BuscarPorTitulo(q).Concat(libroService.BuscarPorAutor(q)).Concat(libroService.ObtenerTodos().Where(libro => libro.ISBN.Contains(q, StringComparison.OrdinalIgnoreCase) || libro.Categoria.Contains(q, StringComparison.OrdinalIgnoreCase) || libro.Id.ToString() == q)).Distinct().ToList(); PrintBooks(encontrados); }
    private static void SearchUser() { Console.Write("Nombre, documento o ID: "); string q = (Console.ReadLine() ?? "").Trim(); List<Usuario> encontrados = usuarioService.BuscarPorNombre(q).Concat(usuarioService.ObtenerTodos().Where(usuario => usuario.Documento.Contains(q, StringComparison.OrdinalIgnoreCase) || usuario.Id.ToString() == q)).Distinct().ToList(); if (encontrados.Count == 0) Console.WriteLine("No se encontraron usuarios."); else foreach (Usuario usuario in encontrados) Console.WriteLine($"{usuario.Id}. {usuario.ResumenCorto()} — {(usuario.Activo ? "Activo" : "Inactivo")}"); }
    private static void ReportByUser() { Usuario? usuario = FindUser(); if (usuario is null) { Console.WriteLine("Usuario no encontrado."); return; } PrintLoans(prestamoService.ObtenerTodos().Where(prestamo => prestamo.Usuario.Id == usuario.Id).ToList()); }
    private static void ReportByBook() { Libro? libro = FindBook(); if (libro is null) { Console.WriteLine("Libro no encontrado."); return; } PrintLoans(prestamoService.ObtenerTodos().Where(prestamo => prestamo.Libro.Id == libro.Id).ToList()); }
    private static void ReportOverdue() => PrintLoans(prestamoService.ObtenerTodos().Where(prestamo => prestamo.Estado == EstadoPrestamo.Vencido || prestamo.EstaVencido()).ToList());
    private static void ReportSummary() => Console.WriteLine($"Libros: {libroService.ObtenerTotal()} total, {libroService.ObtenerDisponibles()} disponibles, {libroService.ObtenerPrestados()} prestados. Usuarios: {usuarioService.ObtenerTotal()} total. Préstamos: {prestamoService.ObtenerTotal()} total, {prestamoService.ObtenerActivos()} activos, {prestamoService.ObtenerVencidos()} vencidos, {prestamoService.ObtenerDevueltos()} devueltos.");
    private static void SaveData() => Console.WriteLine("Los cambios se guardan automáticamente en biblioteca.db.");
    private static void LoadData() => Console.WriteLine($"Datos persistidos: {libroService.ObtenerTotal()} libros, {usuarioService.ObtenerTotal()} usuarios y {prestamoService.ObtenerTotal()} préstamos.");
    private static void ResetData()
    {
        if (Confirm("¿Confirma que desea reiniciar los datos?")) Console.WriteLine("El reinicio se puede realizar eliminando cada registro desde sus menús para conservar las relaciones de préstamos.");
        else Console.WriteLine("Reinicio cancelado.");
    }
}
