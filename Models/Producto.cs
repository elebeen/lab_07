using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace lab_07.Models;

/// <summary>
/// Catálogo de productos disponibles
/// </summary>
public partial class Producto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    [Required]
    public string? Categoria { get; set; }

    public virtual ICollection<DetallesPedido> DetallesPedidos { get; set; } = new List<DetallesPedido>();
}
