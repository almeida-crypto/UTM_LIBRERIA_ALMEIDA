using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public class ConsultarLibrosPorNombreUseCase
    {
        private readonly ILibroRepository _libroRepository;

        public ConsultarLibrosPorNombreUseCase(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro>> ExecuteAsync(string nombrePartial)
        {
            return await _libroRepository.GetLibrosByNombreContainingAsync(nombrePartial);
        }
    }
}