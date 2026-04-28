namespace lab_07.Models.Dtos;

public class CreateProductoDto
{
    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public string? Categoria { get; set; }
}