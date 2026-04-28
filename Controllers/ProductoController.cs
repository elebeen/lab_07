using Microsoft.AspNetCore.Mvc;
using lab_07.Models.Dtos;
using lab_07.Repositories;
using lab_07.Models;

namespace lab_07.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductoController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    
    public ProductoController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    [HttpPost]
    public IActionResult CreateProduct([FromBody] CreateProductoDto product)
    {
        var p = new Producto()
        {
            NombreProducto = product.NombreProducto,
            Descripcion = product.Descripcion,
            Precio = product.Precio,
            Stock = product.Stock,
            Categoria = product.Categoria,
        };
        
        _unitOfWork.Repository<Producto>().Add(p);
        return Ok(new { message = "Producto creado exitosamente." });
    }
}