# Registro de Eventos

API em ASP.NET Core que registra eventos externos uma única vez. A chave primária no SQL Server protege o registro mesmo quando dois envios chegam juntos.

## Executar localmente

Use o SDK .NET 10 e o SQL Server Express LocalDB no Windows. A configuração de desenvolvimento usa o banco local `RegistroDeEventos`.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet restore
dotnet tool restore
dotnet ef database update --project src/RegistroDeEventos.Api
dotnet run --project src/RegistroDeEventos.Api --urls http://localhost:5090
```

## Usar Azure SQL Database

Crie um banco de desenvolvimento pela [oferta gratuita do Azure SQL](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier?view=azuresql), selecionando a pausa ao atingir a cota. Configure o acesso do seu computador conforme as regras de rede do servidor.

Se o servidor usa autenticação Microsoft Entra, [selecione no Visual Studio uma conta com acesso ao banco](https://learn.microsoft.com/dotnet/azure/configure-visual-studio). Em seguida, configure a conexão na sessão do PowerShell:

```powershell
$env:ConnectionStrings__Eventos = 'Server=tcp:<servidor>.database.windows.net,1433;Database=<banco>;Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False'
```

Substitua `<servidor>` e `<banco>` pelos nomes no portal. Execute os comandos de migração e inicialização da seção anterior no mesmo PowerShell. Depois da demonstração, remova a variável com `Remove-Item Env:ConnectionStrings__Eventos` para voltar à configuração local.

## Demonstrar a idempotência

Em outro PowerShell, envie o mesmo evento duas vezes e consulte o registro:

```powershell
$base = 'http://localhost:5090'
$evento = @{ idExterno = "pedido-$([guid]::NewGuid().ToString('N'))"; tipo = 'pedido-pago' }
$corpo = $evento | ConvertTo-Json

$primeiro = Invoke-WebRequest -Uri "$base/eventos" -Method Post -ContentType 'application/json' -Body $corpo
$segundo = Invoke-WebRequest -Uri "$base/eventos" -Method Post -ContentType 'application/json' -Body $corpo
$primeiro.StatusCode
$segundo.StatusCode
Invoke-RestMethod -Uri "$base/eventos/$($evento.idExterno)"
```

O primeiro envio retorna `201 Created`. O reenvio idêntico retorna `200 OK` com o registro original. Se o mesmo ID for enviado com outro tipo, a API retorna `409 Conflict`. O ID diferencia maiúsculas de minúsculas.

## Teste de integração

Com o LocalDB instalado, rode `dotnet test -c Release`. O teste aplica a migração em um banco temporário, envia dois pedidos simultâneos e verifica que só uma linha foi gravada.
