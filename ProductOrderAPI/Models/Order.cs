using System.ComponentModel.DataAnnotations;

namespace ProductOrderAPI.Models
{
    public class Order
    {
        public int Id { get; set; }

        
        public string CustomerName { get; set; } = string.Empty;

        
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity harus lebih dari 0")]
        public int Quantity { get; set; }
    }
}
