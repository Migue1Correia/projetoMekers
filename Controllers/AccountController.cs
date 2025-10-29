//Controllers/AccountController.cs
// Fornece os recursos para criar controladores de endpoints em APIs
// ----ADICIONADO O BCRYPT
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
//usado para capturar erros específicos do SQL Server
using Microsoft.Data.SqlClient;
using projetoMakers.Api.Models;
//importa os modelos (ViewModels) usados nas requisiçoes, como RegisterRequestModel
using projetoMakers.Api.Repositories;
using projetoMekers.Api.Models;
//importa o namespace system, que contém tipos básicos do dotNet(.NET)
using System;
using System.Linq.Expressions;
// ----------- ADICIONADO PARA CRIPTOGRAFIA
using System.Security.Cryptography;
using System.Text;
//importa o namespace onde permite a programação assícrona com Task async/await
using System.Threading.Tasks;
//cria um apelido (alias) para evitar conflito entre modelos com o mesmo nome
//Aqui,'DbUsuario' faz a referencia ao modelo de usuário do banco de dados 
using DbUsuario = projetoMakers.Api.Data.Models.User;
namespace projetoMakers.Api.Controllers
{
    //indica que esta classe é um comtrolador de API
    [ApiController]
    //define a rota base do controller 
    //exemplo: 'api/account' chamará este controller
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        //declaração do repositório de usuario para interagir com o banco de dados
        private readonly UserRepository _userRepository;
        // construtor de controller - injeta o repositorio via Injeção de Dependencia (DI) 
        public AccountController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        //==============================
        // MÉTODO DE REGISTRO DE USUÁRIO
        //==============================

        [HttpPost("register")]
        //define um endpoint POST acessível em 'api/account/register'
        public async Task<IActionResult> Register([FromBody] RegisterRequestModel model)
        {
            try
            {
                //Cria um novo objeto de usuario para salvar no banco de dados
                string PassWordHash = ComputeSha256Hash(model.PassWordHash);
                string Email = ComputeSha256Hash(model.Email);

                string dataString = DateTime.Now.ToString(); //dia/mes/ano/hora/minuto/segundo
                string apikey = "mangaPara_todos";

                string PassWordHash2 = PassWordHash + Email + apikey;
                string HashPass2 = Email + PassWordHash + dataString + apikey;
                //-- PARA USO DO BCRYPT
                string passWordHash = BCrypt.Net.BCrypt.HashPassword(HashPass2);
                string HashPass = BCrypt.Net.BCrypt.HashPassword(HashPass2);

                var novoUser = new DbUsuario
                {
                    //Nome completo vindo do corpo da requisição
                    NomeCompleto = model.NomeCompleto,
                    //email informado no registro
                    Email = model.Email,
                    // criptografia com HASH256
                    //esta linha chamará a funçao de criptografia

                    PassWordHash = passWordHash,
                    HashPass = HashPass,
                    //PassWordHash=ComputeSha256Hash(model.PassWordHash),
                    //cripitografia para recuperação futura de senha
                    //data atual para o controle de atualização
                    DateUp = DateTime.Now,
                    StatusId = 2
                };
                //Chama o repositório para inserir o novo usuario no banco de dados
                await _userRepository.CreateUserAsync(novoUser);
                //Retorna sucesso com a mensagem amigavel em "JSON"
                return Ok(new { Message = "Usuário cadastrado com sucesso!" });
            }
            //tratamento de erro de duplicidade (chave unica) no email no banco de dados.
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return Conflict(new { Message = "Este email ja está em uso!" });
            }
            //captura outros erros genericos e retorna codigo 500 (erro interno SRV)
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Erro: {ex.Message}" });
            }



        }


        //==============================
        // MÉTODO DE LOGIN DE USUÁRIO
        //==============================

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel model) 
        
        {
            // 1. Buscar o usuario no banco de Dados 
            var user = await _userRepository.GetUserByEmailAsync(model.Email);

            if (user == null) 
            {
                return Unauthorized(new { message = "Usuario ou senha Invalidos ! " });
            
            }

            // 2. Recria a hash de login exata,emnte como no registro

            string PassWordHash = ComputeSha256Hash(model.PassWordHash);
            string Email = ComputeSha256Hash(model.Email);
            string dataString = DateTime.Now.ToString(); //dia/mes/ano/hora/minuto/segundo
            string apikey = "mangaPara_todos"; // Craiando a palavra para cripitografia

            // montando a string para cripitografia igual ao registro
            string PassWordHash2 = PassWordHash + Email + apikey;

            // 3. Verificar o hash usando Bcrypt
            // Comnpara a hash recriada com a hash armazenada no banco de dados (user.PassWordGas)
            bool IsPasseWordValid;
            try 
            { 
                IsPasseWordValid = BCrypt.Net.BCrypt.Verify(PassWordHash2, user.PassWordHash);
            }
            catch (Exception) 
            {
                IsPasseWordValid = false;   
            }
            if (!IsPasseWordValid) 
            {
                return Unauthorized(new { message = "Usuario ou senha Invalidos ! " });
            }
            // 4. Sucesso !! (Proxima Etapa: Inserir o gerador do JWT Token)
            return Ok(new { message = "Login Realizado com Sucesso ! " });



        }







        // MÉTODO DE HASHING DO SHA256
        private string ComputeSha256Hash(string rawData)
        {
            //cria uma instancia de SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                //computa o hash dos dados de entrada 'string'
                //e retorna o resultado com um 'Array' de bytes
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                //converte o 'Array' de bytes em uma string hexadecimal
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}