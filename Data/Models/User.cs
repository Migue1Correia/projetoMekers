// este arquivo é criado em data/models para representar a entidade usuário no banco de dados
//Importa o namespace System que contem tipos basicos do .NET, por exemplo DateTime usado mais abaixo

using System;
//Declare o namespaceSystem, que contem tipos basicos dotNet(.NET), por exemplo DateTime usado mais abaixo

namespace projetoMakers.Api.Data.Models
//Declaração da classe publica "User", o "public" permite que outras classes ou partes da aplicação acessem diretamente

{
    public class User

    //Propriedade inteira que representa a chave primária (ID) do usuário na tabela
    //Conversão comun: nome -'Id' Usada pelo EF Core para mapear automaticamente como PK
    {
        public int UsuarioId { get; set; }
        //Propriedade inteira que representa a chave primária (ID) do usuário na tabela
        //Vamos iniciar como String Vazia = 'String Empty', que evita valores nulos e garante valor não nulo.

        public string NomeCompleto { get; set; }= string.Empty;
        //Propriedade string que armazena e 'Email' do usuário
        //Vamos iniciar como String Vazia = 'String Empty', que evita valores nulos e garante valor não nulo.
        public string Email { get; set; } = string.Empty;
        //Propriedade string que armazena o 'PasswordHash' do usuário
        //A senha dentro do backEnd será realizada uma cryptografia (resultados de um algoritmo de hashing ex: PKDF2, bcrypt, scrypt tipo de hashs)
        // Vamos iniciar com String vazia'* string Empty', que evita valores nulos e garante o valor não nulo

        public string PassWordHash { get; set; } = string.Empty;
        // Vamos iniciar com String vazia'* string Empty', que evita valores nulos e garante o valor não nulo
        //A criptografia responsavel para validar a recuperação de senha futura caso e usuário esqueça a senha
        //Vamos iniciar com String vazia'* string Empty', que evita valores nulos e garante o valor não nulo
        public string HashPass { get; set; } = string.Empty;
        //Armazena data e hora que o registrofoi criado. DateTime não anulável significaque sempre deve ter um valor
        //normalmente preenchido pelo servidor ao criar um novo usuário
        public DateTime CreatedAt { get; set; }
        //Armazena a data e hora que o registro foi alterado. O '?' indica que é um tipo anulável (DateTime)
        //Permitindo que seja NULL quando nunca houver atualização

        public DateTime? DateUp { get; set; }
        //Inteiro para a referencia a um status (ex: ativo, inativo, suspenso)
        //Provavelmente uma chave estrangeira para a tabela UsuarioStatus ou apenas Status
        //representa o estado atual do usuário no sistema

        public int StatusId { get; set; }
      
    }
}