using EstoqueMateriais.Api.Application.DTOs;
using EstoqueMateriais.Api.Application.Interfaces;

namespace EstoqueMateriais.Api.Application.UseCases
{
    public class ListarProdutosUseCase
    {
        private readonly IProdutoRepository _produtoRepository;

        public ListarProdutosUseCase(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<IEnumerable<ProdutoResponseDto>> ExecutarAsync()
        {
            var produtos = await _produtoRepository.ObterTodosAsync();
            return produtos.Select(p => new ProdutoResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Sku = p.Sku,
                Preco = p.Preco,
                QuantidadeEstoque = p.QuantidadeEstoque,
                Categoria = p.Categoria
            });
        }
    }
}
