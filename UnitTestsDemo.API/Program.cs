using UnitTestsDemo.API.Orders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpClient<IExchangeRateProvider, FrankfurterExchangeRateProvider>();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IOrderLog, FileOrderLog>();
builder.Services.AddSingleton<IOrderPublisher, KafkaOrderPublisher>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/orders", async (PlaceOrderRequest request, OrderService orders) =>
{
    var order = await orders.PlaceOrder(request);
    return Results.Created($"/orders/{order.Id}", order);
});

app.MapGet("/orders/{id:guid}", (Guid id, OrderService orders) =>
    orders.Get(id) is { } order ? Results.Ok(order) : Results.NotFound());

app.Run();

// Sprístupní Program testovaciemu projektu (WebApplicationFactory).
public partial class Program;
