using OrderService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register a named HttpClient
builder.Services.AddHttpClient("ProductMs", client =>
{
    client.BaseAddress = new Uri("http://localhost:5092/"); // ProductService URL
});

// Register ProductApiClient so DI can inject it
builder.Services.AddScoped<ProductApiClient>();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
