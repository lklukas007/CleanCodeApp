namespace CleanCodeApp.Models
{
    /// <summary>
    /// Representa um produto no sistema.
    /// Usando 'record' para imutabilidade e concisão (Clean Code).
    /// </summary>
    public record Produto(string Nome, decimal Preco, int Quantidade);
}