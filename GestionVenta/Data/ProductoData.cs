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
    internal class ProductoData
    {
        private readonly Conexion _conex = new Conexion();

        public List<Models.Producto> ListarProductos()
        {
            List<Models.Producto> lista = new List<Models.Producto>();
            try
            {
                using (var connection = _conex.establecerConexion())
                {
                    string query = "SELECT Id, Nombre, Color, Talla, Precio, Stock FROM Productos";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                            {
                            Producto p = new Producto(
                                    reader.GetInt32(0),
                                    reader.GetString(1),
                                    reader.GetString(2),
                                    reader.GetString(3),
                                    reader.GetDecimal(4),
                                    reader.GetInt32(5)
                            );
                            lista.Add(p);
                    }
                        
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener productos: " + ex.Message);
            }
            return lista;
        } //Cierra ListarProductos
        public void ActualizarStock(int id, int cantidadVendida) { 
            
            string query = "UPDATE Producto SET Stock = Stock - @CantidadVendida WHERE Id = @Id";
             try
                {
                    using (SqlConnection con = _conex.establecerConexion()) {
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@CantidadVendida", cantidadVendida);
                        cmd.Parameters.AddWithValue("@Id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Stock actualizado correctamente.");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el producto o no se pudo actualizar el stock.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar el stock: " + ex.Message);
                }


        }//Cierra ActualizarStock

    }//Cierra class
}//Cierra namespace
