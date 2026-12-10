using Strata.Operations.Liveness;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapLiveness();
app.Run();
