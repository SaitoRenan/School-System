using Academico.Models;
using Academico.Repositories;
using Academico.Views;

namespace Academico.Controllers
{
    public class CadastroController
    {
        private readonly GenericRepository<Aluno> _alunoRepository;
        private readonly GenericRepository<Professor> _professorRepository;
        private readonly GenericRepository<Diretor> _diretorRepository;
        private readonly GenericRepository<Disciplina> _disciplinaRepository;
        private readonly GenericRepository<Curso> _cursoRepository;
        private readonly GenericRepository<Turma> _turmaRepository;
        private readonly GenericRepository<Matricula> _matriculaRepository;
        private readonly CadastroView _view;

        public CadastroController(
            GenericRepository<Aluno> alunoRepository,
            GenericRepository<Professor> professorRepository,
            GenericRepository<Diretor> diretorRepository,
            GenericRepository<Disciplina> disciplinaRepository,
            GenericRepository<Curso> cursoRepository,
            GenericRepository<Turma> turmaRepository,
            GenericRepository<Matricula> matriculaRepository,
            CadastroView view)
        {
            _alunoRepository = alunoRepository;
            _professorRepository = professorRepository;
            _diretorRepository = diretorRepository;
            _disciplinaRepository = disciplinaRepository;
            _cursoRepository = cursoRepository;
            _turmaRepository = turmaRepository;
            _matriculaRepository = matriculaRepository;
            _view = view;
        }

        public void CadastrarAluno(Aluno aluno) => _alunoRepository.Adicionar(aluno);

        public void CadastrarProfessor(Professor professor) => _professorRepository.Adicionar(professor);

        public void CadastrarDiretor(Diretor diretor) => _diretorRepository.Adicionar(diretor);

        public void CadastrarDisciplina(Disciplina disciplina) => _disciplinaRepository.Adicionar(disciplina);

        public void CadastrarCurso(Curso curso) => _cursoRepository.Adicionar(curso);

        public void CadastrarTurma(Turma turma) => _turmaRepository.Adicionar(turma);

        public void CadastrarMatricula(Matricula matricula) => _matriculaRepository.Adicionar(matricula);

        public void ExibirAlunos()
        {
            _view.MostrarTitulo("Alunos cadastrados");
            _view.MostrarLista(_alunoRepository.GetAll());
        }

        public void ExibirProfessores()
        {
            _view.MostrarTitulo("Professores cadastrados");
            _view.MostrarLista(_professorRepository.GetAll());
        }

        public void ExibirDiretores()
        {
            _view.MostrarTitulo("Diretores cadastrados");
            _view.MostrarLista(_diretorRepository.GetAll());
        }

        public void ExibirDisciplinas()
        {
            _view.MostrarTitulo("Disciplinas cadastradas");
            _view.MostrarLista(_disciplinaRepository.GetAll());
        }

        public void ExibirCursos()
        {
            _view.MostrarTitulo("Cursos cadastrados");
            _view.MostrarLista(_cursoRepository.GetAll());
        }

        public void ExibirTurmas()
        {
            _view.MostrarTitulo("Turmas cadastradas");
            _view.MostrarLista(_turmaRepository.GetAll());
        }

        public void ExibirMatriculas()
        {
            _view.MostrarTitulo("Matrículas realizadas");
            _view.MostrarLista(_matriculaRepository.GetAll());
        }

        public void ExibirTudo()
        {
            _view.MostrarTitulo("SISTEMA ACADÊMICO - RELATÓRIO GERAL");

            ExibirAlunos();
            ExibirProfessores();
            ExibirDiretores();
            ExibirDisciplinas();
            ExibirCursos();
            ExibirTurmas();
            ExibirMatriculas();
        }
    }
}