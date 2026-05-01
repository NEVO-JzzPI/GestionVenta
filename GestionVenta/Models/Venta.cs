using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionVenta.Models
{
    internal class Venta
    {
        public int Id { get;  }
        public DateTime FechaCompra { get; set; }
        public string NombreCliente { get; set; }
        public string TotalVenta { get; set; }

        public Venta(int id, DateTime fechaCompra, string nombreCliente, string totalVenta)
        {
            Id = id;
            FechaCompra = fechaCompra;
            NombreCliente = nombreCliente;
            TotalVenta = totalVenta;
        }
    }

}
