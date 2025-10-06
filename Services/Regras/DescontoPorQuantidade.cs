using CleanCodeApp.Models;

namespace CleanCodeApp.Services.Regras
{
    /// <summary>
    /// Regra de Desconto Concreta: 10% se a quantidade for 5 ou mais.
    /// SRP: Esta classe tem a única responsabilidade de aplicar ESTA regra.
    /// </summary>
    public class DescontoPorQuantidade : IRegraDesconto
    {
        private const int QuantidadeMinima = 5;
        private const decimal TaxaDeDesconto = 0.10m; 

        public decimal CalcularDesconto(Produto produto)
        {
            if (produto.Quantidade >= QuantidadeMinima)
            {
                // Devolve o valor exato do desconto (Preço Total * Taxa)
                return (produto.Preco * produto.Quantidade) * TaxaDeDesconto;
            }

            return 0m; // Retorna 0 se a regra não se aplicar
        }
    }
}