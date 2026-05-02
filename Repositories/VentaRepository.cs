using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;
using Tiendita_biker.Models;

namespace Tiendita_biker.Repositories
{
    public class VentaRepository
    {
        private readonly string _connectionString;

        public VentaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Venta> Listar()
        {
            var lista = new List<Venta>();

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarVentas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Venta
                    {
                        Id = (int)dr["Id"],
                        Fecha = (DateTime)dr["Fecha"],
                        NroComprobante = dr["NroComprobante"].ToString(),
                        Cliente = dr["Cliente"]?.ToString(),
                        Total = (decimal)dr["Total"],
                        EstadoVenta = dr["EstadoVenta"].ToString()
                    });
                }
            }
            return lista;
        }

        public Venta? Buscar(int id)
        {
            Venta? v = null;

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    v = new Venta
                    {
                        Id = (int)dr["Id"],
                        Fecha = (DateTime)dr["Fecha"],
                        NroComprobante = dr["NroComprobante"].ToString(),
                        Cliente = dr["Cliente"]?.ToString(),
                        Total = (decimal)dr["Total"],
                        EstadoVenta = dr["EstadoVenta"].ToString()
                    };
                }
            }
            return v;
        }

        public (int VentaId, string NroComprobante) Insertar(string cliente)
        {
            int ventaId = 0;
            string nro = "";

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Cliente", (object?)cliente ?? DBNull.Value);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    ventaId = Convert.ToInt32(dr["VentaId"]);
                    nro = dr["NroComprobante"].ToString();
                }
            }

            return (ventaId, nro);
        }

        public void Actualizar(Venta v)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", v.Id);
                cmd.Parameters.AddWithValue("@Cliente", (object?)v.Cliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Total", v.Total);
                cmd.Parameters.AddWithValue("@EstadoVenta", v.EstadoVenta);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CambiarEstado(int id, string estado)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_CambiarEstadoVenta", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Estado", estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}