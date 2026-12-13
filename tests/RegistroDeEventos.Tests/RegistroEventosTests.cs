using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RegistroDeEventos.Api.Eventos;

namespace RegistroDeEventos.Tests;

public sealed class RegistroEventosTests
{
    [Fact]
    public async Task RegistraUmaVezQuandoRecebeOMesmoEventoEmParalelo()
    {
        var banco = $"RegistroDeEventos_Test_{Guid.NewGuid():N}";
        await using var api = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            host.UseSetting("ConnectionStrings:Eventos",
                $@"Server=(localdb)\MSSQLLocalDB;Database={banco};Integrated Security=true;TrustServerCertificate=true"));
        using var cliente = api.CreateClient();
        await using var escopo = api.Services.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<EventosContexto>();

        try
        {
            await contexto.Database.MigrateAsync();
            var pedido = new { IdExterno = "pedido-42", Tipo = "pedido-pago" };
            var envios = new[]
            {
                cliente.PostAsJsonAsync("/eventos", pedido),
                cliente.PostAsJsonAsync("/eventos", pedido)
            };
            await Task.WhenAll(envios);
            using var primeiro = await envios[0];
            using var segundo = await envios[1];
            Assert.Equal(
                new[] { HttpStatusCode.OK, HttpStatusCode.Created },
                new[] { primeiro.StatusCode, segundo.StatusCode }.Order());

            using var conflito = await cliente.PostAsJsonAsync("/eventos",
                new { pedido.IdExterno, Tipo = "pedido-cancelado" });
            Assert.Equal(HttpStatusCode.Conflict, conflito.StatusCode);

            var consultado = await cliente.GetFromJsonAsync<Evento>("/eventos/pedido-42");
            Assert.Equal(pedido.Tipo, consultado?.Tipo);
            Assert.Equal(1, await contexto.Eventos.CountAsync());
        }
        finally
        {
            await contexto.Database.EnsureDeletedAsync();
        }
    }
}
