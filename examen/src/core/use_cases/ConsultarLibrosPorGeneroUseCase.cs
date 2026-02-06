using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public class ConsultarLibrosPorGeneroUseCase
    {
        private readonly ILibroRepository _libroRepository;

        public ConsultarLibrosPorGeneroUseCase(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro>> ExecuteAsync(string genero)
        {
            return await _libroRepository.GetLibrosByGeneroAsync(genero);
        }
    }
}