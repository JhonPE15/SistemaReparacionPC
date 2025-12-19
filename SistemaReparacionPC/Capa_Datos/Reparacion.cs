using SistemaReparacionPC.Capa_Datos;
using System.Data;
using System.Data.SqlClient;

namespace SistemaReparacionPC
{
    public class ReparacionDAL
    {
        public void Insertar(int equipoID, string estado)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Reparaciones VALUES (@e,GETDATE(),@es)", cn);
                cmd.Parameters.AddWithValue("@e", equipoID);
                cmd.Parameters.AddWithValue("@es", estado);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Reparaciones", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Reparaciones WHERE ReparacionID=@id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
