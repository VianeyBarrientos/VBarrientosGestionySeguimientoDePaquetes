using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class ProductoStockDTO
    {
        public byte[]? Imagen { get; set; }

        public string? ProductoNombre { get; set; }

        public string? SucursalNombre { get; set; }

        public int Stock { get; set; }
        public int IdProductoSucursal { get; set; }
    }
}
