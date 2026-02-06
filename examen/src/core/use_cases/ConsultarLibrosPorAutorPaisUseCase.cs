using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public class ConsultarLibrosPorAutorPaisUseCase
    {
        private readonly ILibroRepository _libroRepository;

        public ConsultarLibrosPorAutorPaisUseCase(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro>> ExecuteAsync(string paisAutor)
        {
            return await _libroRepository.GetLibrosByAutorPaisAsync(paisAutor);
        }
    }
}