using DL;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Producto
    {
        private readonly VbarrientosGestionySeguimientoDePaquetesContext _context;

        public Producto(VbarrientosGestionySeguimientoDePaquetesContext context)
        {
            _context = context;
        }

        public ML.Result GetByIdSubCategoria(int IdSubCategoria)
        {
            ML.Result result = new ML.Result();
            try
            {
                var query = _context.ProductoDTO.FromSqlRaw($"GetByIdSubCategoria'{IdSubCategoria}'").AsEnumerable().ToList();

                if (query.Count() > 0)
                {
                    result.Objects = new List<object>();
                    foreach (var item in query)
                    {
                        ML.Producto producto = new ML.Producto();
                        producto.IdProducto = item.IdProducto;
                        producto.Nombre = item.Nombre;
                        producto.Descripcion = item.Descripcion;
                        producto.Precio = item.Precio;
                        producto.Imagen = item.Imagen;
                        producto.SubCategoria = new ML.SubCategoria();
                        producto.SubCategoria.IdSubCategoria = item.IdSubCategoria;

                        result.Objects.Add(producto);

                    }
                    result.Correct = true;
                }
            }catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }
        public ML.Result AddProducto(ML.Producto producto)
        {
            ML.Result result = new ML.Result();
            try
            {
                var rowsAffected = _context.Database.ExecuteSqlRaw("Exec AddProducto @Nombre,@Descripcion,@Precio,@Imagen,@IdSubCategoria",
                    new SqlParameter("@Nombre",producto.Nombre),
                    new SqlParameter("@Descripcion",producto.Descripcion),
                    new SqlParameter("@Precio", producto.Precio),
                    new SqlParameter("@Imagen", producto.Imagen),
                    new SqlParameter("@IdSubCategoria", producto.SubCategoria.IdSubCategoria));

                if(rowsAffected > 0)
                {
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Ocurrio un error al insertar el producto";
                }
            }catch(Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }

        public ML.Result Delete(int IdProducto)
        {
            ML.Result result = new ML.Result();
            try
            {
                var rowsAffected = _context.Database.ExecuteSqlRaw("EXEC ProductoDelete @IdProducto",
                    new SqlParameter("@IdProducto", IdProducto));
                if(rowsAffected > 0)
                {
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se pudo eliminar el producto";
                }

            }
            catch(Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
        public ML.Result GetById(int IdProducto)
        {
            ML.Result result = new ML.Result();
            try
            {
                var query = _context.ProductoGetDTO.FromSqlRaw($"GetById'{IdProducto}'").AsEnumerable().SingleOrDefault();

                if(query != null)
                {
                    ML.Producto producto = new ML.Producto();
                    producto.IdProducto = query.IdProducto;
                    producto.Nombre = query.Nombre;
                    producto.Descripcion = query.Descripcion;
                    producto.Precio = query.Precio;
                    producto.Imagen = query.Imagen;
                    producto.SubCategoria = new ML.SubCategoria();
                    producto.SubCategoria.IdSubCategoria = query.IdSubCategoria;
                    producto.SubCategoria.Categoria = new ML.Categoria();
                    producto.SubCategoria.Categoria.IdCategoria = query.IdCategoria;

                    result.Object = producto;
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "El registro no fue encontrado";
                }
            }catch(Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public ML.Result Update(ML.Producto producto)
        {
            ML.Result result = new ML.Result();
            try
            {
                var rowsAffected = _context.Database.ExecuteSql($"UpdateProducto {producto.IdProducto},{producto.Nombre},{producto.Descripcion},{producto.Precio},{producto.Imagen}");
                if(rowsAffected > 0)
                {
                    result.Correct = true;

                }
                else
                {
                    result.ErrorMessage = "No se puedo actuaizar el registro";
                    result.Correct = false;
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }
    }
}
