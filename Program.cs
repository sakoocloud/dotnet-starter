var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", () => "Hello from ASP.NET Core on SakooCloud!\n");
app.MapGet("/healthz", () => "ok\n");

app.Run();
