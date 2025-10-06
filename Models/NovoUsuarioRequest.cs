namespace CleanCodeApp.Models
{
    /// <summary>
    /// DTO/Request para criação de um novo usuário. 
    /// Evita a passagem de longas listas de argumentos (Clean Code: Funções).
    /// </summary>
    public record NovoUsuarioRequest(string NomeCompleto, string Email, string Senha, string ConfirmacaoSenha);
}