using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Models
{
    internal class ProductRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Warehouse { get; set; }
        public string Quantity { get; set; }
        public string Status { get; set; }
    }
}
