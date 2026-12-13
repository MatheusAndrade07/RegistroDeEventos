namespace RegistroDeEventos.Api.Eventos;

public sealed record Evento(string IdExterno, string Tipo, DateTimeOffset RegistradoEmUtc)
{
    public const int LimiteId = 100;
    public const int LimiteTipo = 80;
}
