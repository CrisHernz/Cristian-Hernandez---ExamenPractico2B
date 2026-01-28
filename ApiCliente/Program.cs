using Consul;
using System.Net;
using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar Consul Client
builder.Services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(cfg =>
{
    var consulHost = builder.Configuration["Consul:Host"] ?? "consul";
    cfg.Address = new Uri($"http://{consulHost}:8500");
}));

var app = builder.Build();

// Obtener IP real del contenedor
string GetLocalIPAddress()
{
    var host = Dns.GetHostEntry(Dns.GetHostName());
    foreach (var ip in host.AddressList)
    {
        if (ip.AddressFamily == AddressFamily.InterNetwork)
        {
            return ip.ToString();
        }
    }
    return "127.0.0.1";
}

// Registrar servicio en Consul
var consulClient = app.Services.GetRequiredService<IConsulClient>();
var serviceName = "api-cliente";
var serviceId = $"{serviceName}-{Guid.NewGuid()}";
var servicePort = 8085;
var serviceHost = GetLocalIPAddress();

Console.WriteLine($"Registrando servicio {serviceName} con IP: {serviceHost}:{servicePort}");

var registration = new AgentServiceRegistration
{
    ID = serviceId,
    Name = serviceName,
    Address = serviceHost,
    Port = servicePort,
    Check = new AgentServiceCheck
    {
        HTTP = $"http://{serviceHost}:{servicePort}/health",
        Interval = TimeSpan.FromSeconds(10),
        Timeout = TimeSpan.FromSeconds(5),
        DeregisterCriticalServiceAfter = TimeSpan.FromSeconds(30)
    }
};

consulClient.Agent.ServiceRegister(registration).Wait();

// Desregistrar al cerrar
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStopping.Register(() =>
{
    consulClient.Agent.ServiceDeregister(serviceId).Wait();
});

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "api-cliente" }));

app.Run();
