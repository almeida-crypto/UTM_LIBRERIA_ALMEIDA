using examen.src.core.entities;
using examen.src.core.use_cases;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace examen.src.Infrastructure.Data
{
    public class InMemoryAutorRepository : IAutorRepository
    {
        private readonly List<Autor> _autores;
        private readonly List<Libro> _librosData; // Reference to the book data to check genre

        public InMemoryAutorRepository(List<Libro> librosData)
        {
            _librosData = librosData;
            _autores = new List<Autor>
            {
                new Autor { Id = 1, Nombre = "Gabriel García Márquez", Pais = "Colombia", AnioNacimiento = 1927 },
                new Autor { Id = 2, Nombre = "J.R.R. Tolkien", Pais = "Reino Unido", AnioNacimiento = 1892 },
                new Autor { Id = 3, Nombre = "Serge Lang", Pais = "Francia", AnioNacimiento = 1927 },
                new Autor { Id = 4, Nombre = "Frank Herbert", Pais = "Estados Unidos", AnioNacimiento = 1920 },
                new Autor { Id = 5, Nombre = "William Gibson", Pais = "Estados Unidos", AnioNacimiento = 1948 },
                new Autor { Id = 6, Nombre = "Antoine de Saint-Exupéry", Pais = "Francia", AnioNacimiento = 1900 },
                new Autor { Id = 7, Nombre = "Jane Austen", Pais = "Reino Unido", AnioNacimiento = 1775 },
                new Autor { Id = 8, Nombre = "Fyodor Dostoevsky", Pais = "Rusia", AnioNacimiento = 1821 }
            };

            // Associate books with authors
            _autores[0].Libros.Add(_librosData.First(l => l.Id == 1));
            _autores[1].Libros.Add(_librosData.First(l => l.Id == 2));
            _autores[2].Libros.Add(_librosData.First(l => l.Id == 3));
            _autores[3].Libros.Add(_librosData.First(l => l.Id == 4));
            _autores[4].Libros.Add(_librosData.First(l => l.Id == 5));
            _autores[5].Libros.Add(_librosData.First(l => l.Id == 6));
            _autores[6].Libros.Add(_librosData.First(l => l.Id == 7));
            _autores[7].Libros.Add(_librosData.First(l => l.Id == 8));
        }

        public Task<IEnumerable<Autor>> GetAllAutoresAsync()
        {
            return Task.FromResult<IEnumerable<Autor>>(_autores);
        }

        public Task<IEnumerable<Autor>> GetAutoresByLibroGeneroAsync(string generoLibro)
        {
            var autoresFiltrados = _autores.Where(autor =>
                autor.Libros.Any(libro =>
                    libro.Genero.Equals(generoLibro, StringComparison.OrdinalIgnoreCase)
                )
            ).ToList();

            return Task.FromResult<IEnumerable<Autor>>(autoresFiltrados);
        }
    }
}