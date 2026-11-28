using App;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls($"http://0.0.0.0:{Environment.GetEnvironmentVariable("PORT") ?? "8000"}");
builder.Services.AddSingleton<ItemService>();

var app = builder.Build();

app.MapApi();
app.Run();

public partial class Program;
