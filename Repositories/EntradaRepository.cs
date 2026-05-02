using Microsoft.Data.SqlClient;
using System.Data;
using Tiendita_biker.Models;

namespace Tiendita_biker.Repositories
{
    public class EntradaRepository
    {
        private readonly string _connectionString;

        public EntradaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Entrada> Listar()
        {
            var lista = new List<Entrada>();

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarEntradas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Entrada
                    {
                        Id = (int)dr["Id"],
                        FechaIngreso = (DateTime)dr["FechaIngreso"],
                        NumeroComprobante = dr["NumeroComprobante"].ToString(),
                        ProductoId = (int)dr["ProductoId"],
                        Codigo = dr["Codigo"]?.ToString(),
                        Articulo = dr["Articulo"]?.ToString(),
                        Modelo = dr["Modelo"]?.ToString(),
                        Cantidad = (int)dr["Cantidad"],
                        PrecioCompra = (decimal)dr["PrecioCompra"],
                        Estado = dr["Estado"]?.ToString()
                    });
                }
            }
            return lista;
        }

        public Entrada? Buscar(int id)
        {
            Entrada? e = null;

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarEntradaPorId", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    e = new Entrada
                    {
                        Id = (int)dr["Id"],
                        FechaIngreso = (DateTime)dr["FechaIngreso"],
                        NumeroComprobante = dr["NumeroComprobante"].ToString(),
                        ProductoId = (int)dr["ProductoId"],
                        Codigo = dr["Codigo"]?.ToString(),
                        Articulo = dr["Articulo"]?.ToString(),
                        Modelo = dr["Modelo"]?.ToString(),
                        Cantidad = (int)dr["Cantidad"],
                        PrecioCompra = (decimal)dr["PrecioCompra"],
                        Estado = dr["Estado"]?.ToString()
                    };
                }
            }
            return e;
        }

        public void Insertar(Entrada e)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarEntrada", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FechaIngreso", e.FechaIngreso);
                cmd.Parameters.AddWithValue("@NumeroComprobante", e.NumeroComprobante);
                cmd.Parameters.AddWithValue("@ProductoId", e.ProductoId);
                cmd.Parameters.AddWithValue("@Codigo", (object?)e.Codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Articulo", (object?)e.Articulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Modelo", (object?)e.Modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cantidad", e.Cantidad);
                cmd.Parameters.AddWithValue("@PrecioCompra", e.PrecioCompra);
                cmd.Parameters.AddWithValue("@Estado", e.Estado ?? "Registrado");

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Entrada e)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarEntrada", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", e.Id);
                cmd.Parameters.AddWithValue("@FechaIngreso", e.FechaIngreso);
                cmd.Parameters.AddWithValue("@NumeroComprobante", e.NumeroComprobante);
                cmd.Parameters.AddWithValue("@ProductoId", e.ProductoId);
                cmd.Parameters.AddWithValue("@Codigo", (object?)e.Codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Articulo", (object?)e.Articulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Modelo", (object?)e.Modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cantidad", e.Cantidad);
                cmd.Parameters.AddWithValue("@PrecioCompra", e.PrecioCompra);
                cmd.Parameters.AddWithValue("@Estado", e.Estado ?? "Registrado");

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarEntrada", cn);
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
                SqlCommand cmd = new SqlCommand("sp_CambiarEstadoEntrada", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Estado", estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}