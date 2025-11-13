using OrderService.Api.Infrastructure.Notification;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
var notifyBase = builder.Configuration.GetValue<string>("NotificationService:BaseUrl")
                 ?? "http://localhost:5001";

builder.Services.AddHttpClient<INotificationClient, NotificationClient>(client =>
{
    client.BaseAddress = new Uri(notifyBase);
})
.AddTransientHttpErrorPolicy(p =>
    p.WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
