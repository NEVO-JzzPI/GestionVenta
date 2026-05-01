using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionVenta.Models
{
    internal class DetalleVenta
    {
        public int Id { get; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitarioHistorico { get; set; }

        public DetalleVenta(int id, int idVenta, int idProducto, int cantidad, decimal precioUnitario)
        {
            Id = id;
            IdVenta = idVenta;
            IdProducto = idProducto;
            Cantidad = cantidad;
            PrecioUnitarioHistorico = precioUnitario;
        }
    }
}
