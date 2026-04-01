using EstoqueMateriais.Api.Domain.Entities;

namespace EstoqueMateriais.Api.Application.Interfaces
{
    public interface IProdutoRepository
    {
        Task AdicionarAsync(Produto produto);
        Task<bool> ExisteSkuAsync(string sku);
        Task<IEnumerable<Produto>> ObterTodosAsync();
        Task<Produto?> ObterPorIdAsync(Guid id);
        Task AtualizarAsync(Produto produto);
        Task DeletarAsync(Produto produto);
    }
}
