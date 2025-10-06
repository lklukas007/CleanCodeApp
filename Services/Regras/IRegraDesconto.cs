using CleanCodeApp.Models;

namespace CleanCodeApp.Services.Regras
{
    /// <summary>
    /// Abstração para qualquer regra de desconto. 
    /// DIP em ação: O serviço de cálculo depende desta interface.
    /// </summary>
    public interface IRegraDesconto
    {
        /// <summary>
        /// Determina se a regra se aplica e retorna o valor do desconto.
        /// </summary>
        /// <param name="produto">O produto sendo avaliado.</param>
        /// <returns>O valor do desconto a ser subtraído (0 se não aplicar).</returns>
        decimal CalcularDesconto(Produto produto);
    }
}