using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public interface ILibroRepository
    {
        Task<IEnumerable<Libro>> GetAllLibrosAsync();
        Task<IEnumerable<Libro>> GetLibrosByGeneroAsync(string genero);
        Task<IEnumerable<Libro>> GetLibrosByNombreContainingAsync(string nombrePartial);
        Task<IEnumerable<Libro>> GetLibrosByAutorPaisAsync(string paisAutor);
    }
}