using System.Data;
using Capa_Datos;

namespace Capa_Logica
{
    public class EquipoBLL
    {
        EquipoDAL dal = new EquipoDAL();

        public void Guardar(string tipo, string modelo, int usuarioID)
        {
            dal.Insertar(tipo, modelo, usuarioID);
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
