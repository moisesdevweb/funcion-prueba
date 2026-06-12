using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FuncionPrueba;

public class HttpExample
{
    private readonly ILogger<HttpExample> _logger;

    public HttpExample(ILogger<HttpExample> logger)
    {
        _logger = logger;
    }

    // Se accede en: https://<tu-app>.azurewebsites.net/api/HttpExample
    // Puedes pasar un nombre con ?name=Moises
    [Function("HttpExample")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("Llego una peticion HTTP a la funcion HttpExample.");

        string? name = req.Query["name"];

        string message = string.IsNullOrWhiteSpace(name)
            ? "Tu Azure Function esta corriendo correctamente. Todo OK!"
            : $"Hola, {name}! Tu Azure Function esta corriendo correctamente.";

        return new OkObjectResult(message);
    }
}
