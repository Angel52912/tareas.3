using System;
using System.Collections.Generic;
using System.Linq;
using mercadoutm.src.core.entities;
using mercadoutm.src.applications.services;
using mercadoutm.src.core.use_case; // New using statement

namespace mercadoutm
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Iniciando aplicación de gestión de libros...");

            // --- Mock Data ---
            var autor1 = new Autor { Nombre = "Isaac Asimov", Pais = "Rusia", AnoNacimiento = 1920 };
            var autor2 = new Autor { Nombre = "Frank Herbert", Pais = "Estados Unidos", AnoNacimiento = 1920 };
            var autor3 = new Autor { Nombre = "Jane Austen", Pais = "Reino Unido", AnoNacimiento = 1775 };
            var autor4 = new Autor { Nombre = "Albert Camus", Pais = "Francia", AnoNacimiento = 1913 };
            var autor5 = new Autor { Nombre = "René Descartes", Pais = "Francia", AnoNacimiento = 1596 };
            var autor6 = new Autor { Nombre = "Ada Lovelace", Pais = "Reino Unido", AnoNacimiento = 1815 };

            var libros = new List<Libro>
            {
                new Libro
                {
                    Nombre = "Yo, Robot",
                    ISBN = "978-0553803710",
                    Editorial = "Doubleday",
                    AnoPublicacion = 1950,
                    Precio = 12.50m,
                    Autores = new List<Autor> { autor1 },
                    Genero = "Ci-fi"
                },
                new Libro
                {
                    Nombre = "Dune",
                    ISBN = "978-0441172719",
                    Editorial = "Chilton Books",
                    AnoPublicacion = 1965,
                    Precio = 15.00m,
                    Autores = new List<Autor> { autor2 },
                    Genero = "Ci-fi"
                },
                new Libro
                {
                    Nombre = "Orgullo y Prejuicio",
                    ISBN = "978-0141439518",
                    Editorial = "T. Egerton, Whitehall",
                    AnoPublicacion = 1813,
                    Precio = 9.99m,
                    Autores = new List<Autor> { autor3 },
                    Genero = "Romance"
                },
                new Libro
                {
                    Nombre = "El Extranjero",
                    ISBN = "978-0679720201",
                    Editorial = "Gallimard",
                    AnoPublicacion = 1942,
                    Precio = 11.25m,
                    Autores = new List<Autor> { autor4 },
                    Genero = "Ficción Filosófica"
                },
                 new Libro
                {
                    Nombre = "Fundamentos de Álgebra Lineal",
                    ISBN = "978-0321982384",
                    Editorial = "Pearson",
                    AnoPublicacion = 2014,
                    Precio = 45.00m,
                    Autores = new List<Autor> { autor6 },
                    Genero = "Matemáticas"
                },
                new Libro
                {
                    Nombre = "Discurso del Método",
                    ISBN = "978-0140449491",
                    Editorial = "Jan Maire",
                    AnoPublicacion = 1637,
                    Precio = 8.75m,
                    Autores = new List<Autor> { autor5 },
                    Genero = "Filosofía"
                },
                new Libro
                {
                    Nombre = "Cálculo y Álgebra",
                    ISBN = "978-1118128721",
                    Editorial = "Wiley",
                    AnoPublicacion = 2010,
                    Precio = 55.00m,
                    Autores = new List<Autor> { autor6, autor1 }, // Example with multiple authors
                    Genero = "Matemáticas"
                },
                 new Libro
                {
                    Nombre = "Emma",
                    ISBN = "978-0141439587",
                    Editorial = "John Murray",
                    AnoPublicacion = 1815,
                    Precio = 10.50m,
                    Autores = new List<Autor> { autor3 },
                    Genero = "Romance"
                }
            };

            // Instantiate Use Case
            var gestionarLibroUseCase = new GestionarLibroUseCase(libros);

            // Instantiate Service with the Use Case
            var libroService = new LibroService(gestionarLibroUseCase);

            // --- Casos de Uso ---

            Console.WriteLine("\n--- 1. Consultar todos los libros ---");
            var todosLosLibros = libroService.ConsultarTodosLosLibros();
            foreach (var libro in todosLosLibros)
            {
                Console.WriteLine($"- {libro.Nombre} (ISBN: {libro.ISBN})");
            }

            Console.WriteLine("\n--- 2. Consultar libros de género 'Ci-fi' ---");
            var librosCiFi = libroService.ConsultarLibrosPorGenero("Ci-fi");
            foreach (var libro in librosCiFi)
            {
                Console.WriteLine($"- {libro.Nombre} (Género: {libro.Genero})");
            }

            Console.WriteLine("\n--- 3. Consultar libros cuyo nombre contenga 'álgebra' ---");
            var librosAlgebra = libroService.ConsultarLibrosPorNombreContiene("álgebra");
            foreach (var libro in librosAlgebra)
            {
                Console.WriteLine($"- {libro.Nombre}");
            }

            Console.WriteLine("\n--- 4. Consultar libros escritos por autores franceses ---");
            var librosAutoresFranceses = libroService.ConsultarLibrosPorAutoresFranceses();
            foreach (var libro in librosAutoresFranceses)
            {
                Console.WriteLine($"- {libro.Nombre} (Autores: {string.Join(", ", libro.Autores.Select(a => $"{a.Nombre} ({a.Pais})"))})");
            }

            Console.WriteLine("\n--- 5. Consultar autores que hayan escrito libros de 'Romance' ---");
            var autoresRomance = libroService.ConsultarAutoresPorLibrosDeGenero("Romance");
            foreach (var autor in autoresRomance)
            {
                Console.WriteLine($"- {autor.Nombre} (País: {autor.Pais})");
            }

            Console.WriteLine("\nFinalizando aplicación.");
        }
    }
}