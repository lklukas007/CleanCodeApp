using CleanCodeApp.Exceptions;
using CleanCodeApp.Models;

namespace CleanCodeApp.Services
{
    /// <summary>
    /// Serviço responsável por validar os dados de um novo usuário.
    /// Focado em métodos pequenos e bem nomeados.
    /// </summary>
    public class ValidadorUsuarioService
    {
        // Constantes para evitar "Magic Numbers"
        private const int ComprimentoMinimoSenha = 8;

        public void ValidarCadastro(NovoUsuarioRequest request)
        {
            // O método principal atua como um coordenador, chamando funções que fazem UMA COISA.
            ValidarCamposObrigatorios(request);
            ValidarFormatoEmail(request.Email);
            ValidarComprimentoSenha(request.Senha);
            ValidarSenhasCoincidem(request.Senha, request.ConfirmacaoSenha);
            
            // Se todas as validações passarem, o método simplesmente termina.
        }

        // --- Funções Curta, com Nome Significativo e com ÚNICA Responsabilidade ---

        private static void ValidarCamposObrigatorios(NovoUsuarioRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NomeCompleto) || 
                string.IsNullOrWhiteSpace(request.Email) || 
                string.IsNullOrWhiteSpace(request.Senha))
            {
                // Lançar exceção com contexto, em vez de retornar false.
                throw new ExcecaoDeDominio("Todos os campos (Nome, Email, Senha) são obrigatórios.");
            }
        }

        private static void ValidarFormatoEmail(string email)
        {
            // O nome do método é auto-explicativo: ele valida o formato.
            if (!email.Contains('@') || !email.Contains('.'))
            {
                throw new ExcecaoDeDominio("O formato do e-mail é inválido.");
            }
        }

        private static void ValidarComprimentoSenha(string senha)
        {
            if (senha.Length < ComprimentoMinimoSenha)
            {
                // Usamos a constante para evitar o "Magic Number" 8.
                throw new ExcecaoDeDominio($"A senha deve ter no mínimo {ComprimentoMinimoSenha} caracteres.");
            }
        }

        private static void ValidarSenhasCoincidem(string senha, string confirmacao)
        {
            if (senha != confirmacao)
            {
                throw new ExcecaoDeDominio("A senha e a confirmação de senha não coincidem.");
            }
        }
    }
}