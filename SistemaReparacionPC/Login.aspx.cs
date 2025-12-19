using System;
using Capa_Logica;

namespace SistemaReparacionPC
{
    public partial class Login : System.Web.UI.Page
    {
        UsuarioBLL bll = new UsuarioBLL();

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (bll.Login(txtUsuario.Text, txtClave.Text))
            {
                Session["user"] = txtUsuario.Text;
                Response.Redirect("Menu.aspx");
            }
            else
            {
                lblMsg.Text = "Usuario o clave incorrectos";
            }
        }
    }
}

