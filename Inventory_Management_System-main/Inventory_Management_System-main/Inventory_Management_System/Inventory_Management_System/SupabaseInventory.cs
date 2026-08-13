using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Inventory_Management_System
{
    public class SupabaseInventory
    {
        private static readonly string SupabaseUrl = "https://tuqedvtzvpjszsogeamj.supabase.co";
        private static readonly string SupabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InR1cWVkdnR6dnBqc3pzb2dlYW1qIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODYzMzIyNzYsImV4cCI6MjEwMTkwODI3Nn0.oxYSuxtSIvuT6qzmgwZgaXX2llnkj4vsPdDfV90gHsg";
        private static readonly HttpClient httpClient = InitializeHttpClient();

        private static HttpClient InitializeHttpClient()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("apikey", SupabaseKey);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {SupabaseKey}");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public static List<InventoryItem> GetAllItems()
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Inventory?select=*";
                var response = httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var content = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<List<InventoryItem>>(content) ?? new List<InventoryItem>();
                }
                return new List<InventoryItem>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllItems Error: {ex.Message}");
                return new List<InventoryItem>();
            }
        }

        public static bool AddItem(InventoryItem item)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Inventory";
                var json = JsonConvert.SerializeObject(item);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PostAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddItem Error: {ex.Message}");
                return false;
            }
        }

        public static bool UpdateItem(int id, InventoryItem item)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Inventory?id=eq.{id}";
                var json = JsonConvert.SerializeObject(item);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PatchAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateItem Error: {ex.Message}");
                return false;
            }
        }

        public static bool DeleteItem(int id)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Inventory?id=eq.{id}";
                var response = httpClient.DeleteAsync(url).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteItem Error: {ex.Message}");
                return false;
            }
        }

        public static List<InventoryItem> SearchItems(string searchText)
        {
            var allItems = GetAllItems();
            return allItems.Where(i =>
                i.id.ToString().Contains(searchText) ||
                i.type_of.ToLower().Contains(searchText.ToLower()) ||
                i.count_of.ToString().Contains(searchText) ||
                i.supplier.ToLower().Contains(searchText.ToLower()) ||
                i.price.ToString().Contains(searchText)
            ).ToList();
        }
    }
}
