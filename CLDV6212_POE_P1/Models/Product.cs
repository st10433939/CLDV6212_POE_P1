using System.ComponentModel.DataAnnotations;

namespace CLDV6212_POE_P1.Models
{
    public class Product
    {
        [Key] public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCategory { get; set; }
        public double ProductPrice { get; set; }
        public int ProductStock { get; set; }

        public List<Order> Orders { get; set; }
    }
}
