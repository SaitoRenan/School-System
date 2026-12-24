using Escola.Models;
using Escola.Repositories;
using Escola.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Controllers;

// GET lê, POST cria, PUT altera e DELETE apaga.
[ApiController, Route("api/alunos"), Authorize]
public class AlunosController(AlunoRepository alunos, BoletimRepository boletins) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await alunos.ListarAsync());

    [HttpPost("")]
    public async Task<IActionResult> Criar(AlunoPedido pedido)
    {
        var id = await alunos.CriarAsync(pedido);
        return Created($"/api/alunos/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, AlunoPedido pedido) =>
        await alunos.AlterarAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Aluno");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Apagar(int id) =>
        await alunos.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Aluno");

    [HttpGet("{numero}/boletim")]
    public async Task<IActionResult> Boletim(string numero) => Ok(BoletimController.ComResultado(await boletins.DoAlunoAsync(numero)));
}
