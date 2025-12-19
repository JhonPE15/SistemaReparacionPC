using SistemaReparacionPC.Capa_Datos;
using System.Data;
using System.Data.SqlClient;

namespace Capa_Datos
{
    public class EquipoDAL
    {
        public void Insertar(string tipo, string modelo, int usuarioID)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Equipos VALUES (@t,@m,@u)", cn);
                cmd.Parameters.AddWithValue("@t", tipo);
                cmd.Parameters.AddWithValue("@m", modelo);
                cmd.Parameters.AddWithValue("@u", usuarioID);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Equipos", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd =
                    new SqlCommand("DELETE FROM Equipos WHERE EquipoID=@id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
