using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;
using Tiendita_biker.Models;

namespace Tiendita_biker.Repositories
{
    public class SalidaRepository
    {
        private readonly string _connectionString;

        public SalidaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Salida> Listar()
        {
            var lista = new List<Salida>();

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarSalidas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Salida
                    {
                        Id = (int)dr["Id"],
                        Fecha = (DateTime)dr["Fecha"],
                        NroComprobante = dr["NroComprobante"].ToString(),
                        ProductoId = (int)dr["ProductoId"],
                        Codigo = dr["Codigo"]?.ToString(),
                        Articulo = dr["Articulo"]?.ToString(),
                        Modelo = dr["Modelo"]?.ToString(),
                        Cantidad = (int)dr["Cantidad"],
                        PrecioVenta = (decimal)dr["PrecioVenta"],
                        Observaciones = dr["Observaciones"]?.ToString(),
                        Estado = (EstadoEntrega)(int)dr["Estado"],
                        VentaId = dr["VentaId"] == DBNull.Value ? null : (int?)dr["VentaId"]
                    });
                }
            }

            return lista;
        }

        public void Insertar(Salida s)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarSalida", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProductoId", s.ProductoId);
                cmd.Parameters.AddWithValue("@Codigo", (object?)s.Codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Articulo", (object?)s.Articulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Modelo", (object?)s.Modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cantidad", s.Cantidad);
                cmd.Parameters.AddWithValue("@PrecioVenta", s.PrecioVenta);
                cmd.Parameters.AddWithValue("@Observaciones", (object?)s.Observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VentaId", (object?)s.VentaId ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 🔹 ELIMINAR
        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarSalida", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}