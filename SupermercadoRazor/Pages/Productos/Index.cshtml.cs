using Microsoft.AspNetCore.Mvc.RazorPages;
using SupermercadoRazor.Models;
using SupermercadoRazor.Services;
using Microsoft.AspNetCore.Mvc;

namespace SupermercadoRazor.Pages.Productos
{
    public class IndexModel : PageModel
    {
        private readonly ApiService _api;

        public List<Producto> Productos { get; set; } = new();

        public IndexModel(ApiService api)
        {
            _api = api;
        }

        public async Task OnGet()
        {
            Productos = await _api.ObtenerProductos();
        }

        public async Task<IActionResult> OnPostDelete(int id)
        {
            var client = new HttpClient();
            await client.DeleteAsync($"http://localhost:5023/api/productos/{id}");

            return RedirectToPage();
        }
    }
}