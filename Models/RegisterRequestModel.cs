using projetoMakers.Api.Models;
using System.ComponentModel.DataAnnotations;
 
//importa o namespace que contém os atributos de validação de dados,

// como '[Required]', '[EmailAddress]' , '[StringLength]' , etc.

// esses atributos são usados para validar automaticamente as propriedades de um modelo

using System.ComponentModel.DataAnnotations;

// define o namespace do arquivo

//agrupa as classes do projeto relacionadas á camada 'Models' da API

namespace projetoMakers.Api.Models

{

    //Declaração da classe publica 'RegisterRequestModel'

    //este modelo é usado para representar os dados enviados ao cadastrar um novo usuario

    //normalmente em corpo de (JSON) da requisição em um endPoint POST /register

    public class RegisterRequestModel

    {

        //atributo de validação: indica que a propriedade é obrigatoria

        //se o valor vier NULL (nuo) ou Empty (vazio) na requisição, a validação falhará e a API retornará erro 400 (Bad Request)

        [Required(ErrorMessage = "Nome é obrigatório.")]

        //Propriedade que representa o nome completo do usuário

        //obs.: está informação será validada como obrigatória devido ao [Required]

        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório!")]

        //o atributo adicional de validação: verifica se o valor segue o formato de um endereço de email válido

        //ex: 'usuario@dominio.com.br' -> Válido | usuario@ -> inválido

        [EmailAddress(ErrorMessage = "O email informado não é válido!")]

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória")]

        public string PassWordHash { get; set; } = string.Empty;

    }

}

