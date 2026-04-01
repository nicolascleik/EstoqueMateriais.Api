using EstoqueMateriais.Api.Domain.Exceptions;

namespace EstoqueMateriais.Api.Domain.ValueObjects
{
    public record Sku
    {
        public string Valor { get; }

        public Sku(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("O SKU não pode ser vazio.", nameof(valor));
            if(valor.Length < 3)
                throw new DomainException("O SKU deve ter pelo menos 3 caracteres.");

            Valor = valor.ToUpper();
        }

        public static implicit operator string(Sku sku) => sku.Valor;

    }
}
