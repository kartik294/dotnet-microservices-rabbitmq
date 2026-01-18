var builder = WebApplication.CreateBuilder(args);

// 🔥 REQUIRED for Controllers
builder.Services.AddControllers();

// 🔥 Required for HttpClient injection
builder.Services.AddHttpClient();

// Swagger (optional but useful)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

// 🔥 REQUIRED to map controllers
app.MapControllers();

app.Run();
