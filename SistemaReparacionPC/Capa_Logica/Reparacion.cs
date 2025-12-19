using SistemaReparacionPC.Capa_Datos;
using SistemaReparacionPC;
using System.Data;

namespace Capa_Logica
{
    public class ReparacionBLL
    {
        ReparacionDAL dal = new ReparacionDAL();

        public void Guardar(int equipoID, string estado)
        {
            dal.Insertar(equipoID, estado);
        }

        public DataTable Listar()
        {
            return dal.Listar();
        }

        public void Eliminar(int id)
        {
            dal.Eliminar(id);
        }
    }
}

