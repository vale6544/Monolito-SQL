using System;
using System.Web.UI;
using Capa_Datos;
using Capa_Negocio;

namespace MSeguridad_PT.Seguridad
{
    public partial class _2FA : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Protegemos la página: Si no viene del Login con la variable temporal, lo echamos
            if (Session["TempUserId"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btn_validar_Click(object sender, EventArgs e)
        {
            string codigoIngresado = txt_otp.Text.Trim();

            // Recuperamos el ID temporal del usuario que se acaba de loguear
            int userId = Convert.ToInt32(Session["TempUserId"]);
            tbl_usuario usinfo = CN_tbl_usuario.traer_por_id(userId);

            if (!string.IsNullOrEmpty(codigoIngresado) && usinfo != null)
            {
                if (codigoIngresado == usinfo.usu_codigo_OTP)
                {
                    // ¡Éxito! Transferimos el ID temporal a las variables de sesión reales
                    Session["usu_id"] = usinfo.usu_id;

                    if (usinfo.tusu_id == 1) // Administrador
                    {
                        Session["adm"] = usinfo.usu_nombres;
                        Session.Remove("TempUserId");
                        ScriptManager.RegisterStartupScript(this, GetType(), "successLogin", "Swal.fire({ icon: 'success', title: '¡Verificado!', text: 'Acceso concedido.' }).then(function() { window.location = '../Mantenimiento/Adm.aspx'; });", true);
                    }
                    else // Jugador
                    {
                        Session["usu"] = usinfo.usu_nombres;
                        Session.Remove("TempUserId");
                        ScriptManager.RegisterStartupScript(this, GetType(), "successLogin", "Swal.fire({ icon: 'success', title: '¡Verificado!', text: 'Acceso concedido al Portal.' }).then(function() { window.location = '../Mantenimiento/Usu.aspx'; });", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "errorLogin", "Swal.fire({ icon: 'error', title: 'Código Incorrecto', text: 'Revisa tu correo o vuelve a escanear el QR.' });", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "errorLogin", "Swal.fire({ icon: 'warning', title: 'Atención', text: 'Ingresa un código válido.' });", true);
            }
        }
    }
}