using EstoqueMateriais.Api.Application.DTOs;
using EstoqueMateriais.Api.Application.Interfaces;

namespace EstoqueMateriais.Api.Application.UseCases
{
    public class AdicionarEstoqueUseCase
    {
        private readonly IProdutoRepository _produtoRepository;

        public AdicionarEstoqueUseCase(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task ExecultarAsync(Guid id, MovimentarEstoqueRequestDto request)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(id);
            if (produto == null)
                throw new Exception("Produto ñão encontrad");

            produto.AdicionarEstoque(request.Quantidade);

            await _produtoRepository.AtualizarAsync(produto);
        }
    }
}
