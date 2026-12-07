using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Exceptions;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogosController(IJogoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var jogo = await service.ObterPorIdAsync(id);
        return jogo is null ? NotFound(new { erro = "Jogo não encontrado." }) : Ok(jogo);
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar([FromBody] Jogo jogo)
    {
        try
        {
            var criado = await service.CadastrarAsync(jogo);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (RegraNegocioException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] Jogo jogo)
    {
        try
        {
            var atualizado = await service.AtualizarAsync(id, jogo);
            return atualizado ? NoContent() : NotFound(new { erro = "Jogo não encontrado." });
        }
        catch (RegraNegocioException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluido = await service.ExcluirAsync(id);
        return excluido ? NoContent() : NotFound(new { erro = "Jogo não encontrado." });
    }

    [HttpGet("genero/{genero}")]
    public async Task<IActionResult> ListarPorGenero(string genero)
        => Ok(await service.ListarPorGeneroAsync(genero));

    [HttpGet("ativos")]
    public async Task<IActionResult> ListarAtivos()
        => Ok(await service.ListarAtivosAsync());
}