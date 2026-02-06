using examen.src.core.entities;
using examen.src.core.use_cases;
using examen.src.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace examen
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Iniciando aplicación de consulta de libros y autores...");

            // Setup In-Memory Repositories
            var inMemoryLibroRepository = new InMemoryLibroRepository();
            var allLibrosData = await inMemoryLibroRepository.GetAllLibrosAsync(); // Get data once for AutorRepository
            var inMemoryAutorRepository = new InMemoryAutorRepository(allLibrosData.ToList());
            
            // Setup Use Cases
            var consultarTodosLibrosUseCase = new ConsultarTodosLibrosUseCase(inMemoryLibroRepository);
            var consultarLibrosPorGeneroUseCase = new ConsultarLibrosPorGeneroUseCase(inMemoryLibroRepository);
            var consultarLibrosPorNombreUseCase = new ConsultarLibrosPorNombreUseCase(inMemoryLibroRepository);
            var consultarLibrosPorAutorPaisUseCase = new ConsultarLibrosPorAutorPaisUseCase(inMemoryLibroRepository);
            var consultarAutoresPorGeneroLibroUseCase = new ConsultarAutoresPorGeneroLibroUseCase(inMemoryAutorRepository);

            bool running = true;
            while (running)
            {
                DisplayMenu();
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- Consultar todos los libros ---");
                        var todosLosLibros = await consultarTodosLibrosUseCase.ExecuteAsync();
                        PrintLibros(todosLosLibros);
                        break;
                    case "2":
                        Console.WriteLine("\n--- Consultar libros por género ---");
                        Console.Write("Ingrese el género (ej. Ciencia Ficción, Romance): ");
                        string genero = Console.ReadLine() ?? "";
                        var librosPorGenero = await consultarLibrosPorGeneroUseCase.ExecuteAsync(genero);
                        PrintLibros(librosPorGenero);
                        break;
                    case "3":
                        Console.WriteLine("\n--- Consultar libros por nombre (contiene) ---");
                        Console.Write("Ingrese parte del nombre del libro (ej. Algebra, Señor): ");
                        string nombrePartial = Console.ReadLine() ?? "";
                        var librosPorNombre = await consultarLibrosPorNombreUseCase.ExecuteAsync(nombrePartial);
                        PrintLibros(librosPorNombre);
                        break;
                    case "4":
                        Console.WriteLine("\n--- Consultar libros por país de autor ---");
                        Console.Write("Ingrese el país del autor (ej. Francia, Colombia): ");
                        string paisAutor = Console.ReadLine() ?? "";
                        var librosPorAutorPais = await consultarLibrosPorAutorPaisUseCase.ExecuteAsync(paisAutor);
                        PrintLibros(librosPorAutorPais);
                        break;
                    case "5":
                        Console.WriteLine("\n--- Consultar autores por género de libro ---");
                        Console.Write("Ingrese el género del libro (ej. Romance, Fantasía): ");
                        string generoLibroAutor = Console.ReadLine() ?? "";
                        var autoresPorGeneroLibro = await consultarAutoresPorGeneroLibroUseCase.ExecuteAsync(generoLibroAutor);
                        PrintAutores(autoresPorGeneroLibro);
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Saliendo de la aplicación. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida, por favor intente de nuevo.");
                        break;
                }
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("╔═══════════════════════════════════════════════╗");
            Console.WriteLine("║                 MENÚ DE CONSULTAS                 ║");
            Console.WriteLine("╠═══════════════════════════════════════════════╣");
            Console.WriteLine("║ 1. Consultar todos los libros                     ║");
            Console.WriteLine("║ 2. Consultar libros por género                    ║");
            Console.WriteLine("║ 3. Consultar libros por nombre (contiene)         ║");
            Console.WriteLine("║ 4. Consultar libros por país de autor             ║");
            Console.WriteLine("║ 5. Consultar autores por género de libro          ║");
            Console.WriteLine("║ 6. Salir                                          ║");
            Console.WriteLine("╚═══════════════════════════════════════════════╝");
            Console.Write("Seleccione una opción: ");
        }

        static void PrintLibros(IEnumerable<Libro> libros)
        {
            if (libros == null || !libros.Any())
            {
                Console.WriteLine("    No se encontraron libros.");
                return;
            }
            foreach (var libro in libros)
            {
                Console.WriteLine($"    Id: {libro.Id}, Nombre: {libro.Nombre}, Género: {libro.Genero}, Editorial: {libro.Editorial}, Año: {libro.AnioPublicacion}, Precio: {libro.Precio:C}");
                if (libro.Autores != null && libro.Autores.Any())
                {
                    Console.WriteLine("        Autores:");
                    foreach (var autor in libro.Autores)
                    {
                        Console.WriteLine($"            - {autor.Nombre} ({autor.Pais})");
                    }
                }
            }
        }

        static void PrintAutores(IEnumerable<Autor> autores)
        {
            if (autores == null || !autores.Any())
            {
                Console.WriteLine("    No se encontraron autores.");
                return;
            }
            foreach (var autor in autores)
            {
                Console.WriteLine($"    Id: {autor.Id}, Nombre: {autor.Nombre}, País: {autor.Pais}, Año Nacimiento: {autor.AnioNacimiento}");
                if (autor.Libros != null && autor.Libros.Any())
                {
                    Console.WriteLine("        Libros escritos:");
                    foreach (var libro in autor.Libros)
                    {
                        Console.WriteLine($"            - {libro.Nombre} ({libro.Genero})");
                    }
                }
            }
        }
    }
}