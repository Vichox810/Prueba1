using Microsoft.AspNetCore.Mvc;
using Practica.Models;
using Prueba.Models;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Practica.Controllers
{
    public class ProductoController1 : Controller
    {

        List<Producto> listaProductos = new List<Producto>() {


            new Producto(1, "Teclado", DateTime.Parse("2026-04-30"), 50, 12990),
            new Producto(2, "Mouse", DateTime.Parse("2026-04-30"), 50, 8990)

         };

           
        public IActionResult Index()
        {

            return View(listaProductos);
        }
    }
}
