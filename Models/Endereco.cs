namespace Academico.Models
{
    public class Endereco
    {
        public string Logradouro { get; set; }
        public string Bairro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Cidade { get; set; }

        public Endereco() {}

        public Endereco(string logradouro, string bairro, string numero, string cep, string cidade)
        {
            Logradouro = logradouro;
            Bairro = bairro;
            Numero = numero;
            Cep = cep;
            Cidade = cidade;
        }

        public override string ToString()
        {
            return $"Logradouro: {Logradouro}\n" +
                   $"Bairro: {Bairro}\n" +
                   $"Número: {Numero}\n" +
                   $"CEP: {Cep}\n" +
                   $"Cidade: {Cidade}";
        }
    }
}