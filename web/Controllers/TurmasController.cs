using Escola.Models;
using Escola.Repositories;
using Escola.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Controllers;

// A turma, as matrículas dela e o diário de notas.
[ApiController, Route("api/turmas"), Authorize]
public class TurmasController(TurmaRepository turmas, BoletimRepository boletins, EscolaService escola) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await turmas.ListarAsync());

    [HttpPost("")]
    public async Task<IActionResult> Criar(TurmaPedido pedido)
    {
        var id = await turmas.CriarAsync(pedido);
        return Created($"/api/turmas/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, TurmaPedido pedido) =>
        await escola.AlterarTurmaAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Turma");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Apagar(int id) =>
        await turmas.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Turma");

    [HttpPost("{id:int}/matriculas")]
    public async Task<IActionResult> Matricular(int id, MatriculaPedido pedido)
    {
        var matricula = await escola.MatricularAsync(id, pedido.AlunoId);
        return Created($"/api/turmas/{id}/matriculas/{matricula}", new { id = matricula });
    }

    [HttpDelete("{id:int}/matriculas/{matriculaId:int}")]
    public async Task<IActionResult> CancelarMatricula(int id, int matriculaId) =>
        await turmas.CancelarMatriculaAsync(id, matriculaId) ? NoContent() : throw RegraException.NaoEncontrado("Matrícula");

    [HttpGet("{id:int}/diario")]
    public async Task<IActionResult> Diario(int id) => Ok(BoletimController.ComResultado(await boletins.DiarioAsync(id)));

    [HttpPut("{id:int}/diario/{disciplinaId:int}")]
    public async Task<IActionResult> Lancar(int id, int disciplinaId, NotaPedido[] notas)
    {
        await escola.LancarAsync(id, disciplinaId, notas);
        return NoContent();
    }
}
