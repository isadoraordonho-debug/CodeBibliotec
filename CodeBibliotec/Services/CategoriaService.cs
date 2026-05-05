using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using CodeBibliotec.Repositories; 
using CodeBibliotec.ViewModels;

namespace CodeBibliotec.Services
{
    public class CategoriaService : ICategoriaService
    {

        private readonly ICategoriaRepository _categoriaRepository;



        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel)
        {
            var categorium = new Categorium
            {
                Nome = categoriaViewModel.Nome,
           
            };

            var result = await _categoriaRepository.CadastrarCategoriaAsync(categorium);
            return MapToCategoriaResponseDto(result);
        }

        public async Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync()
        {
            var categoria = await _categoriaRepository.ObterTodasCategoriasAsync();

            return categoria.Select(MapToCategoriaResponseDto).ToList();
        }


        private CategoriaResponseDto MapToCategoriaResponseDto(CategoriaViewModel categoriaViewModel)
        {
            if (categoriaViewModel == null)
            {
                return null;
            }

            return new CategoriaResponseDto
            {
                Nome = categoriaViewModel.Nome,
            };
        }




    }
}




                                                

