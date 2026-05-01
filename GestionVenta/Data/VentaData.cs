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
    internal class VentaData
    {
        private readonly Conexion _conex = new Conexion();
        public int CrearVenta(Venta v)
        {
            try
            {
                using (SqlConnection con = _conex.establecerConexion())
                {
                    string query = $"insert into Ventas (ClienteNombre,TotalVenta) " +
                        "values (@CliNom, @Total);";

                    var cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CliNom", v.NombreCliente);
                    cmd.Parameters.AddWithValue("@Total", v.TotalVenta );
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e) { MessageBox.Show("Error consulta Insert: " + e.ToString()); }
            return v.Id; 
        }
        

    }
}
