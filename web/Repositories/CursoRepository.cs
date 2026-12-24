using Dapper;
using Escola.Banco;
using Escola.Models;

namespace Escola.Repositories;

public class CursoRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<Curso>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        var cursos = (await con.QueryAsync<Curso>("SELECT * FROM cursos ORDER BY nome")).ToList();
        var disciplinas = (await con.QueryAsync<Disciplina>("SELECT d.*, e.nome AS professor FROM disciplinas d JOIN equipe e ON e.id = d.professor_id ORDER BY d.nome")).ToLookup(d => d.CursoId);
        foreach (var c in cursos) c.Disciplinas = disciplinas[c.Id].ToList();
        return cursos;
    }

    public async Task<int> CriarAsync(CursoPedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("INSERT INTO cursos (nome, area, carga_horaria) VALUES (@Nome, @Area, @CargaHoraria); SELECT LAST_INSERT_ID();", p);
    }

    public async Task<bool> AlterarAsync(int id, CursoPedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p);
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE cursos SET nome = @Nome, area = @Area, carga_horaria = @CargaHoraria WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM cursos WHERE id = @id", new { id }) > 0;
    }

    public async Task<int> CriarDisciplinaAsync(DisciplinaPedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("INSERT INTO disciplinas (curso_id, professor_id, nome, carga_horaria, conteudo) VALUES (@CursoId, @ProfessorId, @Nome, @CargaHoraria, @Conteudo); SELECT LAST_INSERT_ID();", p);
    }

    public async Task<bool> AlterarDisciplinaAsync(int id, DisciplinaPedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p);
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE disciplinas SET curso_id = @CursoId, professor_id = @ProfessorId, nome = @Nome, carga_horaria = @CargaHoraria, conteudo = @Conteudo WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarDisciplinaAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM disciplinas WHERE id = @id", new { id }) > 0;
    }
}
