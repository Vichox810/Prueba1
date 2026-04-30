using Microsoft.AspNetCore.Mvc.Razor;

namespace Prueba.Models
{
    public class Producto
    {
        public int idProductos { get; set; }
        public string nombreProductos { get; set; }
        public DateTime fechaIngreso { get; set; }
        public int cantidadProducto { get; set; }
        public int precio { get; set; }

        public Producto()
        {

        }

        public Producto(int idProductos, string nombreProductos, DateTime fechaIngreso, int cantidadProducto, int precio)
        {
            this.idProductos = idProductos;
            this.nombreProductos = nombreProductos;
            this.fechaIngreso = fechaIngreso;
            this.cantidadProducto = cantidadProducto;
            this.precio = precio;
        }


    }
}