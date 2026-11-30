var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("<h1>cloudploy-matrix-dotnet</h1>", "text/html"));
app.MapGet("/health", () => "ok");

app.Run();
