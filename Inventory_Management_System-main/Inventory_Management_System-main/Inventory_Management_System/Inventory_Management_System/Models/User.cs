using System;

namespace Inventory_Management_System.Models
{
    public class User
    {
        public int id { get; set; }
        public string login_user { get; set; }
        public string password_user { get; set; }
        public bool permission { get; set; }
        public DateTime created_at { get; set; }
    }
}
