using Escola.Models;
using Escola.Services;

namespace Escola.Testes;

/// <summary>Testes só das regras. Não precisam de banco. Vazio (null) é nota que ainda não existe.</summary>
public class EscolaServiceTests
{
    [Theory]
    [InlineData(null, null, null, 0, "Cursando", null)]
    [InlineData(8.0, null, null, 0, "Cursando", null)]
    [InlineData(7.0, 7.0, null, 0, "Aprovado", 7.0)]
    [InlineData(7.0, 6.9, null, 0, "Aprovado", 7.0)]           // 6,95 arredonda para 7,0
    [InlineData(6.9, 6.9, null, 0, "Em exame", 6.9)]
    [InlineData(4.0, 4.0, null, 0, "Em exame", 4.0)]
    [InlineData(0.0, 7.8, null, 0, "Reprovado", 3.9)]           // zero é nota
    [InlineData(6.0, 6.0, 4.0, 0, "Aprovado no exame", 6.0)]    // (6 + 4) ÷ 2 = 5
    [InlineData(6.0, 6.0, 3.8, 0, "Reprovado no exame", 6.0)]   // 4,9
    [InlineData(10.0, 10.0, null, 20, "Aprovado", 10.0)]        // 20 faltas em 80 horas: 75% de presença
    [InlineData(10.0, 10.0, null, 21, "Reprovado por falta", 10.0)]
    [InlineData(null, null, null, 80, "Reprovado por falta", null)]
    public void Situacao(double? n1, double? n2, double? exame, int faltas, string situacao, double? media)
    {
        var r = EscolaService.Calcular((decimal?)n1, (decimal?)n2, (decimal?)exame, faltas, 80);
        Assert.Equal(situacao, r.Situacao);
        Assert.Equal((decimal?)media, r.Media);
    }

    [Theory]
    [InlineData("529.982.247-25", true)]
    [InlineData("529.982.247-26", false)]
    [InlineData("111.111.111-11", false)]
    public void Confere_o_cpf(string cpf, bool certo) => Assert.Equal(certo, CpfAttribute.Certo(cpf));
}
