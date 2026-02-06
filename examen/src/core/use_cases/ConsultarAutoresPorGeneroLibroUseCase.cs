using examen.src.core.entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace examen.src.core.use_cases
{
    public class ConsultarAutoresPorGeneroLibroUseCase
    {
        private readonly IAutorRepository _autorRepository;

        public ConsultarAutoresPorGeneroLibroUseCase(IAutorRepository autorRepository)
        {
            _autorRepository = autorRepository;
        }

        public async Task<IEnumerable<Autor>> ExecuteAsync(string generoLibro)
        {
            return await _autorRepository.GetAutoresByLibroGeneroAsync(generoLibro);
        }
    }
}