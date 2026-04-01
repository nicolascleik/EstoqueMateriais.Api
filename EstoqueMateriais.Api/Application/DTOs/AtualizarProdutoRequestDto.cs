namespace EstoqueMateriais.Api.Application.DTOs
{
    public class AtualizarProdutoRequestDto
    {
        public string Nome { get; set; } = string.Empty;
        public decimal preco { get; set; }
        public string Categoria { get; set; } = string.Empty;
    }
}
