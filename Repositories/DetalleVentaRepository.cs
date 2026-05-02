using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;
using Tiendita_biker.Models;

namespace Tiendita_biker.Repositories
{
    public class DetalleVentaRepository
    {
        private readonly string _connectionString;

        public DetalleVentaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<DetalleVenta> Listar(int ventaId)
        {
            var lista = new List<DetalleVenta>();

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VentaId", ventaId);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new DetalleVenta
                    {
                        Id = (int)dr["Id"],
                        VentaId = (int)dr["VentaId"],
                        ProductoId = (int)dr["ProductoId"],
                        Codigo = dr["Codigo"]?.ToString(),
                        Articulo = dr["Articulo"]?.ToString(),
                        Modelo = dr["Modelo"]?.ToString(),
                        Cantidad = (int)dr["Cantidad"],
                        PrecioVenta = (decimal)dr["PrecioVenta"]
                    });
                }
            }
            return lista;
        }

        public void Insertar(DetalleVenta d)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VentaId", d.VentaId);
                cmd.Parameters.AddWithValue("@ProductoId", d.ProductoId);
                cmd.Parameters.AddWithValue("@Codigo", (object?)d.Codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Articulo", (object?)d.Articulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Modelo", (object?)d.Modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                cmd.Parameters.AddWithValue("@PrecioVenta", d.PrecioVenta);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Limpiar(int ventaId)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_LimpiarDetalleVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VentaId", ventaId);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}