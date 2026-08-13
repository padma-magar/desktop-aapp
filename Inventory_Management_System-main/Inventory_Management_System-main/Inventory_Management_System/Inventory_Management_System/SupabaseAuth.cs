using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Inventory_Management_System
{
    public partial class NK_Form_Login_Supabase : Form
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

        public NK_Form_Login_Supabase()
        {
            // Placeholder - designer will initialize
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
                System.Diagnostics.Debug.WriteLine($"Auth Error: {ex.Message}");
                return new List<User>();
            }
        }
    }
}
