using System.ComponentModel.DataAnnotations;

namespace Escola.Models;

// O que a tela manda para a API. As regras em [ ] são conferidas antes de o Controller rodar.

public record EquipePedido(
    [Required(ErrorMessage = "Escreva o nome."), StringLength(80, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva o CPF."), Cpf] string Cpf,
    [Required(ErrorMessage = "Escolha o cargo."), AllowedValues("Professor", "Diretor", ErrorMessage = "Escolha um cargo da lista.")] string Cargo,
    [Required(ErrorMessage = "Escreva a formação."), StringLength(100, ErrorMessage = "Formação longa demais.")] string Formacao,
    [Required(ErrorMessage = "Escreva o telefone."), StringLength(20, ErrorMessage = "Telefone longo demais.")] string Telefone,
    [Range(0, 1_000_000, ErrorMessage = "Confira o salário.")] decimal Salario);

public record AlunoPedido(
    [Required(ErrorMessage = "Escreva o nome."), StringLength(80, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva o CPF."), Cpf] string Cpf,
    DateOnly Nascimento,
    [Required(ErrorMessage = "Escreva o telefone."), StringLength(20, ErrorMessage = "Telefone longo demais.")] string Telefone) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        if (Nascimento >= hoje || Nascimento < hoje.AddYears(-120)) yield return new ValidationResult("Confira a data de nascimento.");
    }
}

public record CursoPedido(
    [Required(ErrorMessage = "Escreva o nome do curso."), StringLength(100, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva a área."), StringLength(60, ErrorMessage = "Área longa demais.")] string Area,
    [Range(1, 20_000, ErrorMessage = "Confira a carga horária.")] int CargaHoraria);

public record DisciplinaPedido(
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o curso.")] int CursoId,
    [Range(1, int.MaxValue, ErrorMessage = "Escolha quem dá a disciplina.")] int ProfessorId,
    [Required(ErrorMessage = "Escreva o nome da disciplina."), StringLength(80, ErrorMessage = "Nome longo demais.")] string Nome,
    [Range(1, 1_000, ErrorMessage = "Confira a carga horária.")] int CargaHoraria,
    [Required(ErrorMessage = "Escreva o conteúdo."), StringLength(200, ErrorMessage = "Conteúdo longo demais.")] string Conteudo);

public record TurmaPedido(
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o curso.")] int CursoId,
    [Required(ErrorMessage = "Escreva o nome da turma."), StringLength(40, ErrorMessage = "Nome longo demais.")] string Nome,
    [Required(ErrorMessage = "Escreva a série."), StringLength(40, ErrorMessage = "Série longa demais.")] string Serie,
    [Range(1, 500, ErrorMessage = "Confira as vagas.")] int Vagas);

public record MatriculaPedido([Range(1, int.MaxValue, ErrorMessage = "Escolha o aluno.")] int AlunoId);

public record NotaPedido(
    int MatriculaId,
    [Range(0, 10, ErrorMessage = "A nota vai de 0 a 10.")] decimal? Nota1,
    [Range(0, 10, ErrorMessage = "A nota vai de 0 a 10.")] decimal? Nota2,
    [Range(0, 10, ErrorMessage = "A nota vai de 0 a 10.")] decimal? Exame,
    [Range(0, 1_000, ErrorMessage = "Confira as faltas.")] int Faltas);

public record BoletimPedido(
    [Required(ErrorMessage = "Escreva o número de matrícula.")] string Numero,
    DateOnly Nascimento);

public record EntrarPedido(
    [Required(ErrorMessage = "Escreva o usuário.")] string Usuario,
    [Required(ErrorMessage = "Escreva a senha.")] string Senha);
