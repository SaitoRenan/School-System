namespace Academico.Models
{
    public class Diretor : Pessoa
    {
        public string Mandato { get; set; }
        public string Tarefa { get; set; }

        public Diretor() {}

        public Diretor(
            string nome,
            string cpf,
            Endereco endPessoa,
            DateTime dataNas,
            Telefone telefone,
            string mandato,
            string tarefa)
            : base(nome, cpf, endPessoa, dataNas, telefone)
        {
            Mandato = mandato;
            Tarefa = tarefa;
        }

        public override string ToString()
        {
            return $"[DIRETOR]\n" +
                   $"{base.ToString()}\n" +
                   $"Mandato: {Mandato}\n" +
                   $"Tarefa: {Tarefa}";
        }
    }
}