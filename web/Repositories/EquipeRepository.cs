using Dapper;
using Escola.Banco;
using Escola.Models;

namespace Escola.Repositories;

public class EquipeRepository(BancoDeDados banco)
{
    public async Task<IEnumerable<PessoaDaEquipe>> ListarAsync()
    {
        await using var con = await banco.AbrirAsync();
        return await con.QueryAsync<PessoaDaEquipe>("SELECT * FROM equipe ORDER BY nome");
    }

    public async Task<int> CriarAsync(EquipePedido p)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteScalarAsync<int>("INSERT INTO equipe (nome, cpf, cargo, formacao, telefone, salario) VALUES (@Nome, @Cpf, @Cargo, @Formacao, @Telefone, @Salario); SELECT LAST_INSERT_ID();", p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
    }

    public async Task<bool> AlterarAsync(int id, EquipePedido p)
    {
        await using var con = await banco.AbrirAsync();
        var dados = new DynamicParameters(p with { Cpf = CpfAttribute.SoNumeros(p.Cpf) });
        dados.Add("id", id);
        return await con.ExecuteAsync("UPDATE equipe SET nome = @Nome, cpf = @Cpf, cargo = @Cargo, formacao = @Formacao, telefone = @Telefone, salario = @Salario WHERE id = @id", dados) > 0;
    }

    public async Task<bool> ApagarAsync(int id)
    {
        await using var con = await banco.AbrirAsync();
        return await con.ExecuteAsync("DELETE FROM equipe WHERE id = @id", new { id }) > 0;
    }
}
