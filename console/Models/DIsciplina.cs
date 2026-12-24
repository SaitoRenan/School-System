namespace Academico.Models
{
    public class Disciplina
    {
        public string Nome { get; set; }
        public int CargaHoraria { get; set; }
        public string Conteudo { get; set; }
        public Professor Professor { get; set; }

        public Disciplina() {}

        public Disciplina(
            string nome,
            int cargaHoraria,
            string conteudo,
            Professor professor)
        {
            Nome = nome;
            CargaHoraria = cargaHoraria;
            Conteudo = conteudo;
            Professor = professor;
        }

        public override string ToString()
        {
            return $"Nome: {Nome}\n" +
                   $"Carga Horária: {CargaHoraria}\n" +
                   $"Conteúdo: {Conteudo}\n" +
                   $"Professor: {Professor}";
        }
    }
}