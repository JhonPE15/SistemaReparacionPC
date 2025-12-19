using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SistemaReparacionPC.Capa_Datos
{
    public class Conexion
    {
        public static SqlConnection GetConexion()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["cn"].ConnectionString);
        }
    }
}