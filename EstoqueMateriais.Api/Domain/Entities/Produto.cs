using EstoqueMateriais.Api.Domain.Exceptions;
using EstoqueMateriais.Api.Domain.ValueObjects;

namespace EstoqueMateriais.Api.Domain.Entities
{
    public class Produto
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public Sku Sku { get; private set; }
        public decimal Preco { get; private set; }
        public int QuantidadeEstoque { get; private set; }
        public string Categoria { get; private set; }

        protected Produto () { }

        private Produto(string nome, Sku sku, decimal preco, string categoria) {
            Id = Guid.NewGuid();
            Nome = nome;
            Sku = sku;
            Preco = preco;
            QuantidadeEstoque = 0;
            Categoria = categoria;
        }

        public static Produto Criar(string nome, string sku, decimal preco, string categoria)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new DomainException("O nome do material é obrigatorio");
            if (preco < 0)
                throw new DomainException("O preço do material não pode ser negativo");

            return new Produto(nome, new Sku(sku), preco, categoria);
        }

        public void AdicionarEstoque(int quantidade)
        {
            if(quantidade <= 0)
                throw new DomainException("A quantidade de entrada deve ser maior que zero.");

            QuantidadeEstoque += quantidade;
        }

        public void RemoverEstoque(int quantidade)
        {
            if(quantidade <= 0)
                throw new DomainException("A quantidade de entrada deve ser maior que zero.");
            if (QuantidadeEstoque - quantidade < 0)
                throw new DomainException($"Estoque insuficiente! Você tentou remover {quantidade}, mas só temos {QuantidadeEstoque} de {Nome}.");

            QuantidadeEstoque -= quantidade;
        }

        public void AtualizarDados(string nome, decimal preco, string categoria) {
            if (string.IsNullOrWhiteSpace(nome))
                throw new DomainException("O nome do material é obrigatório.");
            if (preco < 0)
                throw new DomainException("O preço do material não pode ser negativo.");

            Nome = nome;
            Preco = preco;
            Categoria = categoria;
        }

    }
}
