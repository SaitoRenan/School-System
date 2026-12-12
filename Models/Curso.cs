namespace Academico.Models
{
    public class Curso
    {
        public string Nome { get; set; }
        public string Area { get; set; }
        public int CargaHoraria { get; set; }
        public Disciplina Disciplina { get; set; }

        public Curso() {}

        public Curso(
            string nome,
            string area,
            int cargaHoraria,
            Disciplina disciplina)
        {
            Nome = nome;
            Area = area;
            CargaHoraria = cargaHoraria;
            Disciplina = disciplina;
        }

        public override string ToString()
        {
            return $"Nome: {Nome}\n" +
                   $"Área: {Area}\n" +
                   $"Carga Horária: {CargaHoraria}\n" +
                   $"Disciplina: {Disciplina}";
        }
    }
}