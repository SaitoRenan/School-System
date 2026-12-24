namespace Academico.Models
{
    public class Turma
    {
        public string Nome { get; set; }
        public Curso Curso { get; set; }
        public string Serie { get; set; }

        public Turma() {}

        public Turma(
            string nome,
            Curso curso,
            string serie)
        {
            Nome = nome;
            Curso = curso;
            Serie = serie;
        }

        public override string ToString()
        {
            return $"Nome: {Nome}\n" +
                   $"Curso: {Curso}\n" +
                   $"Série: {Serie}";
        }
    }
}