using System.Text.Json;
using SupermercadoApis.Models;

namespace SupermercadoApis.Services
{
    public class InventarioService
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "inventario.json");

        public List<Producto> ObtenerProductos()
        {
            if (!File.Exists(_filePath))
                return new List<Producto>();

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Producto>>(json) ?? new List<Producto>();
        }

        public void GuardarProductos(List<Producto> productos)
        {
            var json = JsonSerializer.Serialize(productos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}