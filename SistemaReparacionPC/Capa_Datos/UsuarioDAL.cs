using SistemaReparacionPC.Capa_Datos;
using System.Data.SqlClient;

namespace Capa_Datos
{
    public class UsuarioDAL
    {
        public bool Login(string usuario, string clave)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@u AND Clave=@c", cn);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@c", clave);
                cn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
