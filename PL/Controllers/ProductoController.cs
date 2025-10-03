using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace PL.Controllers
{
    public class ProductoController : Controller
    {
        private readonly BL.Categoria _categoria;
        private readonly BL.SubCategoria _subCategoria;
        private readonly BL.Producto _producto;
        private readonly IWebHostEnvironment _webHostEnvironment;
      
        public ProductoController(BL.Categoria categoria, BL.SubCategoria sub, BL.Producto producto, IWebHostEnvironment webHostEnvironment)
        {
            _categoria = categoria;
            _subCategoria = sub;
            _producto = producto;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            ML.Producto producto = new ML.Producto();
            producto.SubCategoria = new ML.SubCategoria();
            producto.SubCategoria.Categoria = new ML.Categoria();

            ML.Result result = new ML.Result();
            result = _categoria.GetAll();

            if (result.Correct)
            {
                producto.SubCategoria.Categoria.Categorias = result.Objects;
            }
            return View(producto);
        }
        [HttpGet]
        public IActionResult Delete(int IdProducto)
        {
            ML.Result result = _producto.Delete(IdProducto);
            if(result.Correct)
            {
                ViewBag.Correcto = "Se elimino correctamente el producto";
            }
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public JsonResult GetByIdCategoria(int IdCategoria)
        {
            ML.Result result = _subCategoria.GetByIdCategoria(IdCategoria);
            return Json(result);
        }
        [HttpGet]
        public JsonResult GetByIdSubCategoria(int IdSubcategoria)
        {
            ML.Result result = _producto.GetByIdSubCategoria(IdSubcategoria);
            return Json(result);
        }


        [HttpGet]
        public IActionResult Formulario(int? IdProducto)
        {
            ML.Producto producto = new ML.Producto();
            producto.SubCategoria = new ML.SubCategoria();
            producto.SubCategoria.Categoria = new ML.Categoria();

            //DDL Ctegoria
            ML.Result resultCategoria = _categoria.GetAll(); 

            if(resultCategoria.Correct == true)
            {
                producto.SubCategoria.Categoria.Categorias = resultCategoria.Objects;
            }

            if(IdProducto > 0)
            {
                ML.Result result = _producto.GetById(IdProducto.Value);

                if(result.Correct == true)
                {
                    producto = (ML.Producto)result.Object;
                    producto.SubCategoria.Categoria.Categorias = resultCategoria.Objects;

                    ML.Result resultSubCategoria = _subCategoria.GetByIdCategoria(producto.SubCategoria.Categoria.IdCategoria);

                    producto.SubCategoria.SubCategorias = resultSubCategoria.Objects;
                }
            }
            return View(producto);
        }


        [HttpPost]
        public IActionResult Formulario(ML.Producto producto,  IFormFile imgUsuarioInput)
        {
            ML.Result result =new ML.Result();
            ML.Result resultCategoria = _categoria.GetAll();
            ML.Result resultSubCategoria = _subCategoria.GetByIdCategoria(producto.SubCategoria.Categoria.IdCategoria);


            if(imgUsuarioInput !=null && imgUsuarioInput.Length >0)
            {
                MemoryStream target = new MemoryStream();
                imgUsuarioInput.CopyTo(target);
                byte[] data = target.ToArray();
                producto.Imagen = data;
            }
            else
            {
                string webRootPath = _webHostEnvironment.WebRootPath;
                string contentRootParh = _webHostEnvironment.ContentRootPath;

                string path = "";
                path = Path.Combine(contentRootParh, "wwwroot", "Imagenes", "default.png");
                byte[] data = System.IO.File.ReadAllBytes(path);
                producto.Imagen = data;
            }
            if(producto.IdProducto == 0) ///Agrega
            {
                result = _producto.AddProducto(producto);
                if (result.Correct)
                {
                    return RedirectToAction("GetAll");
                }
            }
            else
            {
                //el producto ya tiene Id actualiza
                result = _producto.Update(producto);
                if(result.Correct)
                {
                   return  RedirectToAction("GetAll");
                }
            }
            
            return View(producto);
        }
    }
}
