using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SupermercadoRazor.Models;
using System.Text;
using System.Text.Json;

namespace SupermercadoRazor.Pages.Productos
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Producto Producto { get; set; } = new();

        public async Task OnGet(int id)
        {
            var client = new HttpClient();
            var json = await client.GetStringAsync($"http://localhost:5023/api/productos/{id}");

            Producto = JsonSerializer.Deserialize<Producto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }

        public async Task<IActionResult> OnPost()
        {
            var client = new HttpClient();

            var json = JsonSerializer.Serialize(Producto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PutAsync($"http://localhost:5023/api/productos/{Producto.Id}", content);

            return RedirectToPage("Index");
        }
    }
}