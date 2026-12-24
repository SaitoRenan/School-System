namespace Escola.Models;

public class PessoaDaEquipe
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Cargo { get; set; } = ""; // Professor ou Diretor
    public string Formacao { get; set; } = "";
    public string Telefone { get; set; } = "";
    public decimal Salario { get; set; }
}

public class Aluno
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public DateOnly Nascimento { get; set; }
    public string Telefone { get; set; } = "";
    public string? Turmas { get; set; }
}

public class Curso
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Area { get; set; } = "";
    public int CargaHoraria { get; set; }
    public List<Disciplina> Disciplinas { get; set; } = [];
}

public class Disciplina
{
    public int Id { get; set; }
    public int CursoId { get; set; }
    public int ProfessorId { get; set; }
    public string Professor { get; set; } = "";
    public string Nome { get; set; } = "";
    public int CargaHoraria { get; set; }
    public string Conteudo { get; set; } = "";
}

public class Turma
{
    public int Id { get; set; }
    public int CursoId { get; set; }
    public string Curso { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Serie { get; set; } = "";
    public int Vagas { get; set; }
    public int Alunos { get; set; }
}

/// <summary>Um aluno em uma disciplina: serve para o diário do professor e para o boletim do aluno.</summary>
public class Lancamento
{
    public int MatriculaId { get; set; }
    public int DisciplinaId { get; set; }
    public string Numero { get; set; } = "";
    public string Aluno { get; set; } = "";
    public string Turma { get; set; } = "";
    public string Serie { get; set; } = "";
    public string Curso { get; set; } = "";
    public string Disciplina { get; set; } = "";
    public string Professor { get; set; } = "";
    public int CargaHoraria { get; set; }
    public decimal? Nota1 { get; set; }
    public decimal? Nota2 { get; set; }
    public decimal? Exame { get; set; }
    public int Faltas { get; set; }
    public Resultado? Resultado { get; set; } // calculado, não vem do banco
}

public record Resultado(decimal? Media, decimal? Final, int Presenca, string Situacao);

public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string SenhaHash { get; set; } = "";
}
