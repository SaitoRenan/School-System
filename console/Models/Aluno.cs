namespace Academico.Models
{
    public class Aluno : Pessoa
    {
        public string NumMatricula { get; set; }

        public Aluno() {}

        public Aluno(
            string nome,
            string cpf,
            Endereco endPessoa,
            DateTime dataNas,
            Telefone telefone,
            string numMatricula)
            : base(nome, cpf, endPessoa, dataNas, telefone)
        {
            NumMatricula = numMatricula;
        }

        public override string ToString()
        {
            return $"[ALUNO]\n" +
                   $"{base.ToString()}\n" +
                   $"Matrícula: {NumMatricula}";
        }
    }
}