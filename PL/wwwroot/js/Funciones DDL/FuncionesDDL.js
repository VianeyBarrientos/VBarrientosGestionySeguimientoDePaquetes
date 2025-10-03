
function FillSubCategoria() {
    $(document).ready(function () {
        $("#ddlCategoria option:first").val("0");
    });

    var ddlidCategoria = $("#ddlCategoria").val();
    $.ajax({
        url: subCategoria,
        method: 'GET',
        data: { IdCategoria: ddlidCategoria },
        success: function (result) {
            if (result.correct) {
                $("#ddlSubCategoria").empty();
                $("#ddlSubCategoria").append('<option value ="0">' + 'Selecciona una SubCategoria' + '</option>');
                $.each(result.objects, function (i, subCategoria) {
                    $("#ddlSubCategoria").append(
                        `<option value= "${subCategoria.idSubCategoria}">${subCategoria.nombre} </option>`);
                });
            } else {
                alert("No se encontraron datos de la Subcategoria");
            }
        },
        error: function (ex) {
            alert('Fail' + ex)
        }
    });
}

function GetProductos() {
    var ddlIdSubCategoria = $("#ddlSubCategoria").val();
    $.ajax({
        url: producto,
        method: 'GET',
        data: { IdSubCategoria: ddlIdSubCategoria },
        success: function (result) {
            if (result.correct) {
                let contenedor = $("#ContenedorCards");
                contenedor.empty();
                $.each(result.objects, function (i, producto) {
                    let imagensrc = "";
                    if (producto.imagen && producto.imagen.trim() !== "") {
                        imagensrc = `data:image/png;base64,${producto.imagen}`;
                    } else {
                        imagensrc = "/Imagenes/default.png";
                    }
                    console.log("Producto:", producto);
                    let cards = `
                                <div class="col-sm-3 mb-2 mt-3 d-flex">
                                  <div class="card h-100 d-flex flex-column" style="width: 16rem; min-height: 28rem;">
                                      <img src="${imagensrc}" class="card-img-top img-fluid" alt="${producto.nombre} " style="height: 180px; object-fit: cover;">
                                      <div class="card-body d-flex flex-column">
                                         <h5 class="card-title">${producto.nombre}</h5>
                                         <p class="card-text"><strong>Descripción:</strong> ${producto.descripcion}</p>
                                       
                                         <div class="mt-auto d-flex justify-content-between">
                                            <button class="btn btn-warning btn-sm"
                                               onclick="window.location.href = formulario + '?IdProducto=' + ${producto.idProducto};">
                                               <i class="bi bi-pencil-square"></i> Editar
                                            </button>
                                            <button class="btn btn-danger btn-sm" 
                                               onclick="if (confirm('¿Seguro que deseas eliminar este producto?')) {window.location.href = productoDelete + '?IdProducto=' + ${producto.idProducto};}">
                                               <i class="bi bi-trash3"></i>
                                            </button>
                                         </div>
                                      </div>
                                   </div>
                                </div>`;


                    contenedor.append(cards);
                });

            } else {
                alert("No se encontraron datos");
            }
        },
    });
}

function ValidarImagen(event) {
    var fileInput = event.target;//Obtiene el archivo del input
    var file = fileInput.files;// obtiene el archivo cargado
    if (file.length == 0) {// verificaamos si hay archivo cargado o no
        alert("No se ha cargado una imagen");
        return false;
    }

    var filename = file[0].name;//optenemos el nombre del archivo y su extencion
    var extencion = filename.substr(filename.lastIndexOf(".")).toLowerCase(); //cambia la extencion a minusculas
    var archivoPermitido = /(\.jpg|\.jpeg|\.png)$/i;

    if (!archivoPermitido.test(extencion)) {
        alert("Archivo inválido. Solo se permiten imágenes con extensión JPG, JPEG o PNG.");
        fileInput.value = ""; // Limpia el input si el archivo no es válido
        return false;
    }
    return true;
}


