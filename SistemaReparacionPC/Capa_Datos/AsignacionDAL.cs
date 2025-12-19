using SistemaReparacionPC.Capa_Datos;
using System.Data.SqlClient;

namespace SistemaReparacionPC
{
    public class AsignacionDAL
    {
        public void Insertar(int repID, int tecID)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Asignaciones VALUES (@r,@t,GETDATE())", cn);
                cmd.Parameters.AddWithValue("@r", repID);
                cmd.Parameters.AddWithValue("@t", tecID);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
