using Microsoft.AspNetCore.Mvc;
using espacioProductos;


[ApiController]
[Route("[controller]")]
public class ProductosController : ControllerBase
{
    private ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }

    [HttpPost("AltaProducto")]
    public ActionResult<string> AltaProducto(Productos nuevoProducto)
    {
        productoRepository.Alta(nuevoProducto);
        return Ok("Producto dado de alta exitosamente");
    }

    [HttpGet("Productos")]
    public ActionResult<List<Productos>> GetProductos()
    {
        List<Productos> listProductos;
        listProductos = productoRepository.GetAll();
        return Ok(listProductos);
    }

    [HttpDelete("BajaProducto")]
    public ActionResult<string> BajaProducto(int id)
    {
        int resultado = productoRepository.Baja(id);
        if (resultado == 0)
        {
            return NotFound("No se encontró el producto");
        }
        else
        {
            return Ok("Producto dado de baja exitosamente");
        }
    }

    [HttpPut("ModificarProducto")]
    public ActionResult<string> ModificarProducto(int id, Productos producto)
    {
        int resultado = productoRepository.ModificarProducto(id, producto);
        if (resultado == 0)
        {
            return NotFound("No se encontró el producto");
        }
        else
        {
            return Ok("Producto modificado exitosamente");
        }
    }

    [HttpGet("Detalles")]
    public ActionResult<Productos> Detalles(int id)
    {
        Productos producto = productoRepository.Detalles(id);
        if (producto == null)
        {
            return NotFound("No se encontró el producto");
        }
        else
        {
            return Ok(producto);
        }
    }
}
