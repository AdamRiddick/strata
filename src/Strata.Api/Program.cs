using Strata.Dispatch.MediatR;
using Strata.Operations.Liveness;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddStrataDispatch();

var app = builder.Build();
app.MapLiveness();
app.Run();
