using DL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class SubCategoria
    {
        private readonly VbarrientosGestionySeguimientoDePaquetesContext _contex;

        public SubCategoria(VbarrientosGestionySeguimientoDePaquetesContext context)
        {
            _contex = context;
        }

        public ML.Result GetByIdCategoria(int IdCategoria)
        {
            ML.Result result = new ML.Result();
            try
            {
                var query = _contex.SubCategoriaDTO.FromSqlRaw($"GetByIdCategoria'{IdCategoria}'").AsEnumerable().ToList();
                if(query.Count > 0)
                {
                    result.Objects = new List<object>();
                    foreach(var item in query)
                    {
                        ML.SubCategoria subCategoria = new ML.SubCategoria();
                        subCategoria.IdSubCategoria = item.IdSubCategoria;
                        subCategoria.Nombre = item.Nombre;
                        subCategoria.Categoria = new ML.Categoria();
                        subCategoria.Categoria.IdCategoria = item.IdCategoria;

                        result.Objects.Add(subCategoria);
                    }
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontraron datos en SubCategoria";
                }

            }catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            return result;
        }
    }
}
