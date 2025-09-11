using System;
using FutebolApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=futebol.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("/times", async (AppDbContext db) =>
    await db.Times.ToListAsync()
);

//get por id

app.MapGet("/times/{id}", async (int id, AppDbContext db) => {
    var time = await db.Times.FindAsync(id);
    return time is not null ? Results.Ok(time) : Results.NotFound("Time n existe");
});

app.MapPost("/times", async(AppDbContext db, Time novoTime) => {
    
    db.Times.Add(novoTime);
    await db.SaveChangesAsync();
    return Results.Created(" Time adicionado com sucesso! ", novoTime);

});

app.MapPut("/times/{id}", async(AppDbContext db, int id, Time timeAtualizado) => {

    var time = await db.Times.FindAsync(id);
    time.Nome = timeAtualizado.Nome;
    time.Cidade = timeAtualizado.Cidade;
    time.TitulosBrasileiros = timeAtualizado.TitulosBrasileiros;
    time.TitulosMundiais = timeAtualizado.TitulosMundiais;
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapDelete("/times/{id}", async(AppDbContext db, int id) => {
    var time = await db.Times.FindAsync(id);
    db.Times.Remove(time);
    await db.SaveChangesAsync();
    return Results.Ok();

});

app.Run();
