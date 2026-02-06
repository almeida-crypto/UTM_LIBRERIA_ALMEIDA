using examen.src.core.entities;
using examen.src.core.use_cases;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace examen.src.Infrastructure.Data
{
    public class InMemoryLibroRepository : ILibroRepository
    {
        private readonly List<Libro> _libros;

        public InMemoryLibroRepository()
        {
            _libros = new List<Libro>
            {
                new Libro { Id = 1, Nombre = "Cien años de soledad", ISBN = "978-0307474278", Editorial = "Literatura Random House", AnioPublicacion = 1967, Precio = 15.00m, Genero = "Realismo mágico" },
                new Libro { Id = 2, Nombre = "El Señor de los Anillos: La Comunidad del Anillo", ISBN = "978-0618053267", Editorial = "Minotauro", AnioPublicacion = 1954, Precio = 20.00m, Genero = "Fantasía" },
                new Libro { Id = 3, Nombre = "Fundamentos de Algebra Lineal", ISBN = "978-6071728169", Editorial = "Pearson", AnioPublicacion = 2012, Precio = 35.00m, Genero = "Ciencia" },
                new Libro { Id = 4, Nombre = "Dune", ISBN = "978-0441013593", Editorial = "Ace Books", AnioPublicacion = 1965, Precio = 12.50m, Genero = "Ciencia Ficción" },
                new Libro { Id = 5, Nombre = "Neuromancer", ISBN = "978-0441569595", Editorial = "Ace Books", AnioPublicacion = 1984, Precio = 11.00m, Genero = "Ciencia Ficción" },
                new Libro { Id = 6, Nombre = "El Principito", ISBN = "978-0156013915", Editorial = "Salamandra", AnioPublicacion = 1943, Precio = 8.00m, Genero = "Fábula" },
                new Libro { Id = 7, Nombre = "Orgullo y Prejuicio", ISBN = "978-0141439518", Editorial = "Penguin Classics", AnioPublicacion = 1813, Precio = 9.50m, Genero = "Romance" },
                new Libro { Id = 8, Nombre = "Crimen y Castigo", ISBN = "978-0486415871", Editorial = "Dover Publications", AnioPublicacion = 1866, Precio = 10.00m, Genero = "Novela psicológica" }
            };

            // Initialize authors and link them
            var autor1 = new Autor { Id = 1, Nombre = "Gabriel García Márquez", Pais = "Colombia", AnioNacimiento = 1927 };
            var autor2 = new Autor { Id = 2, Nombre = "J.R.R. Tolkien", Pais = "Reino Unido", AnioNacimiento = 1892 };
            var autor3 = new Autor { Id = 3, Nombre = "Serge Lang", Pais = "Francia", AnioNacimiento = 1927 };
            var autor4 = new Autor { Id = 4, Nombre = "Frank Herbert", Pais = "Estados Unidos", AnioNacimiento = 1920 };
            var autor5 = new Autor { Id = 5, Nombre = "William Gibson", Pais = "Estados Unidos", AnioNacimiento = 1948 };
            var autor6 = new Autor { Id = 6, Nombre = "Antoine de Saint-Exupéry", Pais = "Francia", AnioNacimiento = 1900 };
            var autor7 = new Autor { Id = 7, Nombre = "Jane Austen", Pais = "Reino Unido", AnioNacimiento = 1775 };
            var autor8 = new Autor { Id = 8, Nombre = "Fyodor Dostoevsky", Pais = "Rusia", AnioNacimiento = 1821 };

            _libros[0].Autores.Add(autor1); // Cien años de soledad
            _libros[1].Autores.Add(autor2); // El Señor de los Anillos
            _libros[2].Autores.Add(autor3); // Fundamentos de Álgebra Lineal
            _libros[3].Autores.Add(autor4); // Dune
            _libros[4].Autores.Add(autor5); // Neuromancer
            _libros[5].Autores.Add(autor6); // El Principito
            _libros[6].Autores.Add(autor7); // Orgullo y Prejuicio
            _libros[7].Autores.Add(autor8); // Crimen y Castigo
        }

        public Task<IEnumerable<Libro>> GetAllLibrosAsync()
        {
            return Task.FromResult<IEnumerable<Libro>>(_libros);
        }

        public Task<IEnumerable<Libro>> GetLibrosByGeneroAsync(string genero)
        {
            return Task.FromResult<IEnumerable<Libro>>(_libros.Where(l => l.Genero.Equals(genero, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<IEnumerable<Libro>> GetLibrosByNombreContainingAsync(string nombrePartial)
        {
            return Task.FromResult<IEnumerable<Libro>>(_libros.Where(l => l.Nombre.Contains(nombrePartial, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<IEnumerable<Libro>> GetLibrosByAutorPaisAsync(string paisAutor)
        {
            return Task.FromResult<IEnumerable<Libro>>(_libros.Where(l => l.Autores.Any(a => a.Pais.Equals(paisAutor, StringComparison.OrdinalIgnoreCase))));
        }
    }
}