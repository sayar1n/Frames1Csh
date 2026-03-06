using Frames1.Middleware;
using Frames1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true; // отключаем встроенную проверку
    });
builder.Services.AddSingleton<ItemStore, InMemoryItemStore>(); // хранилище

var app = builder.Build();

// Конвейер middleware: порядок важен!
app.UseMiddleware<RequestTimingMiddleware>();   // 1. замер времени
app.UseMiddleware<RequestLoggingMiddleware>();  // 2. логирование
app.UseMiddleware<ErrorHandlingMiddleware>();   // 3. обработка ошибок

app.UseRouting();
app.MapControllers();

app.Run();