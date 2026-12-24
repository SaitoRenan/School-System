using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Escola.Testes;

public class ApiTests : ProgramaDeTeste
{
    private static readonly string[] Cpfs = ["529.982.247-25", "111.444.777-35", "123.456.789-09"];

    private Task<int> Aluno(int n = 0) => Criar("alunos", new { nome = "Aluno " + n, cpf = Cpfs[n], nascimento = "2005-01-01", telefone = "(69) 90000-0000" });

    private async Task<(int Turma, int Disciplina)> Escola(int vagas = 30)
    {
        var professor = await Criar("equipe", new { nome = "Carlos", cpf = Cpfs[2], cargo = "Professor", formacao = "Computação", telefone = "(69) 90000-0001", salario = 5000 });
        var curso = await Criar("cursos", new { nome = "ADS", area = "Tecnologia", cargaHoraria = 2400 });
        var disciplina = await Criar("cursos/disciplinas", new { cursoId = curso, professorId = professor, nome = "Banco de Dados", cargaHoraria = 60, conteudo = "SQL" });
        return (await Criar("turmas", new { cursoId = curso, nome = "ADS-1", serie = "1º Período", vagas }), disciplina);
    }

    private Task<HttpResponseMessage> Lancar(int turma, int disciplina, params object[] notas) => Admin.PutAsJsonAsync($"/api/turmas/{turma}/diario/{disciplina}", notas);

    [Fact]
    public async Task Da_matricula_ao_boletim()
    {
        var (turma, disciplina) = await Escola();
        var aluno = await Aluno();
        var matricula = await Criar($"turmas/{turma}/matriculas", new { alunoId = aluno });
        Assert.Equal("Cursando", (await Ler($"turmas/{turma}/diario"))[0].GetProperty("resultado").GetProperty("situacao").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await Lancar(turma, disciplina, new { matriculaId = matricula, nota1 = 6.0, nota2 = 6.0, exame = (double?)null, faltas = 4 })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Lancar(turma, disciplina, new { matriculaId = matricula, nota1 = 6.0, nota2 = 6.0, exame = 8.0, faltas = 4 })).StatusCode);

        var numero = (await Ler("alunos"))[0].GetProperty("numero").GetString();
        var r = await Visitante.PostAsJsonAsync("/api/boletim", new { numero, nascimento = "2005-01-01" });
        var linha = (await r.Content.ReadFromJsonAsync<JsonElement>())[0];
        Assert.Equal("Aprovado no exame", linha.GetProperty("resultado").GetProperty("situacao").GetString());
        Assert.Equal(7, linha.GetProperty("resultado").GetProperty("final").GetDecimal());

        // Com nota lançada, a matrícula não some.
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.DeleteAsync($"/api/turmas/{turma}/matriculas/{matricula}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await Admin.DeleteAsync($"/api/alunos/{aluno}")).StatusCode);
    }

