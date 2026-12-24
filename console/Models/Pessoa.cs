namespace Academico.Models
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public Endereco EndPessoa { get; set; }
        public DateTime DataNas { get; set; }
        public Telefone Telefone { get; set; }

        public Pessoa() {}
        public Pessoa(string nome, string cpf, Endereco endPessoa, DateTime dataNas, Telefone telefone)
        {
            Nome = nome;
            Cpf = cpf;
            EndPessoa = endPessoa;
            DataNas = dataNas;
            Telefone = telefone;
        }

        public override string ToString()
        {
            return $"Nome: {Nome}\n" +
                   $"CPF: {Cpf}\n" +
                   $"Data de Nascimento: {DataNas:dd/MM/yyyy}\n" +
                   $"Endereço: {EndPessoa}\n" +
                   $"Telefone: {Telefone}";
        }
    }
}