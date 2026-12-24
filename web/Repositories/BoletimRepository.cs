using Dapper;
using Escola.Banco;
using Escola.Models;

namespace Escola.Repositories;

public class BoletimRepository(BancoDeDados banco)
{
    // Junta tudo: cada matrícula com cada disciplina do curso. LEFT JOIN em notas, porque a nota pode não existir ainda.
    private const string Consulta = """
        SELECT m.id AS matricula_id, d.id AS disciplina_id, a.numero, a.nome AS aluno, t.nome AS turma, t.serie, c.nome AS curso,
               d.nome AS disciplina, e.nome AS professor, d.carga_horaria, n.nota1, n.nota2, n.exame, COALESCE(n.faltas, 0) AS faltas
        FROM matriculas m
        JOIN alunos a ON a.id = m.aluno_id
        JOIN turmas t ON t.id = m.turma_id
        JOIN cursos c ON c.id = t.curso_id
        JOIN disciplinas d ON d.curso_id = c.id
        JOIN equipe e ON e.id = d.professor_id
        LEFT JOIN notas n ON n.matricula_id = m.id AND n.disciplina_id = d.id
        """;

    public async Task<IEnumerable<Lancamento>> DiarioAsync(int turmaId)
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Lancamento>(Consulta + " WHERE t.id = @turmaId ORDER BY d.nome, a.nome", new { turmaId });
    }

    /// <summary>No boletim só aparece disciplina que já tem alguma nota ou falta lançada na turma.</summary>
    public async Task<IEnumerable<Lancamento>> DoAlunoAsync(string numero)
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<Lancamento>(Consulta + """
             WHERE a.numero = @numero
               AND EXISTS (SELECT 1 FROM notas x JOIN matriculas y ON y.id = x.matricula_id WHERE y.turma_id = t.id AND x.disciplina_id = d.id)
             ORDER BY t.nome, d.nome
            """, new { numero });
    }

    public async Task<bool> ExisteAsync(string numero, DateOnly nascimento)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM alunos WHERE numero = @numero AND nascimento = @nascimento", new { numero, nascimento }) > 0;
    }
}
