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
    public class SupabaseHelper
    {
        private string SupabaseUrl { get; set; }
        private string SupabaseKey { get; set; }
        private HttpClient httpClient;

        public SupabaseHelper(string supabaseUrl, string supabaseKey)
        {
            SupabaseUrl = supabaseUrl;
            SupabaseKey = supabaseKey;
            
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("apikey", supabaseKey);
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {supabaseKey}");
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<T> GetAsync<T>(string table, string filter = null) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?select=*";
                if (!string.IsNullOrEmpty(filter))
                    url += $"&{filter}";

                var response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<T>(content);
                }
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get Error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<T>> GetListAsync<T>(string table, string filter = null) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?select=*";
                if (!string.IsNullOrEmpty(filter))
                    url += $"&{filter}";

                var response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<T>>(content);
                }
                return new List<T>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetList Error: {ex.Message}");
                return new List<T>();
            }
        }

        public async Task<bool> InsertAsync<T>(string table, T obj) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}";
                var json = JsonConvert.SerializeObject(obj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Insert Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateAsync<T>(string table, int id, T obj) where T : class
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?id=eq.{id}";
                var json = JsonConvert.SerializeObject(obj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PatchAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string table, int id)
        {
            try
            {
                string url = $"{SupabaseUrl}/rest/v1/{table}?id=eq.{id}";
                var response = await httpClient.DeleteAsync(url);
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
