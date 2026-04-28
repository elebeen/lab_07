using System;
using System.Collections.Generic;

namespace lab_07.Models;

/// <summary>
/// Cabecera de los pedidos realizados
/// </summary>
public partial class Pedido
{
    public int IdPedido { get; set; }

    public int IdCliente { get; set; }

    public DateTime? FechaPedido { get; set; }

    public string? Estado { get; set; }

    public decimal? Total { get; set; }

    public virtual ICollection<DetallesPedido> DetallesPedidos { get; set; } = new List<DetallesPedido>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
