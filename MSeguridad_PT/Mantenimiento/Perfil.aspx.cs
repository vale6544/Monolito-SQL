using Capa_Datos;
using Capa_Negocio;
using System;
using System.IO;
using System.Web.UI;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Perfil : System.Web.UI.Page
    {
        DataClasses1DataContext dc = new DataClasses1DataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Protección: cualquier rol puede ver su perfil, pero debe haber sesión
            if (Session["usu"] == null && Session["adm"] == null)
                Response.Redirect("../Seguridad/Login.aspx");

            if (!IsPostBack)
                CargarDatosPerfil();
        }

        // =====================================================
        // CARGAR DATOS DEL USUARIO EN SESIÓN
        // =====================================================
        private void CargarDatosPerfil()
        {
            int idUsu = ObtenerIdSesion();
            if (idUsu == 0) return;

            var u = CN_tbl_usuario.traer_por_id(idUsu);
            if (u == null) return;

            txtNombres.Text = u.usu_nombres;
            txtApellidos.Text = u.usu_apellidos;
            txtCorreo.Text = u.usu_correo;
            txtCelular.Text = u.usu_celular;
            txtDireccion.Text = u.usu_direccion;
            txtCedula.Text = u.usu_cedula;
            txtNick.Text = u.usu_nick;

            lblNickDisplay.Text = u.usu_nick;
            lblRolDisplay.Text = u.tusu_id == 1 ? "Administrador" : "Jugador";

            // Cargar foto — solo para mostrar, NO se guarda en ViewState ni Session
            // Cargar foto — solo para mostrar
            // Cargar foto — limpiando espacios de SQL Server
            var foto = CN_tbl_usuario.ObtenerFotoPrincipal(idUsu);
            if (foto != null && foto.img_archivo != null)
            {
                string ext = foto.img_extension.Replace(".", "").Trim().ToLower();
                string mime = (ext == "png") ? "image/png" : "image/jpeg";
                string base64 = Convert.ToBase64String(foto.img_archivo.ToArray());

                imgFotoGrande.ImageUrl = $"data:{mime};base64,{base64}";
            }
            else
            {
                imgFotoGrande.ImageUrl = $"https://ui-avatars.com/api/?background=7c3aed&color=fff&name={u.usu_nombres}+{u.usu_apellidos}&size=144&bold=true";
            }
        }

        // =====================================================
        // VER PREVIA DE FOTO (backend puro, sin JS)
        // =====================================================
        // =====================================================
        // VER PREVIA DE FOTO
        // =====================================================
        protected void btnVerFoto_Click(object sender, EventArgs e)
        {
            if (fuFotoPerfil.HasFile)
            {
                string ext = Path.GetExtension(fuFotoPerfil.FileName).ToLower();
                int size = fuFotoPerfil.PostedFile.ContentLength;

                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    lblFotoMsg.Text = "✖ Solo se permiten archivos PNG o JPG.";
                    lblFotoMsg.CssClass = "block text-xs text-red-400 mb-3";
                    lblFotoMsg.Visible = true;
                    Session["FotoTemp"] = null;
                    return;
                }

                if (size > 5242880)
                {
                    lblFotoMsg.Text = "✖ La imagen supera el límite de 5MB.";
                    lblFotoMsg.CssClass = "block text-xs text-red-400 mb-3";
                    lblFotoMsg.Visible = true;
                    Session["FotoTemp"] = null;
                    return;
                }
                //subir y validar 
                // FIX: Leer bytes primero
                byte[] bytes = fuFotoPerfil.FileBytes;

                if (!EsImagenValida(bytes))
                {
                    lblFotoMsg.Text = "✖ El archivo no es una imagen válida.";
                    lblFotoMsg.CssClass = "block text-xs text-red-400 mb-3";
                    lblFotoMsg.Visible = true;
                    Session["FotoTemp"] = null;
                    return;
                }

                string base64 = Convert.ToBase64String(bytes);
                string mime = ext == ".png" ? "image/png" : "image/jpeg";

                imgFotoGrande.ImageUrl = $"data:{mime};base64,{base64}";
                lblFotoMsg.Text = "✔ Foto lista. Presiona \"Guardar Foto\" para aplicarla.";
                lblFotoMsg.CssClass = "block text-xs text-emerald-400 mb-3";
                lblFotoMsg.Visible = true;

                Session["FotoTemp"] = bytes;
                Session["FotoTempExt"] = ext;
            }
            else
            {
                lblFotoMsg.Text = "⚠️ Selecciona un archivo primero.";
                lblFotoMsg.CssClass = "block text-xs text-yellow-400 mb-3";
                lblFotoMsg.Visible = true;
            }
        }

        // =====================================================
        // HELPER — Validar magic bytes (Actualizado)
        // =====================================================
        private bool EsImagenValida(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 8) return false;
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return true;
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47) return true;
            return false;
        }

        // =====================================================
        // GUARDAR FOTO
        // =====================================================
        protected void btnGuardarFoto_Click(object sender, EventArgs e)
        {
            if (Session["FotoTemp"] == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "warn",
                    "Swal.fire('Sin Foto', 'Primero selecciona una imagen y presiona \"Ver Previa\".', 'warning');", true);
                return;
            }

            int idUsu = ObtenerIdSesion();
            bool ok = CN_tbl_usuario.ActualizarFotoPerfil(
                            idUsu,
                            (byte[])Session["FotoTemp"],
                            Session["FotoTempExt"].ToString());

            if (ok)
            {
                // Limpiar sesión temporal
                Session.Remove("FotoTemp");
                Session.Remove("FotoTempExt");

                lblFotoMsg.Text = "✔ Foto guardada correctamente.";
                lblFotoMsg.CssClass = "block text-xs text-emerald-400 mb-3";
                lblFotoMsg.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "ok",
                    "Swal.fire('¡Actualizado!', 'Tu foto de perfil fue guardada.', 'success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err",
                    "Swal.fire('Error', 'No se pudo guardar la foto.', 'error');", true);
            }
        }

        // =====================================================
        // GUARDAR DATOS PERSONALES
        // =====================================================
        protected void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val",
                    "Swal.fire('Campos vacíos', 'Nombres, Apellidos y Correo son obligatorios.', 'warning');", true);
                return;
            }

            int idUsu = ObtenerIdSesion();
            bool ok = CN_tbl_usuario.EditarPerfil(
                            idUsu,
                            txtNombres.Text.Trim(),
                            txtApellidos.Text.Trim(),
                            txtCorreo.Text.Trim(),
                            txtCelular.Text.Trim(),
                            txtDireccion.Text.Trim());

            if (ok)
                ScriptManager.RegisterStartupScript(this, GetType(), "ok",
                    "Swal.fire('¡Guardado!', 'Tu información fue actualizada correctamente.', 'success');", true);
            else
                ScriptManager.RegisterStartupScript(this, GetType(), "err",
                    "Swal.fire('Error', 'No se pudo actualizar el perfil.', 'error');", true);
        }

        // =====================================================
        // CAMBIAR CONTRASEÑA
        // =====================================================
        protected void btnCambiarPass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassActual.Text) ||
                string.IsNullOrWhiteSpace(txtPassNueva.Text) ||
                string.IsNullOrWhiteSpace(txtPassConfirma.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val",
                    "Swal.fire('Campos vacíos', 'Completa todos los campos de contraseña.', 'warning');", true);
                return;
            }

            if (txtPassNueva.Text != txtPassConfirma.Text)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val2",
                    "Swal.fire('No coinciden', 'La nueva contraseña y la confirmación no coinciden.', 'error');", true);
                return;
            }

            if (txtPassNueva.Text.Length < 6)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val3",
                    "Swal.fire('Contraseña débil', 'La nueva contraseña debe tener al menos 6 caracteres.', 'warning');", true);
                return;
            }

            int idUsu = ObtenerIdSesion();
            var nuevaClaveEnc = dc.encriptacon(txtPassNueva.Text);
            bool ok = CN_tbl_usuario.CambiarContrasena(idUsu, txtPassActual.Text, nuevaClaveEnc);

            if (ok)
            {
                txtPassActual.Text = txtPassNueva.Text = txtPassConfirma.Text = "";
                ScriptManager.RegisterStartupScript(this, GetType(), "ok",
                    "Swal.fire('¡Contraseña Cambiada!', 'Tu contraseña fue actualizada. Usa la nueva en tu próximo inicio de sesión.', 'success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err",
                    "Swal.fire('Error', 'La contraseña actual es incorrecta.', 'error');", true);
            }
        }



        // =====================================================
        // HELPER — obtener ID del usuario en sesión
        // =====================================================
        private int ObtenerIdSesion()
        {
            if (Session["usu_id"] != null)
                return (int)Session["usu_id"];
            return 0;
        }
    }
}