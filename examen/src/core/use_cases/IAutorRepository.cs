using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public interface IAutorRepository
    {
        Task<IEnumerable<Autor>> GetAllAutoresAsync();
        Task<IEnumerable<Autor>> GetAutoresByLibroGeneroAsync(string generoLibro);
    }
}