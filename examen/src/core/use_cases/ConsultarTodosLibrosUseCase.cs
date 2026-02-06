using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public class ConsultarTodosLibrosUseCase
    {
        private readonly ILibroRepository _libroRepository;

        public ConsultarTodosLibrosUseCase(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro>> ExecuteAsync()
        {
            return await _libroRepository.GetAllLibrosAsync();
        }
    }
}