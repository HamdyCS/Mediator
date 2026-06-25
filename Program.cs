using Mediator.Contracks;
using Mediator.Endpoints;
using Mediator.Features.Users.Queries;
using Mediator.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IUserRepository, UserRepository>();

//mediator 
// هات ال assembly اللي عايش جواه GetUserByIdHandler
// واي واحد عامل implement ل IRequestHandler
// سجله في di => scoped
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetUserByIdHandler).Assembly));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapUsersEndpoints();

app.Run();
