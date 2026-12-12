namespace Academico.Models
{
    public class Matricula
    {
        public DateTime Data { get; set; }
        public Disciplina Disciplina { get; set; }
        public Aluno Aluno { get; set; }
        public Turma Turma { get; set; }

        public Matricula() {}

        public Matricula(
            DateTime data,
            Disciplina disciplina,
            Aluno aluno,
            Turma turma)
        {
            Data = data;
            Disciplina = disciplina;
            Aluno = aluno;
            Turma = turma;
        }

        public override string ToString()
        {
            return $"Data: {Data:dd/MM/yyyy}\n" +
                   $"Disciplina: {Disciplina}\n" +
                   $"Aluno: {Aluno}\n" +
                   $"Turma: {Turma}";
        }
    }
}