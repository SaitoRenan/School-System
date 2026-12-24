using Escola.Models;
using Escola.Repositories;
using Escola.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Escola.Controllers;

// O aluno vê o próprio boletim sem ter conta: precisa do número de matrícula e da data de nascimento.
// O limite de tentativas impede que alguém fique chutando a data.
[ApiController, Route("api/boletim")]
public class BoletimController(BoletimRepository boletins) : ControllerBase
{
    [HttpPost, EnableRateLimiting("entrar")]
    public async Task<IActionResult> Ver(BoletimPedido pedido)
    {
        var numero = pedido.Numero.Trim();
        // A mesma resposta para número errado e data errada, para não revelar quais números existem.
        if (!await boletins.ExisteAsync(numero, pedido.Nascimento)) throw new RegraException("Não achei esse aluno. Confira o número e a data.", 404);
        return Ok(ComResultado(await boletins.DoAlunoAsync(numero)));
    }

    public static List<Lancamento> ComResultado(IEnumerable<Lancamento> lista)
    {
        var pronta = lista.ToList();
        foreach (var l in pronta) l.Resultado = EscolaService.Calcular(l.Nota1, l.Nota2, l.Exame, l.Faltas, l.CargaHoraria);
        return pronta;
    }
}
