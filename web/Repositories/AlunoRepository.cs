using Dapper;
using Escola.Banco;
using Escola.Models;

namespace Escola.Repositories;

public class AlunoRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Aluno>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        // GROUP_CONCAT junta as turmas do aluno em um texto só: "ADS-2026/1, ADS-2026/2".
        return await con.QueryAsync<Aluno>("""
            SELECT a.id, a.numero, a.nome, a.cpf, a.nascimento, a.telefone, GROUP_CONCAT(t.nome ORDER BY t.nome SEPARATOR ', ') AS turmas
            FROM alunos a
            LEFT JOIN matriculas m ON m.aluno_id = a.id
            LEFT JOIN turmas t ON t.id = m.turma_id
            GROUP BY a.id, a.numero, a.nome, a.cpf, a.nascimento, a.telefone
            ORDER BY a.nome
            """);
    }

    /// <summary>O número de matrícula usa o id, então só dá para criar depois do INSERT. A transação junta os dois passos.</summary>
    public async Task<int> CriarAsync(AlunoPedido p)
    {
        await using var con = await banco.AbrirAsync();
        await using var t = await con.BeginTransactionAsync();
        var id = await con.ExecuteScalarAsync<int>("INSERT INTO alunos (nome, cpf, nascimento, telefone) VALUES (@Nome, @Cpf, @Nascimento, @Telefone); SELECT LAST_INSERT_ID();",
            p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) }, t);
        await con.ExecuteAsync("UPDATE alunos SET numero = @numero WHERE id = @id", new { id, numero = $"{DateTime.Today.Year}{id:D6}" }, t);
        await t.CommitAsync();
        return id;
    }

    public async Task<bool> AlterarAsync(int id, AlunoPedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE alunos SET nome = @Nome, cpf = @Cpf, nascimento = @Nascimento, telefone = @Telefone WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM alunos WHERE id = @id", new { id }) > 0;
    }
}
