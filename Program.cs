using CleanCodeApp.Exceptions; // Novo namespace para a exceção
using CleanCodeApp.Models;
using CleanCodeApp.Services;
using CleanCodeApp.Services.Regras;

namespace CleanCodeApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("--- Exemplo 1: Calculador de Desconto (OCP/DIP) ---");
            RodarCalculadorDescontoExample();

            Console.WriteLine("\n--- Exemplo 2: Validador de Usuário (Funções/Erros) ---");
            RodarValidadorUsuarioExample(); // Novo método

            Console.WriteLine("\n--- Fim da Aplicação ---");
            Console.ReadKey();
        }

        // --- Exemplo de Clean Code: Métodos com Única Responsabilidade ---

        private static void RodarCalculadorDescontoExample()
        {
            var regrasDeDesconto = new List<IRegraDesconto>
            {
                new DescontoPorQuantidade()
            };
            
            var calculadorService = new CalculadorDescontoService(regrasDeDesconto);

            // Cenário com Desconto
            var produto2 = new Produto("Mouse Gamer", 250.00m, 10);
            decimal total2 = calculadorService.CalcularTotalComDesconto(produto2);
            ExibirResultado(produto2, total2);
        }

        private static void RodarValidadorUsuarioExample()
        {
            var validador = new ValidadorUsuarioService();

            // 1. Cenário SUCESSO
            var requestSucesso = new NovoUsuarioRequest("Joao Silva", "joao.silva@teste.com", "senha12345", "senha12345");
            TentarValidacao(validador, requestSucesso);

            // 2. Cenário ERRO: Senha curta
            var requestErro = new NovoUsuarioRequest("Maria Souza", "maria@teste.com", "curta", "curta");
            TentarValidacao(validador, requestErro);
        }

        private static void TentarValidacao(ValidadorUsuarioService validador, NovoUsuarioRequest request)
        {
            Console.WriteLine($"\nTentando validar: {request.Email}");
            try
            {
                validador.ValidarCadastro(request);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("-> VALIDAÇÃO: SUCESSO!");
            }
            // Catch limpo: Captura APENAS a exceção esperada (de domínio)
            catch (ExcecaoDeDominio ex) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"-> VALIDAÇÃO: ERRO. Detalhe: {ex.Message}");
            }
            finally
            {
                Console.ResetColor();
            }
        }
        
        // (O método ExibirResultado continua o mesmo do exemplo anterior)
        private static void ExibirResultado(Produto produto, decimal totalFinal)
        {
            decimal precoBase = produto.Preco * produto.Quantidade;
            decimal valorDesconto = precoBase - totalFinal;

            Console.WriteLine("========================================");
            Console.WriteLine($"Produto: {produto.Nome}");
            Console.WriteLine($"Preço Base: {precoBase:C}");
            Console.WriteLine($"Valor do Desconto: {valorDesconto:C}");
            Console.WriteLine($"TOTAL FINAL: {totalFinal:C}");
            Console.WriteLine("========================================");
        }
    }
}