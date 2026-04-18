using Microsoft.AspNetCore.Mvc;
using SupermercadoApis.Models;
using SupermercadoApis.Services;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly InventarioService _service = new InventarioService();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_service.ObtenerProductos());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Producto producto)
    {
        if (producto.Precio <= 0)
            return BadRequest("El precio debe ser mayor a 0");

        if (producto.Stock < 0)
            return BadRequest("El stock no puede ser negativo");

        var productos = _service.ObtenerProductos();
        producto.Id = productos.Count > 0 ? productos.Max(p => p.Id) + 1 : 1;

        productos.Add(producto);
        _service.GuardarProductos(productos);

        return Ok(producto);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var productos = _service.ObtenerProductos();
        var producto = productos.FirstOrDefault(p => p.Id == id);

        if (producto == null)
            return NotFound("Producto no encontrado");

        return Ok(producto);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Producto productoActualizado)
    {
        var productos = _service.ObtenerProductos();
        var producto = productos.FirstOrDefault(p => p.Id == id);

        if (producto == null)
            return NotFound("Producto no encontrado");

        // actualizar campos
        producto.Nombre = productoActualizado.Nombre;
        producto.Categoria = productoActualizado.Categoria;
        producto.Descripcion = productoActualizado.Descripcion;
        producto.Precio = productoActualizado.Precio;
        producto.Stock = productoActualizado.Stock;
        producto.FechaVencimiento = productoActualizado.FechaVencimiento;

        _service.GuardarProductos(productos);

        return Ok(producto);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var productos = _service.ObtenerProductos();
        var producto = productos.FirstOrDefault(p => p.Id == id);

        if (producto == null)
            return NotFound("Producto no encontrado");

        productos.Remove(producto);
        _service.GuardarProductos(productos);

        return Ok("Producto eliminado correctamente");
    }


}

