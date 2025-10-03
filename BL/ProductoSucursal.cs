using DL;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class ProductoSucursal
    {
        private readonly VbarrientosGestionySeguimientoDePaquetesContext _context;
        public ProductoSucursal(VbarrientosGestionySeguimientoDePaquetesContext context)
        {
            _context = context;
        }
        public ML.Result GetByIdSucursal(int IdSucursal)
        {
            ML.Result result = new ML.Result();
            try
            {
                var query = _context.ProductoStockDTO.FromSqlRaw($"ProductoSucursalGetByIdSucursal '{IdSucursal}'").AsEnumerable().ToList();

                if(query.Count > 0)
                {
                    result.Objects = new List<object>();
                    foreach(var item in query)
                    {
                        ML.ProductoSucursal productoSucursal = new ML.ProductoSucursal();
                        productoSucursal.Producto  = new ML.Producto(); 
                        productoSucursal.Producto.Imagen = item.Imagen;
                        productoSucursal.Producto.Nombre = item.ProductoNombre;
                        productoSucursal.Sucursal = new ML.Sucursal();
                        productoSucursal.Sucursal.Nombre = item.SucursalNombre;
                        productoSucursal.Stock = item.Stock;
                        productoSucursal.IdProductoSucursal = item.IdProductoSucursal;
                        
                        result.Objects.Add(productoSucursal);
                    }
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se pudieron obtener los registros";
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Correct = false;
                result.Ex = ex;
            }

            return result;
        }
        public ML.Result StockUpdate (int IdProductoSucursal, int stock)
        {
            ML.Result result = new ML.Result();
            try
            {
                var rowsAffected = _context.Database.ExecuteSqlRaw("Exec StockSucursalUpdate @IdProductoSucursal,@stock",
                     new SqlParameter("@IdProductoSucursal", IdProductoSucursal),
                    new SqlParameter("@stock", stock));

                if(rowsAffected > 0)
                {
                    result.Correct = true;
                    
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No fue posible actualizar el Stock";
                }

            }catch(Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;

        }
    }

}
