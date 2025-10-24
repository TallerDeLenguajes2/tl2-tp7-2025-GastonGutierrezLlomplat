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
}
