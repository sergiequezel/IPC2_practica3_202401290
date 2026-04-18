using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SupermercadoRazor.Models;
using System.Text;
using System.Text.Json;

namespace SupermercadoRazor.Pages.Productos
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Producto Producto { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPost()
        {
            var client = new HttpClient();

            var json = JsonSerializer.Serialize(Producto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("http://localhost:5023/api/productos", content);

            if (response.IsSuccessStatusCode)
                return RedirectToPage("Index");

            return Page();
        }
    }
}