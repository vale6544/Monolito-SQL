using System;
using System.Linq;
using Capa_Datos;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Principal : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["adm"] != null)
            {
                lbl_nse.Text = Session["adm"].ToString();
                pnl_adm.Visible = true;
                pnl_usu.Visible = false;
                CargarFotoPerfil();
            }
            else if (Session["usu"] != null)
            {
                lbl_nse.Text = Session["usu"].ToString();
                pnl_adm.Visible = false;
                pnl_usu.Visible = true;
                CargarFotoPerfil();
            }
            else
            {
                Response.Redirect("../Seguridad/Login.aspx");
            }
        }

        private void CargarFotoPerfil()
        {
            try
            {
                int idUsuario = Session["usu_id"] != null ? (int)Session["usu_id"] : 0;
                if (idUsuario > 0)
                {
                    //lectura y limpieza 
                    var dc = new DataClasses1DataContext();
                    var foto = dc.tbl_imagen_perfil.FirstOrDefault(x => x.usu_id == idUsuario && x.img_principal == true);

                    // Asegurarnos de que la foto y el archivo existan antes de convertir
                    if (foto != null && foto.img_archivo != null)
                    {
                        // Limpiamos los espacios y puntos que vengan de SQL Server
                        string ext = foto.img_extension.Replace(".", "").Trim().ToLower();
                        string mime = (ext == "png") ? "image/png" : "image/jpeg";
                        string base64 = Convert.ToBase64String(foto.img_archivo.ToArray());

                        imgFotoPerfil.ImageUrl = $"data:{mime};base64,{base64}";
                        imgFotoPerfil.Visible = true;
                    }
                }
            }
            catch { /* Silencioso para no romper la master page */ }
        }

        protected void btn_cerrar_Click(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Session.Abandon();
            Response.Redirect("../Seguridad/Login.aspx");
        }
    }
}