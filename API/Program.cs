using Microsoft.EntityFrameworkCore;
using ChamadosAPI.Models;
using ChamadosAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=chamados.db"));

builder.Services.AddCors();

var app = builder.Build();

// Cria o banco se não existir
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

// LISTAR TODOS OS CHAMADOS
app.MapGet("/api/chamado", (AppDbContext db) =>
{
    var chamados = db.Chamados.OrderByDescending(c => c.Id).ToList();
    return Results.Ok(chamados.Select(c => new { c.Id, c.Descricao, c.CriadoEm, c.Status }));
});

// LISTAR NÃO RESOLVIDOS
app.MapGet("/api/chamado/naoresolvidos", (AppDbContext db) =>
{
    var chamados = db.Chamados
        .Where(c => c.Status == "Aberto" || c.Status == "Em atendimento")
        .OrderByDescending(c => c.Id)
        .ToList();
    return Results.Ok(chamados.Select(c => new { c.Id, c.Descricao, c.CriadoEm, c.Status }));
});

// LISTAR RESOLVIDOS
app.MapGet("/api/chamado/resolvidos", (AppDbContext db) =>
{
    var chamados = db.Chamados
        .Where(c => c.Status == "Resolvido")
        .OrderByDescending(c => c.Id)
        .ToList();
    return Results.Ok(chamados.Select(c => new { c.Id, c.Descricao, c.CriadoEm, c.Status }));
});

// ALTERAR STATUS
app.MapPatch("/api/chamado/alterar/{id}", (int id, AppDbContext db) =>
{
    var chamado = db.Chamados.Find(id);
    if (chamado == null) return Results.NotFound();

    if (chamado.Status == "Aberto")
        chamado.Status = "Em atendimento";
    else if (chamado.Status == "Em atendimento")
        chamado.Status = "Resolvido";

    db.SaveChanges();
    return Results.Ok(new { chamado.Id, chamado.Descricao, chamado.CriadoEm, chamado.Status });
});

// CRIAR NOVO CHAMADO
app.MapPost("/api/chamado", (NovoChamadoInput input, AppDbContext db) =>
{
    var chamado = new Chamado
    {
        Descricao = input.Descricao,
        CriadoEm = DateTime.Now,
        Status = "Aberto"
    };
    db.Chamados.Add(chamado);
    db.SaveChanges();
    return Results.Ok(new { chamado.Id, chamado.Descricao, chamado.CriadoEm, chamado.Status });
});

app.Run();

// DTOs
record NovoChamadoInput(string Descricao);
