using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Lendei_Inmobiliaria.Model;

namespace Lendei_Inmobiliaria.Api
{
    public static class ApiClient
    {
        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri("https://lendei-backend.onrender.com")
        };

        public static async Task<string> LoginAsync(string email, string password)
        {
            var payload = new LoginRequest { email = email, password = password };
            var json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            var resp = await http.PostAsync("/auth/login", content);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Error {((int)resp.StatusCode)}: {body}");

            try
            {
                var obj = JsonSerializer.Deserialize<LoginResponse>(body, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (!string.IsNullOrWhiteSpace(obj?.token)) return obj.token;
            }
            catch { return body.Trim().Trim('"'); }
            return body.Trim().Trim('"');
        }

        public static async Task<UserDto> GetUserAsync(string jwt)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "/user");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

            using var resp = await http.SendAsync(req);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    throw new Exception("Sesión expirada o token inválido (401).");

                throw new Exception($"Error {(int)resp.StatusCode}: {body}");
            }

            var user = JsonSerializer.Deserialize<UserDto>(body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return user;
        }

        public static async Task<Client> SearchClientAsync(string jwt, string value)
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://lendei-backend.onrender.com");
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);
            string curp, nss;
            if (value.Length == 11)
            {
                nss = value;
                curp = string.Empty;
            }
            else
            {
                nss = string.Empty;
                curp = value;
            }
            var payload = new { nss = nss, curp = curp };
            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/searchClient", content);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error {response.StatusCode}: {body}");
            }
            var clientResult = System.Text.Json.JsonSerializer.Deserialize<Client>(
                body,
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return clientResult;
        }

        public static async Task<bool> CreateClientAsync(ClientDto clientData)
        {
            var json = JsonSerializer.Serialize(clientData);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            var resp = await http.PostAsync("/client", content);
            var body = await resp.Content.ReadAsStringAsync();

            if (resp.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                throw new Exception($"Error {(int)resp.StatusCode}: {body}");
            }
        }

        public static async Task<Client> UpdateClientAsync(string jwt, ClientDto clientData)
        {
            var json = JsonSerializer.Serialize(clientData);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var req = new HttpRequestMessage(HttpMethod.Post, "/updateClient");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
            req.Content = content;
            using var resp = await http.SendAsync(req);
            var body = await resp.Content.ReadAsStringAsync();

            if (resp.IsSuccessStatusCode)
            {
                var clientResult = JsonSerializer.Deserialize<Client>(body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return clientResult!;
            }
            else
            {
                throw new Exception($"Error {(int)resp.StatusCode}: {body}");
            }
        }
    }
}
