using BuildingBlocks.Web;

var builder = WebApplication.CreateBuilder(args);

// --- SERVICES ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Đơn giản nhất cho thực tập sinh

// Cấu hình dùng chung từ BuildingBlocks
builder.Services.AddCorsFromConfig(builder.Configuration);
builder.Services.AddHealthChecks(); // Cấu hình HealthCheck cơ bản

var app = builder.Build();

// --- PIPELINE ---
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Default");
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health"); // Endpoint kiểm tra nhanh

app.Run();
