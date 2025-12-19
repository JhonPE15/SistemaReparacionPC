using System;
using Capa_Logica;

namespace SistemaReparacionPC
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        ReparacionBLL bll = new ReparacionBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Cargar();
        }

        void Cargar()
        {
            gvReparaciones.DataSource = bll.Listar();
            gvReparaciones.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            bll.Guardar(int.Parse(txtEquipoID.Text), "Pendiente");
            Cargar();
        }

        protected void gvReparaciones_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = (int)gvReparaciones.DataKeys[e.RowIndex].Value;
            bll.Eliminar(id);
            Cargar();
        }
    }
}
