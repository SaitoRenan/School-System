using Escola.Models;
using Escola.Repositories;
using Escola.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Controllers;

// O curso e as disciplinas dele ficam juntos, porque a tela mostra os dois juntos.
[ApiController, Route("api/cursos"), Authorize]
public class CursosController(CursoRepository cursos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await cursos.ListarAsync());

    [HttpPost("")]
    public async Task<IActionResult> Criar(CursoPedido pedido)
    {
        var id = await cursos.CriarAsync(pedido);
        return Created($"/api/cursos/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Alterar(int id, CursoPedido pedido) =>
        await cursos.AlterarAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Curso");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Apagar(int id) =>
        await cursos.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Curso");

    [HttpPost("disciplinas")]
    public async Task<IActionResult> CriarDisciplina(DisciplinaPedido pedido)
    {
        var id = await cursos.CriarDisciplinaAsync(pedido);
        return Created($"/api/cursos/disciplinas/{id}", new { id });
    }

    [HttpPut("disciplinas/{id:int}")]
    public async Task<IActionResult> AlterarDisciplina(int id, DisciplinaPedido pedido) =>
        await cursos.AlterarDisciplinaAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Disciplina");

    [HttpDelete("disciplinas/{id:int}")]
    public async Task<IActionResult> ApagarDisciplina(int id) =>
        await cursos.ApagarDisciplinaAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Disciplina");
}