function PrevisualizarImagen(event) {
    if (!ValidarImagen(event)) {
        return;
    }
    var output = document.getElementById('imgUsuario');
    output.src = URL.createObjectURL(event.target.files[0]);
    output.onload = function () {
        URL.revokeObjectURL(output.src)
    }
}


function LimpiarDDL() {
    $("#ddlCategoria").empty().append('<option value="0">Seleccione una categoría</option>');

    $("#ddlSubCategoria").empty();
    $("#ddlSubCategoria").append('<option value ="0">' + 'Selecciona una SubCategoria' + '</option>');
}

function productoStock() {
    let ddlidSucursal = $("#ddlSucursal").val();
    $.ajax({
        url: endPoint,
        method: 'POST',
        data: { IdSucursal: ddlidSucursal },
        success: function (result) {
            console.log(result);
            if (result.correct) {
                let contenedor = $("#tablaProductos");
                contenedor.empty();

                let tabla = `<table class="table table-bordered table-hover">
                                <thead class="table-dark">
                                    <tr>
                                        <th>Editar</th>
                                        <th>Imagen</th>
                                        <th>Nombre</th>
                                        <th>Stock</th>
                                        <th>Sucursal</th> 
                                        <th>Guardar</th> 
                                    </tr>
                                </thead>
                                <tbody>`;

                $.each(result.objects, function (i, item) {
                    let producto = item.producto; 
                    let imagensrc = producto.imagen && producto.imagen.trim() !== ""
                        ? `data:image/png;base64,${producto.imagen}`
                        : "/Imagenes/default.png";

                    tabla += `<tr>
                <td>  <button class="btn btn-warning btn-editar modo-editar">Editar</button></td>
                <td><img src="${imagensrc}" alt="Imagen de ${producto.nombre}" width="80" height="80"/></td>
                <td>${producto.nombre}</td>
                <td >
                 <input type="text"
                       class="form-control text-center"
                       value="${item.stock}" 
                       data-id="${item.idProductoSucursal}" id="inputStock" disabled /> 
                </td>
                <td>${item.sucursal.nombre}</td> 
                <td><button class ="btn btn-primary  btn-guardar" >Guardar</button></td>
              </tr>`;
                });

                tabla += `</tbody></table>`;
                contenedor.append(tabla);
            } else {
                alert("No se encontraron datos");
            }
        },
        error: function () {
            alert("Error al consultar el stock de productos");
        }
    });
}

$(document).on("click", ".btn-editar", function () {
    let btn = $(this);

    if (btn.hasClass("modo-editar")) {
        // Si ya estaba en modo editar  lo cambiamos a cancelar
        btn.removeClass("modo-editar btn-success")
            .addClass("modo-cancelar btn-danger")
            .text("Cancelar");

        // Habilitar el input del stock
        btn.closest("tr").find("input[type='text']").prop("disabled", false);

    } else if (btn.hasClass("modo-cancelar")) {
        // cancelar regresamos a editar
        btn.removeClass("modo-cancelar btn-danger")
            .addClass("modo-editar btn-success")
            .text("Editar");

        // Deshabilitar el input 
        btn.closest("tr").find("input[type='text']").prop("disabled", true);
    }
});

$(document).on("click", ".btn-guardar", GuardarStock);

function GuardarStock() {
    let row = $(this).closest("tr");
    let input = row.find("input[type='text']");
    let idProductoSucursal = input.data("id");
    let stock = input.val();

    $.ajax({
        url: stockUpdate, // asegúrate que apunta al método ProductoSucursalUpdate
        method: "POST",
        data: { IdProductoSucursal: idProductoSucursal, stock: stock },
        success: function (result) {
            if (result.correct) {
                alert("Stock actualizado correctamente");

                // Deshabilitar input
                input.prop("disabled", true);

                // Regresar botón Cancelar → Editar
                let btnEditar = row.find(".btn-editar");
                btnEditar.removeClass("modo-cancelar btn-danger")
                    .addClass("modo-editar btn-success")
                    .text("Editar");
            } else {
                alert("Error: " + result.message);
            }
        },
        error: function () {
            alert("Error al actualizar el stock");
        }
    });
}

