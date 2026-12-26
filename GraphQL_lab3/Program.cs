using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Data;
using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;
using Query = GraphQL.DataAccess.Data.Query;

var builder = WebApplication.CreateBuilder(args);

// Подключение PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация репозиториев DAO
builder.Services.AddScoped<AuthorRepository>();
builder.Services.AddScoped<RubricRepository>();
builder.Services.AddScoped<IssueRepository>();
builder.Services.AddScoped<ArticleRepository>();

// CORS — чтобы Nitro мог выполнять запросы без ошибки "Failed to fetch"
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// Настройка GraphQL сервера
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

var app = builder.Build();

// Сидирование базы данных начальными данными (только в пустые таблицы)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

app.UseCors();

app.MapGraphQL("/graphql");

// Удобный переход в Nitro IDE с корня сайта
app.MapGet("/", () => Results.Redirect("/graphql"));

app.Run();
