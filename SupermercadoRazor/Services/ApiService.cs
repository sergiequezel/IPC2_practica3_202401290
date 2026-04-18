using System.Text.Json;
using SupermercadoRazor.Models;

namespace SupermercadoRazor.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Producto>> ObtenerProductos()
        {
            var response = await _http.GetAsync("http://localhost:5023/api/productos");
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<Producto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Producto>();
        }
    }
}