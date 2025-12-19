using System;
using Capa_Logica;

namespace SistemaReparacionPC
{
    public partial class Equipos : System.Web.UI.Page
    {
        EquipoBLL bll = new EquipoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Cargar();
        }

        void Cargar()
        {
            gvEquipos.DataSource = bll.Listar();
            gvEquipos.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            bll.Guardar(
                txtTipo.Text,
                txtModelo.Text,
                int.Parse(txtUsuarioID.Text)
            );
            Cargar();
        }
        protected void gvEquipos_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvEquipos.DataKeys[e.RowIndex].Value);
            bll.Eliminar(id);
            Cargar();
        }

    }
}