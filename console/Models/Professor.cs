namespace Academico.Models
{
    public class Professor : Pessoa
    {
        public string Siape { get; set; }
        public string Formacao { get; set; }
        public decimal Salario { get; set; }

        public Professor() {}

        public Professor(
            string nome,
            string cpf,
            Endereco endPessoa,
            DateTime dataNas,
            Telefone telefone,
            string siape,
            string formacao,
            decimal salario)
            : base(nome, cpf, endPessoa, dataNas, telefone)
        {
            Siape = siape;
            Formacao = formacao;
            Salario = salario;
        }

        public override string ToString()
        {
            return $"[PROFESSOR]\n" +
                   $"{base.ToString()}\n" +
                   $"SIAPE: {Siape}\n" +
                   $"Formação: {Formacao}\n" +
                   $"Salário: {Salario}";
        }
    }
}