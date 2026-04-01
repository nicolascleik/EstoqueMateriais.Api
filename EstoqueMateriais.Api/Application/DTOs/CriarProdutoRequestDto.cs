namespace EstoqueMateriais.Api.Application.DTOs
{
    public class CriarProdutoRequestDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string Categoria { get; set; } = string.Empty;
    }
}
