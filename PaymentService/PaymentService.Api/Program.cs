using PaymentService.Application;

var builder = WebApplication.CreateBuilder(args);

// Registrar Application (MediatR)
builder.Services.AddApplication();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();   // ← Esta línea es fundamental

app.Run();