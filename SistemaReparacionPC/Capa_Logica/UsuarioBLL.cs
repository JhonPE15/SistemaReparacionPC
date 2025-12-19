using Capa_Datos;

namespace Capa_Logica
{
    public class UsuarioBLL
    {
        UsuarioDAL dal = new UsuarioDAL();

        public bool Login(string u, string c)
        {
            return dal.Login(u, c);
        }
    }
}
