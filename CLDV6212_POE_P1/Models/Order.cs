using System.ComponentModel.DataAnnotations;

namespace CLDV6212_POE_P1.Models
{
    public class Order
    {
        [Key] public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public DateTime TimeStamp { get; set; }

        public int CustomerId { get; set; }
        public int ProductId { get; set; }

        public Customer Customers { get; set; }
        public Product Products { get; set; }

    }
}
