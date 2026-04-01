using EstoqueMateriais.Api.Application.DTOs;
using EstoqueMateriais.Api.Application.Interfaces;

namespace EstoqueMateriais.Api.Application.UseCases
{
    public class RemoverEstoqueUseCase
    {
        private IProdutoRepository _produtoRepository;

        public RemoverEstoqueUseCase(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task ExecultarAsync(Guid id, MovimentarEstoqueRequestDto request)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(id);
            if (produto == null)
                throw new Exception("Produto não econtrado");

            produto.RemoverEstoque(request.Quantidade);

            await _produtoRepository.AtualizarAsync(produto);
        }
    }
}
