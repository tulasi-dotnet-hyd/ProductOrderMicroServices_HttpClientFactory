using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private static List<Order> Orders = new List<Order>();
    private readonly ProductApiClient _productApiClient;

    public OrdersController(ProductApiClient productApiClient)
    {
        _productApiClient = productApiClient;
    }

    [HttpGet]
    public ActionResult<List<Order>> GetAll()
    {
        return Orders;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] Order order)
    {
        var product = await _productApiClient.GetProductByIdAsync(order.ProductId);
        if (product == null) return BadRequest("Product not found");

        order.TotalPrice = order.Quantity * product.Price;
        order.Id = Orders.Count > 0 ? Orders.Max(o => o.Id) + 1 : 1;
        Orders.Add(order);

        return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
    }
}
