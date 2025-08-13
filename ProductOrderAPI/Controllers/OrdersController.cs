using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductOrderAPI.Models;

namespace ProductOrderAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private static List<Order> _orders = new List<Order>();
        private static int _nextOrderId = 1;
        
        private static List<Product> _products = ProductsController.ProductsList;

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = _products.FirstOrDefault(p => p.Id == order.ProductId);
            if (product == null)
                return NotFound($"Produk dengan ID {order.ProductId} tidak ditemukan.");

            if (product.Stock < order.Quantity)
                return BadRequest(new { message = "Stock tidak mencukupi" });

            
            product.Stock -= order.Quantity;

            order.Id = _nextOrderId++;
            _orders.Add(order);

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            return Ok(_orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound();
            return Ok(order);
        }
    }
}
