// Crie um arquivo em 
// Repositories/UserRepository.cs
//Importa o namespace que fornece a classe para trabalhar um SQL Server, como SqlConnection e SqlCommand

using Microsoft.Data.SqlClient;
//Importa a classe de configuração do.NET(IConfiguration), usada para ler as connection string e appsettings.json
using Microsoft.Extensions.Configuration;
using projetoMakers.Api.Data.Models;
//Importa o namespace System, que contem tipos basicos do .NET, por exemplo DateTime usado mais abaixo
using System;
using System.Diagnostics.CodeAnalysis;

//Importa o namespace onde está a classe usuário User (modelo que representa a tabeladba Usuario)

using System.Threading.Tasks;

// Define o nomespace atual - agrupa classes que lidam com repositorios de dados dentro do Projeto  
namespace projetoMakers.Api.Repositories
{
    // Define a classe publica "UserRepository" , responsavel por manipular registro de usuario no banco (CRUD)
    public class UserRepository
    {
        // Campo privado e somente leitura (_connectionString) que armanezara a string de conecxão com banco
        // Inicializado com string.Empty apenas para evitar o aviso de nullabilidade (CS8618)
        // Seu valor real sera atribuida no construtor da classe
        private readonly string _connectionString;

        // Construtor da classe UserRepository que recebe uma instancia de IConfiguration para acessar as configurações da aplicação

        public UserRepository(IConfiguration configuration)
        {
            // Obtem do arquivo appsettings.json a string de conecxão chamada de "DefaultConnection"
            // Caso não exista ou seha nula, lança uma exção ArgumentNullException para indicar o erro
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Conection string 'DefaultConection' not found.");
        }

        // Metodo publico e assicrono que cria um novo banco 
        // Recebe um objeto usuario "User" como parametro
        // Retorna uma Task (tarefa) que representa a operação assicrona
        public async Task CreateUserAsync(User user)
        {
            // Cria uma nova conexão SQL usando a string de conexão obitida no construtor.
            // O "using " garante que o objeto seja fechado e descartado de forma assincrona (sem travar a thread principal )
            using (var connection = new SqlConnection(_connectionString))
            {
                //criou uma variavel de conexao pegando objeto de SqlConnection e passando a variavel connection string

                await connection.OpenAsync();
                // Query SQL 
                // Define o comando AQL que sera execultado
                // Esta inserindo dados em um novo regostro na tabela 'obo.Usuario'
                // O campo CreatedAt sera removido pois sera inserido pelo banco de dados automaticamente usando como default o getdate()


                var commandText = @"INSERT INTO Usuarios 
                                        (NomeCompleto, Email, PassWordHash, HashPass ,DataAtualizacao , StatusId) 
                                  VALUES 
                                        (@NomeCompleto, @Email, @PassWordHash, @HashPass, @DateUp , @StatusId )"; // // tudo na mesma linha
                                                                                                                   // Cria um comando SQL usando o texto do comando e a conexao aberta
                                                                                                                   // Tambem esta dentro do bloco using para garantir o descarte correto do objeto
                using (var command = new SqlCommand(commandText, connection))
                {
                    // Adiciona os parametros ao comando SQL para evitar SQL Injection
                    // Usa os valores do objeto usuario "user" passado como parametro do metodo
                    command.Parameters.AddWithValue("@NomeCompleto", user.NomeCompleto);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PassWordHash", user.PassWordHash);
                    command.Parameters.AddWithValue("@HashPass", user.HashPass);
                    // Caso seja nulo no modulo converte para DBNull.Value para evitar erros no banco de dados
                    command.Parameters.AddWithValue("@DateUp", (object)user.DateUp ?? DBNull.Value);
                    command.Parameters.AddWithValue("@StatusId", user.StatusId);

                    await command.ExecuteNonQueryAsync();


                }
            }

        }

        public async Task<User?> GetUserByEmailAsync(string email) 
        { 
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var commandText = @"SELECT TOP 1 * FROM dbo.Usuarios WHERE Email = @Email";
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue(@"Email", email);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new User // MAPEIA O BANCO DE DADOS 
                            {
                                UsuarioId = reader.GetInt32(reader.GetOrdinal("UsuarioId")),
                                NomeCompleto = reader.GetString(reader.GetOrdinal("NomeCompleto")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                PassWordHash = reader.GetString(reader.GetOrdinal("PassWordHash")),
                                HashPass = reader.GetString(reader.GetOrdinal("HashPass")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("DataCriacao")),
                                DateUp = reader.IsDBNull(reader.GetOrdinal("DataAtualizacao"))
                                         ? null : reader.GetDateTime(reader.GetOrdinal("DataAtualizacao")),
                                StatusId = reader.GetInt32(reader.GetOrdinal("StatusId"))


                            };



                        }

                    }

                }
            }
            return null;

        }
    }
    

}

