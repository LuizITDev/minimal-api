using Microsoft.AspNetCore.Identity.Data;
using MinimalApi.DTOs;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello !");

app.MapPost("/login",(MinimalApi.DTOs.LoginDTO loginDTO) => {
    if (loginDTO.Email == "adm@test.com" && loginDTO.Senha == "12345")
        
        return Results.Ok("Login realizado com sucesso!");

    else
        return Results.Unauthorized();
});





app.Run();

