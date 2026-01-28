using Consul;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// Configurar Consul Client
builder.Services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(cfg =>
{
    var consulHost = builder.Configuration["Consul:Host"] ?? "consul";
    cfg.Address = new Uri($"http://{consulHost}:8500");
}));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "api-gateway" }));

// Verificar si Consul está disponible
async Task<bool> IsConsulAvailableAsync(IConsulClient consulClient)
{
    try
    {
        var leader = await consulClient.Status.Leader();
        return !string.IsNullOrEmpty(leader);
    }
    catch
    {
        return false;
    }
}

// Obtener instancia saludable de un servicio desde Consul
async Task<(string? host, int port, string? error)> GetServiceInstanceAsync(IConsulClient consulClient, string serviceName)
{
    // Primero verificar si Consul está disponible
    if (!await IsConsulAvailableAsync(consulClient))
    {
        return (null, 0, "Consul no está disponible. Service Discovery deshabilitado.");
    }
    
    var services = await consulClient.Health.Service(serviceName, tag: null, passingOnly: true);
    var instances = services.Response;
    
    if (instances == null || instances.Length == 0)
        return (null, 0, "No hay instancias saludables registradas en Consul");
    
    // Round robin simple (usar el primero disponible)
    var instance = instances[0];
    return (instance.Service.Address, instance.Service.Port, null);
}

// Función para hacer proxy de requests
async Task ProxyRequest(HttpContext context, IConsulClient consulClient, IHttpClientFactory httpClientFactory, string serviceName, string path)
{
    var (host, port, error) = await GetServiceInstanceAsync(consulClient, serviceName);
    
    if (host == null)
    {
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new { 
            error = $"Servicio '{serviceName}' no disponible", 
            message = error ?? "Error desconocido",
            consulStatus = error?.Contains("Consul") == true ? "offline" : "online"
        });
        return;
    }
    
    var client = httpClientFactory.CreateClient();
    var targetUri = $"http://{host}:{port}{path}";
    
    try
    {
        var requestMessage = new HttpRequestMessage
        {
            Method = new HttpMethod(context.Request.Method),
            RequestUri = new Uri(targetUri)
        };
        
        // Copiar headers
        foreach (var header in context.Request.Headers)
        {
            if (!header.Key.StartsWith("Host", StringComparison.OrdinalIgnoreCase))
            {
                requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
            }
        }
        
        // Copiar body si existe
        if (context.Request.ContentLength > 0)
        {
            requestMessage.Content = new StreamContent(context.Request.Body);
            if (context.Request.ContentType != null)
            {
                requestMessage.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(context.Request.ContentType.Split(';')[0]);
            }
        }
        
        var response = await client.SendAsync(requestMessage);
        
        context.Response.StatusCode = (int)response.StatusCode;
        
        // Copiar headers de respuesta
        foreach (var header in response.Headers)
        {
            context.Response.Headers[header.Key] = header.Value.ToArray();
        }
        foreach (var header in response.Content.Headers)
        {
            context.Response.Headers[header.Key] = header.Value.ToArray();
        }
        
        // Remover headers problemáticos
        context.Response.Headers.Remove("transfer-encoding");
        
        await response.Content.CopyToAsync(context.Response.Body);
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = StatusCodes.Status502BadGateway;
        await context.Response.WriteAsJsonAsync(new { error = "Error conectando al servicio", message = ex.Message });
    }
}

var consulClient = app.Services.GetRequiredService<IConsulClient>();
var httpClientFactory = app.Services.GetRequiredService<IHttpClientFactory>();

// Rutas para API Empresa
app.Map("/api/empresa/{**catch-all}", async (HttpContext context) =>
{
    await ProxyRequest(context, consulClient, httpClientFactory, "api-empresa", context.Request.Path + context.Request.QueryString);
});

app.Map("/api/empresa", async (HttpContext context) =>
{
    await ProxyRequest(context, consulClient, httpClientFactory, "api-empresa", context.Request.Path + context.Request.QueryString);
});

// Rutas para API Cliente
app.Map("/api/cliente/{**catch-all}", async (HttpContext context) =>
{
    await ProxyRequest(context, consulClient, httpClientFactory, "api-cliente", context.Request.Path + context.Request.QueryString);
});

app.Map("/api/cliente", async (HttpContext context) =>
{
    await ProxyRequest(context, consulClient, httpClientFactory, "api-cliente", context.Request.Path + context.Request.QueryString);
});

app.Run();
