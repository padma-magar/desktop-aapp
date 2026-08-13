using System;

namespace Inventory_Management_System.Models
{
    public class InventoryItem
    {
        public int id { get; set; }
        public string type_of { get; set; }
        public int count_of { get; set; }
        public string supplier { get; set; }
        public int price { get; set; }
        public DateTime created_at { get; set; }
    }
}
