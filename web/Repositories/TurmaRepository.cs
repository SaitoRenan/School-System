using Dapper;
using Escola.Banco;
using Escola.Models;

namespace Escola.Repositories;

public class TurmaRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Turma>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Turma>("""
            SELECT t.*, c.nome AS curso, (SELECT COUNT(*) FROM matriculas m WHERE m.turma_id = t.id) AS alunos
            FROM turmas t JOIN cursos c ON c.id = t.curso_id ORDER BY t.nome
            """);
    }

    public async Task<int> CriarAsync(TurmaPedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("INSERT INTO turmas (curso_id, nome, serie, vagas) VALUES (@CursoId, @Nome, @Serie, @Vagas); SELECT LAST_INSERT_ID();", p);
    }

    public async Task<bool> AlterarAsync(int id, TurmaPedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p);
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE turmas SET curso_id = @CursoId, nome = @Nome, serie = @Serie, vagas = @Vagas WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM turmas WHERE id = @id", new { id }) > 0;
    }

    public async Task<bool> CancelarMatriculaAsync(int turmaId, int matriculaId)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM matriculas WHERE id = @matriculaId AND turma_id = @turmaId", new { turmaId, matriculaId }) > 0;
    }
}
