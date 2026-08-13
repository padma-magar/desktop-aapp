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
    public class SupabaseUsers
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

        public static List<User> GetAllUsers()
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Users?select=*";
                var response = httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var content = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<List<User>>(content) ?? new List<User>();
                }
                return new List<User>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllUsers Error: {ex.Message}");
                return new List<User>();
            }
        }

        public static bool AddUser(string loginUser, string password)
        {
            try
            {
                var user = new User
                {
                    login_user = loginUser,
                    password_user = md5.hashPassword(password),
                    permission = false,
                    created_at = DateTime.Now
                };

                string url = $"{SupabaseUrl}/rest/v1/Users";
                var json = JsonConvert.SerializeObject(user);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PostAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddUser Error: {ex.Message}");
                return false;
            }
        }

        public static bool UpdateUserPermission(int id, bool permission)
        {
            try
            {
                var updateData = new { permission = permission };
                string url = $"{SupabaseUrl}/rest/v1/Users?id=eq.{id}";
                var json = JsonConvert.SerializeObject(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PatchAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateUserPermission Error: {ex.Message}");
                return false;
            }
        }

        public static bool DeleteUser(int id)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Users?id=eq.{id}";
                var response = httpClient.DeleteAsync(url).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteUser Error: {ex.Message}");
                return false;
            }
        }

        public static bool UserExists(string loginUser)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/Users?login_user=eq.{Uri.EscapeDataString(loginUser)}&select=*";
                var response = httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var content = response.Content.ReadAsStringAsync().Result;
                    var users = JsonConvert.DeserializeObject<List<User>>(content) ?? new List<User>();
                    return users.Count > 0;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UserExists Error: {ex.Message}");
                return false;
            }
        }

        public static List<User> AuthenticateUser(string loginUser, string password)
        {
            try
            {
                string passHash = md5.hashPassword(password);
                string url = $"{SupabaseUrl}/rest/v1/Users?login_user=eq.{Uri.EscapeDataString(loginUser)}&password_user=eq.{Uri.EscapeDataString(passHash)}&select=*";
                var response = httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var content = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<List<User>>(content) ?? new List<User>();
                }
                return new List<User>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AuthenticateUser Error: {ex.Message}");
                return new List<User>();
            }
        }
    }
}
