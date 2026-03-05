using BuildingBlocks.Security;
using BuildingBlocks.Web;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Ensure the application points to the target Ocelot configurations seamlessly
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// --- SERVICES ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithBearer();
builder.Services.AddJwtAuthenticationFromEnv(builder.Configuration);

// Shared configuration from BuildingBlocks
builder.Services.AddCorsFromConfig(builder.Configuration);
builder.Services.AddHealthChecks();

// Integrate Ocelot Gateway Routing Setup
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// --- PIPELINE ---
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Default");

app.UseAuthentication();
app.UseAuthorization();

// Setup Ocelot Route pipeline
app.UseOcelot().Wait();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
