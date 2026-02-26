var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

// 1️⃣ Error handling FIRST
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2️⃣ Authentication NEXT
app.UseMiddleware<AuthMiddleware>();

// 3️⃣ Logging LAST
app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();