using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    public class ProductoStockController : Controller
    {
        private readonly BL.Sucursal _sucursal;
        private readonly BL.ProductoSucursal _productoSucursal;
        public ProductoStockController(BL.Sucursal sucursal, BL.ProductoSucursal productoSucursal)
        {
            _sucursal = sucursal;
            _productoSucursal = productoSucursal;
        }
        [HttpGet]
        public IActionResult ProductoStockGetAll()
        {
            ML.Sucursal sucursal = new ML.Sucursal();
            ML.Result result = _sucursal.GetAll();
            if (result.Correct)
            {
                sucursal.Sucursales = result.Objects;
            }
            return View(sucursal);
        }
        [HttpPost]
        public JsonResult ProductoStockGetAll(int IdSucursal)
        {
            ML.Result result = _productoSucursal.GetByIdSucursal(IdSucursal);
            if (result.Correct)
            {
               return Json(result);
            }
            else
            {
                return Json(new
                {
                    correct = false,
                    objects = new List<object>()
                });
            }
        }
        [HttpPost]
        public JsonResult ProductoSucursalUpdate(int IdProductoSucursal, int stock)
        {
            ML.Result result = _productoSucursal.StockUpdate(IdProductoSucursal, stock);
            if (result.Correct)
            {
                return Json(new { correct = true, message = "Stock actualizado correctamente" });
            }
            else
            {
                return Json(new { correct = false, message = "Error al actualizar el stock" });
            }
        }
    }
}
