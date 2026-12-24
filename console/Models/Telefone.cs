namespace Academico.Models
{
    public class Telefone
    {
        public string Operadora { get; set; }
        public string Numero { get; set; }
        public string Ddd { get; set; }

        public Telefone() {}
        public Telefone(string operadora, string numero, string ddd)
        {
            Operadora = operadora;
            Numero = numero;
            Ddd = ddd;
        }

        public override string ToString()
        {
            return $"Operadora: {Operadora}\n" +
                   $"Número: {Numero}\n" +
                   $"DDD: {Ddd}";
        }
    }
}