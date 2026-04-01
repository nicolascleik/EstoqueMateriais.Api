using EstoqueMateriais.Api.Application.DTOs;
using EstoqueMateriais.Api.Application.Interfaces;

namespace EstoqueMateriais.Api.Application.UseCases
{
    public class AtualizarProdutoUseCase
    {
        private readonly IProdutoRepository _produtoRepository;

        public AtualizarProdutoUseCase(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task ExecultarAsync(Guid id, AtualizarProdutoRequestDto request)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(id);

            if (produto == null)
                throw new Exception("Produto não encontrado.");

            produto.AtualizarDados(request.Nome, request.preco, request.Categoria);
            await _produtoRepository.AtualizarAsync(produto);
        }
    }
}
