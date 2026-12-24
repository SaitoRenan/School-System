namespace Academico.Views
{
    public class CadastroView
    {
        public void MostrarTitulo(string titulo)
        {
            Console.WriteLine($"--- {titulo} ---");
        }

        public void MostrarMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
            Console.WriteLine();
        }

        public void MostrarLista<T>(IEnumerable<T> lista)
        {
            if (lista == null || !lista.Any())
            {
                Console.WriteLine("Nenhum registro encontrado.\n");
                return;
            }

            foreach (var item in lista)
            {
                Console.WriteLine(item);
                Console.WriteLine();
            }
        }
    }
}