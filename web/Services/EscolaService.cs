using System.Data;
using Dapper;
using Escola.Banco;
using Escola.Models;

namespace Escola.Services;

/// <summary>As regras da escola. Os números ficam aqui em cima, então mudar uma regra é mudar uma linha.</summary>
public class EscolaService(BancoDeDados banco)
{
    public const decimal MediaParaPassar = 7;
    public const decimal MediaParaExame = 4;   // de 4,0 a 6,9 faz exame
    public const decimal FinalComExame = 5;    // (média + exame) ÷ 2
    public const int PresencaMinima = 75;      // em %

    /// <summary>Recebe as notas e diz a situação. Não usa banco, por isso é fácil de testar.</summary>
    public static Resultado Calcular(decimal? nota1, decimal? nota2, decimal? exame, int faltas, int cargaHoraria)
    {
        var presenca = (int)Math.Floor(100m * (cargaHoraria - Math.Min(faltas, cargaHoraria)) / cargaHoraria);
        if (presenca < PresencaMinima) return new Resultado(MediaDe(nota1, nota2), null, presenca, "Reprovado por falta");
        if (MediaDe(nota1, nota2) is not { } media) return new Resultado(null, null, presenca, "Cursando");
        if (media >= MediaParaPassar) return new Resultado(media, media, presenca, "Aprovado");
        if (media < MediaParaExame) return new Resultado(media, media, presenca, "Reprovado");
        if (exame is null) return new Resultado(media, null, presenca, "Em exame");

        var final = Arredondar((media + exame.Value) / 2);
        return new Resultado(media, final, presenca, final >= FinalComExame ? "Aprovado no exame" : "Reprovado no exame");
    }

    private static decimal? MediaDe(decimal? a, decimal? b) => a is null || b is null ? null : Arredondar((a.Value + b.Value) / 2);

    // Uma casa, e 6,95 vira 7,0. O padrão do C# arredondaria para o número par mais perto.
    private static decimal Arredondar(decimal n) => Math.Round(n, 1, MidpointRounding.AwayFromZero);

    public async Task<int> MatricularAsync(int turmaId, int alunoId)
    {
        await using var con = await banco.AbrirAsync();
        await using var t = await con.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        // FOR UPDATE segura a turma: na última vaga, a segunda matrícula espera a primeira terminar e só então conta.
        var vagas = await con.QuerySingleOrDefaultAsync<int?>("SELECT vagas FROM turmas WHERE id = @turmaId FOR UPDATE", new { turmaId }, t) ?? throw RegraException.NaoEncontrado("Turma");
        if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM matriculas WHERE turma_id = @turmaId AND aluno_id = @alunoId", new { turmaId, alunoId }, t) > 0)
            throw new RegraException("Este aluno já está na turma.");
        if (await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM matriculas WHERE turma_id = @turmaId", new { turmaId }, t) >= vagas)
            throw new RegraException("A turma está cheia.");

        var id = await con.ExecuteScalarAsync<int>("INSERT INTO matriculas (aluno_id, turma_id, data) VALUES (@alunoId, @turmaId, @hoje); SELECT LAST_INSERT_ID();",
            new { alunoId, turmaId, hoje = DateOnly.FromDateTime(DateTime.Today) }, t);
        await t.CommitAsync();
        return id;
    }

    public async Task<bool> AlterarTurmaAsync(int id, TurmaPedido p)
    {
        await using var con = await banco.AbrirAsync();
        await using var t = await con.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        var antes = await con.QuerySingleOrDefaultAsync<Turma>("SELECT * FROM turmas WHERE id = @id FOR UPDATE", new { id }, t);
        if (antes is null) return false;
        var alunos = await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM matriculas WHERE turma_id = @id", new { id }, t);
        if (p.Vagas < alunos) throw new RegraException($"A turma já tem {alunos} alunos.");
        if (p.CursoId != antes.CursoId && alunos > 0) throw new RegraException("A turma já tem alunos, então não dá para trocar o curso.");
        var dados = new DynamicParameters(p);
        dados.Add("id", id);
        await con.ExecuteAsync("UPDATE turmas SET curso_id = @CursoId, nome = @Nome, serie = @Serie, vagas = @Vagas WHERE id = @id", dados, t);
        await t.CommitAsync();
        return true;
    }

    /// <summary>Grava o diário inteiro de uma disciplina: ou todas as notas entram, ou nenhuma.</summary>
    public async Task LancarAsync(int turmaId, int disciplinaId, NotaPedido[] notas)
    {
        await using var con = await banco.AbrirAsync();
        await using var t = await con.BeginTransactionAsync();
        var carga = await con.QuerySingleOrDefaultAsync<int?>("SELECT d.carga_horaria FROM disciplinas d JOIN turmas t ON t.curso_id = d.curso_id WHERE d.id = @disciplinaId AND t.id = @turmaId",
            new { turmaId, disciplinaId }, t) ?? throw RegraException.NaoEncontrado("Disciplina");
        var alunos = (await con.QueryAsync<(int Id, string Nome)>("SELECT m.id, a.nome FROM matriculas m JOIN alunos a ON a.id = m.aluno_id WHERE m.turma_id = @turmaId", new { turmaId }, t)).ToDictionary(a => a.Id, a => a.Nome);

        foreach (var n in notas)
        {
            if (!alunos.TryGetValue(n.MatriculaId, out var nome)) throw RegraException.NaoEncontrado("Matrícula");
            if (n.Faltas > carga) throw new RegraException($"{nome}: a disciplina só tem {carga} horas.", 400);
            // Com exame lançado, a situação precisa ser uma das duas que usam o exame.
            if (n.Exame != null && Calcular(n.Nota1, n.Nota2, n.Exame, n.Faltas, carga).Situacao is not ("Aprovado no exame" or "Reprovado no exame"))
                throw new RegraException($"{nome} não está em exame. Só faz exame quem tem média de 4,0 a 6,9.", 400);

            await con.ExecuteAsync("""
                INSERT INTO notas (matricula_id, disciplina_id, nota1, nota2, exame, faltas) VALUES (@MatriculaId, @disciplinaId, @Nota1, @Nota2, @Exame, @Faltas)
                ON DUPLICATE KEY UPDATE nota1 = @Nota1, nota2 = @Nota2, exame = @Exame, faltas = @Faltas
                """, new { n.MatriculaId, disciplinaId, n.Nota1, n.Nota2, n.Exame, n.Faltas }, t);
        }
        await t.CommitAsync();
    }
}
