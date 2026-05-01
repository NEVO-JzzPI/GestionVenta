using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GestionVenta.Data
{
    internal class Conexion
    {
        private SqlConnection _connection = new();

        private readonly string connectionString = App.Config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
        // Cadena Hardcodeada, utilizar ni no logra implementar App.Config.GetConnectionString
        //private readonly string connectionString = "Server=.\\SQLEXPRESS; Database=Almacenes; Integrated Security=True; TrustServerCertificate=True;"

        public SqlConnection establecerConexion()
        {
            try
            {
                _connection = new SqlConnection(connectionString);
                _connection.Open();
                MessageBox.Show("Se conecto a la base de datos");
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se puedo conectar: " + e.ToString());
            }
            return _connection;
        }

        public void cerrarConexion()
        { _connection.Close(); }
    }

}
