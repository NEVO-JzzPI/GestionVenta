using GestionVenta.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GestionVenta.Data
{
    internal class DetalleVentasData
    {
        private readonly Conexion _conex = new Conexion();
        public void InsertarVentas(Venta v, Producto p, DetalleVenta dv)
        {

            try
            {
                using (var connection = _conex.establecerConexion())
                {
                    string query = "Insert into DetalleVentas(VentaId,ProductoId,Cantidad,PrecioUnitarioHistorico) VALUES (@VentaId, @ProductoId, @Cantidad, @PrecioUnitarioHistorico)";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        cmd.Parameters.AddWithValue("@VentaId", v.Id);
                        cmd.Parameters.AddWithValue("@ProductoId", p.Id);
                        cmd.Parameters.AddWithValue("@Cantidad", dv.Cantidad);
                        cmd.Parameters.AddWithValue("@PrecioUnitarioHistorico", dv.PrecioUnitarioHistorico);
                        cmd.ExecuteNonQuery();

                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener productos: " + ex.Message);
            }

        }
    }
}
