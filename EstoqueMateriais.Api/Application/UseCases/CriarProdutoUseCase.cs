using EstoqueMateriais.Api.Application.DTOs;
using EstoqueMateriais.Api.Application.Interfaces;
using EstoqueMateriais.Api.Domain.Entities;
using EstoqueMateriais.Api.Domain.Exceptions;

namespace EstoqueMateriais.Api.Application.UseCases
{
    public class CriarProdutoUseCase
    {
        private readonly IProdutoRepository _produtoRepository;

        public CriarProdutoUseCase(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<ProdutoResponseDto> ExecultarAsync(CriarProdutoRequestDto request)
        {
            bool skuExiste = await _produtoRepository.ExisteSkuAsync(request.Sku);
            if (skuExiste)
            {
                throw new DomainException($"Já existe um produto registado com o SKU: {request.Sku}");
            }

            Produto produto = Produto.Criar(
                nome: request.Nome,
                sku: request.Sku,
                preco: request.Preco,
                categoria: request.Categoria
                );

            await _produtoRepository.AdicionarAsync(produto);

            return new ProdutoResponseDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Sku = produto.Sku.Valor,
                Preco = produto.Preco,
                QuantidadeEstoque = produto.QuantidadeEstoque,
                Categoria = produto.Categoria
            };
        }
    }
}
