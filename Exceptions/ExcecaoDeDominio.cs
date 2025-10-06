namespace CleanCodeApp.Exceptions
{
    /// <summary>
    /// Classe base para exceções de domínio/negócio. 
    /// Fornece um nome significativo e contexto claro ao erro (Clean Code: Tratamento de Erros).
    /// </summary>
    public class ExcecaoDeDominio : Exception
    {
        public ExcecaoDeDominio(string mensagem) : base(mensagem)
        {
        }
    }
}