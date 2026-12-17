using Nomad.Api;
using Nomad.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.AddNomadDatabase();

var app = builder.Build();
await app.MigrateNomadDatabaseAsync();

app.MapHealthEndpoints();
app.MapAccountEndpoints();

app.Run();
