using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;
using Tiendita_biker.Models;

namespace Tiendita_biker.Repositories
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Producto> Listar()
        {
            var lista = new List<Producto>();

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarProductos", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Producto
                    {
                        Id = (int)dr["Id"],
                        Codigo = dr["Codigo"].ToString(),
                        Articulo = dr["Articulo"].ToString(),
                        Modelo = dr["Modelo"]?.ToString(),
                        PrecioCompra = (decimal)dr["PrecioCompra"],
                        PrecioVenta = (decimal)dr["PrecioVenta"],
                        Stock = (int)dr["Stock"],
                        EstadoProducto = dr["EstadoProducto"].ToString()
                    });
                }
            }
            return lista;
        }

        public Producto? Buscar(int id)
        {
            Producto? producto = null;

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarProductoPorId", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    producto = new Producto
                    {
                        Id = (int)dr["Id"],
                        Codigo = dr["Codigo"].ToString(),
                        Articulo = dr["Articulo"].ToString(),
                        Modelo = dr["Modelo"]?.ToString(),
                        PrecioCompra = (decimal)dr["PrecioCompra"],
                        PrecioVenta = (decimal)dr["PrecioVenta"],
                        Stock = (int)dr["Stock"],
                        EstadoProducto = dr["EstadoProducto"].ToString()
                    };
                }
            }
            return producto;
        }

        public void Insertar(Producto p)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Articulo", p.Articulo);
                cmd.Parameters.AddWithValue("@Modelo", (object?)p.Modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@EstadoProducto", p.EstadoProducto);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Producto p)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", p.Id);
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Articulo", p.Articulo);
                cmd.Parameters.AddWithValue("@Modelo", (object?)p.Modelo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", p.PrecioVenta);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@EstadoProducto", p.EstadoProducto);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarProducto", cn);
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
                SqlCommand cmd = new SqlCommand("sp_CambiarEstadoProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@EstadoProducto", estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}