using EstoqueMateriais.Api.Application.DTOs;
using EstoqueMateriais.Api.Application.UseCases;
using EstoqueMateriais.Api.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueMateriais.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly CriarProdutoUseCase _criarProdutoUseCase;
        private readonly ListarProdutosUseCase _listarProdutosUseCase;
        private readonly AtualizarProdutoUseCase _atualizarProdutoUseCase;
        private readonly DeletarProdutoUseCase _deletarProdutoUseCase;
        private readonly AdicionarEstoqueUseCase _adicionarEstoqueUseCase;
        private readonly RemoverEstoqueUseCase _removerEstoqueUseCase;

        public ProdutoController(
            CriarProdutoUseCase criarProdutoUseCase,
            ListarProdutosUseCase listarProdutosUseCase,
            AtualizarProdutoUseCase atualizarProdutoUseCase,
            DeletarProdutoUseCase deletarProdutoUseCase,
            AdicionarEstoqueUseCase adicionarEstoqueUseCase,
            RemoverEstoqueUseCase removerEstoqueUseCase
            )
        {
            _criarProdutoUseCase = criarProdutoUseCase;
            _listarProdutosUseCase = listarProdutosUseCase;
            _atualizarProdutoUseCase = atualizarProdutoUseCase;
            _deletarProdutoUseCase = deletarProdutoUseCase;
            _adicionarEstoqueUseCase = adicionarEstoqueUseCase;
            _removerEstoqueUseCase = removerEstoqueUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> ListarProdutos()
        {
            var response = await _listarProdutosUseCase.ExecutarAsync();
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CriarProduto([FromBody] CriarProdutoRequestDto request)
        {
            try
            {
                var response = await _criarProdutoUseCase.ExecultarAsync(request);

                return Created(string.Empty, response);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarProduto(Guid id, [FromBody] AtualizarProdutoRequestDto request)
        {
            try
            {
                await _atualizarProdutoUseCase.ExecultarAsync(id, request);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPatch("{id}/entrada")]
        public async Task<IActionResult> EntradaEstoque(Guid id, [FromBody] MovimentarEstoqueRequestDto request)
        {
            try
            {
                await _adicionarEstoqueUseCase.ExecultarAsync(id, request);
                return NoContent();
            }
            catch(Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPatch("{id}/saida")]
        public async Task<IActionResult> SaidaEstoque(Guid id, [FromBody] MovimentarEstoqueRequestDto requent)
        {
            try
            {
                await _removerEstoqueUseCase.ExecultarAsync(id, requent);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarProduto(Guid id)
        {
            try
            {
                await _deletarProdutoUseCase.ExecultarAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}
