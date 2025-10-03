using System;
using System.Collections.Generic;

namespace DL;

public partial class Sucursal
{
    public byte IdSucursal { get; set; }

    public string Nombre { get; set; } = null!;

    public string Latitud { get; set; } = null!;

    public string Longitud { get; set; } = null!;

    public virtual ICollection<ProductoSucursal> ProductoSucursals { get; set; } = new List<ProductoSucursal>();
}