    [Fact]
    public async Task Diario_grava_tudo_ou_nada()
    {
        var (turma, disciplina) = await Escola();
        var (a, b) = (await Criar($"turmas/{turma}/matriculas", new { alunoId = await Aluno(0) }), await Criar($"turmas/{turma}/matriculas", new { alunoId = await Aluno(1) }));

        // A segunda linha está errada (exame de quem já passou), então a primeira também não entra.
        var r = await Lancar(turma, disciplina, new { matriculaId = a, nota1 = 8, nota2 = 8, faltas = 0 }, new { matriculaId = b, nota1 = 9, nota2 = 9, exame = 5, faltas = 0 });
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("não está em exame", await r.Content.ReadFromJsonAsync<JsonElement>() is var e ? e.GetProperty("erro").GetString() : "");
        Assert.All((await Ler($"turmas/{turma}/diario")).EnumerateArray(), l => Assert.Equal(JsonValueKind.Null, l.GetProperty("nota1").ValueKind));

        Assert.Equal(HttpStatusCode.BadRequest, (await Lancar(turma, disciplina, new { matriculaId = a, nota1 = 11, nota2 = 8, faltas = 0 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Lancar(turma, disciplina, new { matriculaId = a, faltas = 61 })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Lancar(turma, disciplina, new { matriculaId = 9999, nota1 = 8, nota2 = 8, faltas = 0 })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Lancar(turma, 9999, new { matriculaId = a, nota1 = 8, nota2 = 8, faltas = 0 })).StatusCode);
    }

    [Fact]
    public async Task Ultima_vaga_e_de_um_so()
    {
        var (turma, _) = await Escola(vagas: 1);
        int[] alunos = [await Aluno(0), await Aluno(1)];
        var respostas = await Task.WhenAll(Enumerable.Range(0, 6).Select(i => Admin.PostAsJsonAsync($"/api/turmas/{turma}/matriculas", new { alunoId = alunos[i % 2] })));
        Assert.Single(respostas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(1, (await Ler("turmas"))[0].GetProperty("alunos").GetInt32());
    }

    [Fact]
    public async Task Cadastros_conferem_os_dados()
    {
        var (turma, _) = await Escola();
        var aluno = await Aluno();
        await Criar($"turmas/{turma}/matriculas", new { alunoId = aluno });
        Assert.Contains("já está na turma", await Recusa($"turmas/{turma}/matriculas", new { alunoId = aluno }));
        Assert.Equal("Confira o CPF.", await Recusa("alunos", new { nome = "Zé", cpf = "123", nascimento = "2005-01-01", telefone = "1" }, HttpStatusCode.BadRequest));
        Assert.Contains("Já existe", await Recusa("alunos", new { nome = "Zé", cpf = Cpfs[0], nascimento = "2005-01-01", telefone = "1" }));
        Assert.Contains("cargo", await Recusa("equipe", new { nome = "Zé", cpf = Cpfs[1], cargo = "Rei", formacao = "x", telefone = "1", salario = 1 }, HttpStatusCode.BadRequest));
        Assert.Contains("opção da lista", await Recusa("turmas", new { cursoId = 9999, nome = "X", serie = "1", vagas = 10 }, HttpStatusCode.BadRequest));

        // Texto com aspas e SQL é só texto.
        const string nome = "Robert'); DROP TABLE alunos;--";
        await Criar("alunos", new { nome, cpf = Cpfs[1], nascimento = "2005-01-01", telefone = "1" });
        Assert.Contains((await Ler("alunos")).EnumerateArray(), a => a.GetProperty("nome").GetString() == nome);
    }

    [Fact]
    public async Task Boletim_so_abre_com_o_numero_e_a_data_certos()
    {
        await Aluno();
        var numero = (await Ler("alunos"))[0].GetProperty("numero").GetString();
        var dataErrada = await Visitante.PostAsJsonAsync("/api/boletim", new { numero, nascimento = "2005-01-02" });
        var numeroErrado = await Visitante.PostAsJsonAsync("/api/boletim", new { numero = "1", nascimento = "2005-01-01" });
        Assert.Equal(HttpStatusCode.NotFound, dataErrada.StatusCode);
        Assert.Equal(await dataErrada.Content.ReadAsStringAsync(), await numeroErrado.Content.ReadAsStringAsync());

        foreach (var privado in new[] { "alunos", "equipe", "cursos", "turmas", $"alunos/{numero}/boletim" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await Visitante.GetAsync("/api/" + privado)).StatusCode);

        // Ficar chutando a data trava depois de algumas tentativas.
        var chutes = new List<HttpStatusCode>();
        for (var i = 0; i < 12; i++) chutes.Add((await Visitante.PostAsJsonAsync("/api/boletim", new { numero, nascimento = "1999-01-01" })).StatusCode);
        Assert.Contains(HttpStatusCode.TooManyRequests, chutes);
    }
}

public class DadosDeExemploTests() : ProgramaDeTeste(exemplo: true)
{
    [Fact]
    public async Task Os_dados_da_versao_de_console_vieram_para_o_banco()
    {
        Assert.Equal(10, (await Ler("alunos")).GetArrayLength());
        var ana = (await Ler("alunos/2024001234/boletim")).EnumerateArray().ToList();
        Assert.All(ana, l => Assert.Equal(("Ana Souza", "ADS-2026/1"), (l.GetProperty("aluno").GetString(), l.GetProperty("turma").GetString())));
        Assert.Equal(3, ana.Count); // a disciplina do outro período não aparece

        string Situacao(JsonElement b, string d) => b.EnumerateArray().Single(l => l.GetProperty("disciplina").GetString() == d).GetProperty("resultado").GetProperty("situacao").GetString()!;
        Assert.Equal("Aprovado no exame", Situacao(await Ler("alunos/2024005678/boletim"), "Programação Orientada a Objetos"));
        Assert.Equal("Reprovado por falta", Situacao(await Ler("alunos/2024002204/boletim"), "Programação Orientada a Objetos"));
        Assert.Equal("Em exame", Situacao(await Ler("alunos/2024002201/boletim"), "Banco de Dados"));
    }
}
