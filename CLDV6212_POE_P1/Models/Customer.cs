using System.ComponentModel.DataAnnotations;

namespace CLDV6212_POE_P1.Models
{
    public class Customer
    {
        [Key] public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string ShippingAddress { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }

        public List<Order> Orders { get; set; }

    }
}
