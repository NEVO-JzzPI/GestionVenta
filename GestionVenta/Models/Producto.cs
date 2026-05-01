using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionVenta.Models
{
    internal class Producto
    {
        public int Id { get; }
        public string Nombre { get; set; } 
        public string Color { get; set; }
        public string Talla { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Producto(int id, string nombre, string color, string talla, decimal precio, int stock)
        {
            Id = id;
            Nombre = nombre;
            Color = color;
            Talla = talla;
            Precio = precio;
            Stock = stock;
        }
    }
}
