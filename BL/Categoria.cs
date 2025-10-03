using DL;
using Microsoft.EntityFrameworkCore;

namespace BL
{

    public class Categoria
    {
        private readonly VbarrientosGestionySeguimientoDePaquetesContext _context;

        public Categoria(VbarrientosGestionySeguimientoDePaquetesContext context)
        {
            _context = context;
        }

        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            try
            {

                var query = _context.Categoria.FromSqlRaw($"GetAllCategorias").AsEnumerable().ToList();
                if (query.Count > 0)
                {
                    result.Objects = new List<object>();
                    foreach (var item in query)
                    {

                        ML.Categoria categoria = new ML.Categoria();
                        categoria.IdCategoria =   item.IdCategoria;
                        categoria.Nombre = item.Nombre;   

                        result.Objects.Add(categoria);
                    }
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron Categorias";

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
