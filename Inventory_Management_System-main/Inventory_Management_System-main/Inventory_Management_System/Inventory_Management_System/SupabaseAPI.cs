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
    public class SupabaseAPI
    {
        private static readonly string SupabaseUrl = "https://tuqedvtzvpjszsogeamj.supabase.co";
        private static readonly string SupabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InR1cWVkdnR6dnBqc3pzb2dlYW1qIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODYzMzIyNzYsImV4cCI6MjEwMTkwODI3Nn0.oxYSuxtSIvuT6qzmgwZgaXX2llnkj4vsPdDfV90gHsg";
        private static readonly HttpClient httpClient = new HttpClient();

        static SupabaseAPI()
        {
            httpClient.DefaultRequestHeaders.Add("apikey", SupabaseKey);
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {SupabaseKey}");
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public static List<T> GetAll<T>(string table) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?select=*";
                var response = httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var content = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<List<T>>(content) ?? new List<T>();
                }
                return new List<T>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAll Error: {ex.Message}");
                return new List<T>();
            }
        }

        public static bool Insert<T>(string table, T obj) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}";
                var json = JsonConvert.SerializeObject(obj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PostAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Insert Error: {ex.Message}");
                return false;
            }
        }

        public static bool Update<T>(string table, int id, T obj) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?id=eq.{id}";
                var json = JsonConvert.SerializeObject(obj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PatchAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update Error: {ex.Message}");
                return false;
            }
        }

        public static bool Delete(string table, int id)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?id=eq.{id}";
                var response = httpClient.DeleteAsync(url).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete Error: {ex.Message}");
                return false;
            }
        }
    }
}
