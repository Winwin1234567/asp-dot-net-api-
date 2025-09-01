

var builder = WebApplication.CreateBuilder(args);

// Enable controllers
builder.Services.AddControllers();

// Use minimal API OpenAPI explorer
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();   // instead of UseSwagger + UseSwaggerUI
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();   // 👈 needed to use ProductsController

app.Run();
