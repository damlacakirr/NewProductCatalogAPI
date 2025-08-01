using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Domain.Entities
{
    public class Brand
    {
        public int Id { get; set; } // Primary key
        public string Name { get; set; } = string.Empty;

        // Navigation Property: bir markanın birden çok ürünü olabilir
  
    }
}

