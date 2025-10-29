using projetoMakers.Api.Repositories;
var builder = WebApplication.CreateBuilder(args);

// 1. Adiciona o serviço para reconhecer os Controladores
builder.Services.AddControllers();

// 2. Adiciona os serviços do Swagger/OpenAPI da forma correta para Controladores
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registra o repositorio 'UserRepository' no container de injeção de dependencia (dependency injection 'DI')
//O 'AddScoped' cria uma nova instancia do repositorio a cada requisiçao HTTP
//Assim, cada requisiçao terá seu próprio objeto 'UserRepository'
builder.Services.AddScoped<UserRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // 3. Habilita o middleware do Swagger e da interface do Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 4. Mapeia as rotas definidas nos seus arquivos de Controller (como o AccountController)
app.MapControllers();

app.Run();