using Academico.Controllers;
using Academico.Models;
using Academico.Repositories;
using Academico.Views;

namespace Escolar
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var alunoRepository = new GenericRepository<Aluno>();
            var professorRepository = new GenericRepository<Professor>();
            var diretorRepository = new GenericRepository<Diretor>();
            var disciplinaRepository = new GenericRepository<Disciplina>();
            var cursoRepository = new GenericRepository<Curso>();
            var turmaRepository = new GenericRepository<Turma>();
            var matriculaRepository = new GenericRepository<Matricula>();

            var view = new CadastroView();

            var controller = new CadastroController(
                alunoRepository, professorRepository, diretorRepository,
                disciplinaRepository, cursoRepository, turmaRepository,
                matriculaRepository, view);


            var endAna = new Endereco("Rua das Flores", "Centro", "123", "76800-000", "Porto Velho");
            var endCarlos = new Endereco("Av. Sete de Setembro", "Areal", "456", "76804-000", "Porto Velho");
            var endMarcos = new Endereco("Rua Rio Madeira", "Nova Porto Velho", "789", "76820-000", "Porto Velho");
            var endJulia = new Endereco("Rua Tancredo Neves", "Embratel", "321", "76820-100", "Porto Velho");

            var telAna = new Telefone("Vivo", "99988-1122", "69");
            var telCarlos = new Telefone("Claro", "99877-3344", "69");
            var telMarcos = new Telefone("Tim", "99766-5566", "69");
            var telJulia = new Telefone("Oi", "99655-7788", "69");

            var aluno1 = new Aluno("Ana Souza", "111.222.333-44", endAna, new DateTime(2004, 3, 12), telAna, "2024001234");
            var aluno2 = new Aluno("Júlia Fernandes", "222.333.444-55", endJulia, new DateTime(2005, 9, 2), telJulia, "2024005678");
            controller.CadastrarAluno(aluno1);
            controller.CadastrarAluno(aluno2);

            var professor1 = new Professor("Carlos Lima", "555.666.777-88", endCarlos, new DateTime(1985, 7, 20), telCarlos,
                                            "SIAPE-9821", "Doutorado em Ciência da Computação", 9500.00m);
            controller.CadastrarProfessor(professor1);

            var diretor1 = new Diretor("Marcos Reis", "999.888.777-66", endMarcos, new DateTime(1978, 11, 5), telMarcos,
                                        "2024-2028", "Gestão Pedagógica");
            controller.CadastrarDiretor(diretor1);

            var disciplina1 = new Disciplina("Programação Orientada a Objetos", 80, "Classes, Herança, Polimorfismo", professor1);
            var disciplina2 = new Disciplina("Banco de Dados", 60, "Modelagem Relacional, SQL", professor1);
            controller.CadastrarDisciplina(disciplina1);
            controller.CadastrarDisciplina(disciplina2);

            var curso1 = new Curso("Análise e Desenvolvimento de Sistemas", "Tecnologia", 2400, disciplina1);
            controller.CadastrarCurso(curso1);

            var turma1 = new Turma("ADS-2026/1", curso1, "3º Período");
            controller.CadastrarTurma(turma1);

            var matricula1 = new Matricula(DateTime.Now, disciplina1, aluno1, turma1);
            var matricula2 = new Matricula(DateTime.Now, disciplina2, aluno2, turma1);
            controller.CadastrarMatricula(matricula1);
            controller.CadastrarMatricula(matricula2);


            controller.ExibirTudo();

            Console.ReadKey();
        }
    }
}