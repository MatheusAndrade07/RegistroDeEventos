using Microsoft.EntityFrameworkCore;
using RegistroDeEventos.Api.Eventos;

var builder = WebApplication.CreateBuilder(args);
var conexao = builder.Configuration.GetConnectionString("Eventos")
    ?? throw new InvalidOperationException("Configure a conexão ConnectionStrings:Eventos.");
builder.Services.AddDbContext<EventosContexto>(opcoes =>
    opcoes.UseSqlServer(conexao, sql => sql.EnableRetryOnFailure()));

var app = builder.Build();
app.MapearEventos();
app.Run();

public partial class Program;
