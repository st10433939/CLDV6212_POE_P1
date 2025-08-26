using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CLDV6212_POE_P1.Models;

namespace CLDV6212_POE_P1.Data
{
    public class CLDV6212_POE_P1Context : DbContext
    {
        public CLDV6212_POE_P1Context (DbContextOptions<CLDV6212_POE_P1Context> options)
            : base(options)
        {
        }

        public DbSet<CLDV6212_POE_P1.Models.Customer> Customer { get; set; } = default!;
        public DbSet<CLDV6212_POE_P1.Models.Product> Product { get; set; } = default!;
        public DbSet<CLDV6212_POE_P1.Models.Order> Order { get; set; } = default!;
    }
}
