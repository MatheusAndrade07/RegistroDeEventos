using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace RegistroDeEventos.Api.Eventos;

internal static class EventosEndpoints
{
    public static void MapearEventos(this WebApplication app)
    {
        var eventos = app.MapGroup("/eventos");
        eventos.MapPost("", RegistrarAsync);
        eventos.MapGet("/{idExterno}", ConsultarAsync);
    }

    private static async Task<IResult> RegistrarAsync(
        RegistroEvento pedido, EventosContexto banco, CancellationToken cancelamento)
    {
        var id = pedido.IdExterno?.Trim();
        var tipo = pedido.Tipo?.Trim();

        if (id is null || id.Length is 0 or > Evento.LimiteId ||
            id.Any(caractere => !char.IsAsciiLetterOrDigit(caractere) && caractere is not ('-' or '_')))
        {
            return Results.BadRequest("Informe um ID de até 100 caracteres com letras, números, hífen ou sublinhado.");
        }

        if (string.IsNullOrEmpty(tipo) || tipo.Length > Evento.LimiteTipo)
        {
            return Results.BadRequest("Informe um tipo de evento de até 80 caracteres.");
        }

        var evento = new Evento(id, tipo, DateTimeOffset.UtcNow);
        banco.Eventos.Add(evento);

        try
        {
            await banco.SaveChangesAsync(cancelamento);
            return Results.Created($"/eventos/{id}", evento);
        }
        catch (DbUpdateException excecao) when (excecao.InnerException is SqlException { Number: 2627 or 2601 })
        {
            var existente = await BuscarAsync(id, banco, cancelamento);
            if (existente is null)
            {
                throw;
            }

            return existente.Tipo == tipo
                ? Results.Ok(existente)
                : Results.Conflict("O ID já pertence a um evento com outro tipo.");
        }
    }

    private static async Task<IResult> ConsultarAsync(
        string idExterno, EventosContexto banco, CancellationToken cancelamento)
    {
        var evento = await BuscarAsync(idExterno, banco, cancelamento);
        return evento is null ? Results.NotFound() : Results.Ok(evento);
    }

    private static Task<Evento?> BuscarAsync(
        string idExterno, EventosContexto banco, CancellationToken cancelamento) =>
        banco.Eventos.AsNoTracking().SingleOrDefaultAsync(item => item.IdExterno == idExterno, cancelamento);

    private sealed record RegistroEvento(string? IdExterno, string? Tipo);
}
