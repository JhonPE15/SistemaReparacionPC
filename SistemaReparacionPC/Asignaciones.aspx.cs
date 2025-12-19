using System;
using SistemaReparacionPC.Capa_Datos;

namespace SistemaReparacionPC
{
    public partial class Asignaciones : System.Web.UI.Page
    {
        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            AsignacionDAL dal = new AsignacionDAL();

            dal.Insertar(
                int.Parse(txtRepID.Text),
                int.Parse(txtTecID.Text)
            );
        }
    }
}
