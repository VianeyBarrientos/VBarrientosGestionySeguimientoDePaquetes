using System;
using System.Collections.Generic;

namespace DL;

public partial class ProductoSucursal
{
    public int IdProductoSucursal { get; set; }

    public int IdProducto { get; set; }

    public byte IdSucursal { get; set; }

    public int? Stock { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Sucursal IdSucursalNavigation { get; set; } = null!;
}
