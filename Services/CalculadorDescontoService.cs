using CleanCodeApp.Models;
using CleanCodeApp.Services.Regras;

namespace CleanCodeApp.Services
{
    /// <summary>
    /// Serviço de Alto Nível para cálculo de desconto.
    /// OCP em ação: É "Fechada para modificação", mas "Aberta para extensão" (novas regras).
    /// </summary>
    public class CalculadorDescontoService
    {
        private readonly IEnumerable<IRegraDesconto> _regras;

        // Injeção de Dependência (DI): Recebe a lista de regras pela Interface/Abstração.
        public CalculadorDescontoService(IEnumerable<IRegraDesconto> regras)
        {
            // O serviço não se importa com as regras concretas, apenas com a interface.
            _regras = regras;
        }

        public decimal CalcularTotalComDesconto(Produto produto)
        {
            decimal precoBase = produto.Preco * produto.Quantidade;
            decimal descontoMaximo = 0m;

            // Itera sobre todas as regras injetadas e encontra o maior desconto aplicável.
            foreach (var regra in _regras)
            {
                decimal descontoAtual = regra.CalcularDesconto(produto);
                
                if (descontoAtual > descontoMaximo)
                {
                    descontoMaximo = descontoAtual;
                }
            }

            return precoBase - descontoMaximo;
        }
    }
}