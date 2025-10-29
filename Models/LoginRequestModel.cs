using System.ComponentModel.DataAnnotations;

// Aqui estamos criando uma fichinha para alguém fazer login no sistema.
// Login = quando a pessoa escreve o email e a senha para entrar.

namespace projetoMekers.Api.Models
{
    public class LoginRequestModel
    {
        // [Required] quer dizer: "Esse campo é obrigatório, não pode ficar vazio!"
        // Se a pessoa esquecer de escrever o email, aparece a mensagem abaixo.
        [Required(ErrorMessage = "O campo Email é obrigatório.")]

        // [EmailAddress] quer dizer: "Tem que ser um email de verdade".
        // Se escrever algo errado, aparece essa mensagem:
        // "O Email Informado não é válido!"
        [EmailAddress(ErrorMessage = "O Email Informado não e Valido!")]
        public string Email { get; set; }
        // Aqui é onde a pessoa vai digitar o email dela.

        // Também obrigamos que a pessoa escreva uma senha.
        // Se ela esquecer, mostra a mensagem:
        // "O campo Senha é obrigatório."
        [Required(ErrorMessage = "O campo Senha é obrigatório.")]
        public string PassWordHash { get; set; }
        // Aqui a pessoa digita a senha que só ela sabe.
    }
}
