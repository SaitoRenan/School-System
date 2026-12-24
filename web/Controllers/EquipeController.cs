using Escola.Models;
using Escola.Repositories;
using Escola.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Controllers;

// Tem CPF e salário: aqui até para ler é preciso entrar ([Authorize]).
[ApiController, Route("api/equipe"), Authorize]
public class EquipeController(EquipeRepository equipe) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await equipe.ListarAsync());

    [HttpPost("")]
    public async Task<IActionResult> Criar(EquipePedido pedido)
    {
        var id = await equipe.CriarAsync(pedido);
        return Created($"/api/equipe/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, EquipePedido pedido) =>
        await equipe.AlterarAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Pessoa");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Apagar(int id) =>
        await equipe.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Pessoa");
}
