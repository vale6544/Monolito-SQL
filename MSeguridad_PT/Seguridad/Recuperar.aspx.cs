using System;
using System.Web.UI;
using Capa_Datos;
using Capa_Negocio;
using SimpleCrypto;

namespace MSeguridad_PT.Seguridad
{
    public partial class Recuperar : System.Web.UI.Page
    {
        // Guardaremos temporalmente el ID del usuario en ViewState para no perderlo entre clics
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // ==========================================
        // PASO 1: ENVIAR CLAVE TEMPORAL
        // ==========================================
        protected void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Swal.fire('Atención', 'Ingresa tu usuario o cédula.', 'warning');", true);
                return;
            }

            // Verificamos si existe en la BD
            tbl_usuario user = CN_tbl_usuario.traernick(txtUsuario.Text);

            if (user != null)
            {
                // 1. Generamos una clave temporal de 8 caracteres
                string claveTemporal = RandomPassword.Generate(8, PasswordGroup.Uppercase, PasswordGroup.Lowercase, PasswordGroup.Numeric);

                // 2. La encriptamos usando el método de SQL Server
                DataClasses1DataContext dc = new DataClasses1DataContext();
                System.Data.Linq.Binary claveTempEnc = dc.encriptacon(claveTemporal);

                // 3. La guardamos en la base de datos
                if (CN_tbl_usuario.GuardarClaveTemporal(user.usu_id, claveTempEnc))
                {
                    // Guardamos el ID en memoria para los siguientes pasos
                    ViewState["RecuperarUserId"] = user.usu_id;

                    // 4. Enviamos el correo (Usamos la misma clase Mail que hace el QR)
                    try
                    {
                        new Mail().envia_correo_recuperacion(user.usu_correo, claveTemporal);
                    }
                    catch { /* Si falla el correo lo ignoramos para pruebas, pero en producción daría error */ }

                    // 5. Cambiamos de Panel
                    pnlPaso1.Visible = false;
                    pnlPaso2.Visible = true;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Swal.fire('Error', 'El usuario no existe.', 'error');", true);
            }
        }

        // ==========================================
        // PASO 2: VERIFICAR CLAVE TEMPORAL
        // ==========================================
        protected void btnValidarTemporal_Click(object sender, EventArgs e)
        {
            if (ViewState["RecuperarUserId"] == null) return;

            int userId = (int)ViewState["RecuperarUserId"];
            tbl_usuario user = CN_tbl_usuario.traer_por_id(userId);

            if (user != null && user.usu_clave_temporal != null)
            {
                // Desencriptamos la clave temporal de la BD para compararla con la que escribió el usuario
                DataClasses1DataContext dc = new DataClasses1DataContext();
                string claveBD = dc.desencriptacon(user.usu_clave_temporal);

                if (txtClaveTemporal.Text.Trim() == claveBD)
                {
                    // Clave correcta. Pasamos al panel final.
                    pnlPaso2.Visible = false;
                    pnlPaso3.Visible = true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Swal.fire('Error', 'La clave temporal es incorrecta.', 'error');", true);
                }
            }
        }

        // ==========================================
        // PASO 3: ESTABLECER NUEVA CONTRASEÑA
        // ==========================================
        protected void btnCambiarClave_Click(object sender, EventArgs e)
        {
            if (ViewState["RecuperarUserId"] == null) return;

            if (txtNuevaClave.Text != txtConfirmaClave.Text)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Swal.fire('Error', 'Las contraseñas no coinciden.', 'warning');", true);
                return;
            }

            int userId = (int)ViewState["RecuperarUserId"];
            DataClasses1DataContext dc = new DataClasses1DataContext();

            // Encriptamos la nueva contraseña definitiva
            System.Data.Linq.Binary nuevaClaveEnc = dc.encriptacon(txtConfirmaClave.Text);

            // Actualizamos y desbloqueamos al usuario
            if (CN_tbl_usuario.ActualizarContrasena(userId, nuevaClaveEnc))
            {
                // Todo limpio, lo mandamos al Login con un mensaje de éxito
                ScriptManager.RegisterStartupScript(this, GetType(), "Exito", "Swal.fire('¡Contraseña Actualizada!', 'Tu cuenta ha sido recuperada y desbloqueada.', 'success').then(() => { window.location = 'Login.aspx'; });", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "Swal.fire('Error', 'Hubo un problema al actualizar la contraseña.', 'error');", true);
            }
        }
    }
}