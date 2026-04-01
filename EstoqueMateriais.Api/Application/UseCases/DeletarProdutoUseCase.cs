using EstoqueMateriais.Api.Application.Interfaces;

namespace EstoqueMateriais.Api.Application.UseCases
{
    public class DeletarProdutoUseCase
    {
        private readonly IProdutoRepository _produtoRepository;

        public DeletarProdutoUseCase(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task ExecultarAsync(Guid id)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(id);
            if (produto == null)
                throw new Exception("Produto não encontrado.");
            await _produtoRepository.DeletarAsync(produto);
        }
    }
}
