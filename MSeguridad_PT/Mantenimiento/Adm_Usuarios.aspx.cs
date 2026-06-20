using System;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Capa_Datos;
using Capa_Negocio;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Adm_Usuarios : System.Web.UI.Page
    {
        DataClasses1DataContext dc = new DataClasses1DataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["adm"] == null)
                Response.Redirect("../Seguridad/Login.aspx");

            if (!IsPostBack)
                CargarTabla();
        }

        // =====================================================
        // CARGAR TABLA
        // =====================================================
        private void CargarTabla(string filtro = "")
        {
            var lista = string.IsNullOrEmpty(filtro)
                ? CN_tbl_usuario.ListarTodos()
                : CN_tbl_usuario.ListarPorFiltro(filtro);

            gvUsuarios.DataSource = lista;
            gvUsuarios.DataBind();
        }

        // Helper para foto en el GridView — lee directo de BD, no de ViewState
        // Helper para foto en el GridView — lee directo de BD y limpia la extensión
        protected string ObtenerFotoUrl(object idUsuario)
        {
            try
            {
                int id = Convert.ToInt32(idUsuario);

                // Usamos el contexto local para que no choque con otras consultas
                using (var dcx = new DataClasses1DataContext())
                {
                    var foto = dcx.tbl_imagen_perfil.FirstOrDefault(x => x.usu_id == id && x.img_principal == true);

                    if (foto != null && foto.img_archivo != null)
                    {
                        // Limpiamos los espacios invisibles de SQL Server con Trim()
                        string ext = foto.img_extension.Replace(".", "").Trim().ToLower();
                        string mime = (ext == "png") ? "image/png" : "image/jpeg";
                        string base64 = Convert.ToBase64String(foto.img_archivo.ToArray());

                        return $"data:{mime};base64,{base64}";
                    }
                }
            }
            catch { }

            // Si el usuario no tiene foto, mostramos una letra "U" genérica
            return "https://ui-avatars.com/api/?background=334155&color=fff&name=U&size=144";
        }

        // =====================================================
        // BOTÓN NUEVO
        // =====================================================
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            hfIdUsuario.Value = "0";
            lblTituloForm.Text = "✨ Nuevo Usuario";
            lblLabelPass.Text = "Contraseña *";
            pnlLista.Visible = false;
            pnlFormulario.Visible = true;
        }

        // =====================================================
        // BUSCAR
        // =====================================================
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarTabla(txtBuscar.Text.Trim());
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            CargarTabla();
        }

        // =====================================================
        // COMANDOS DEL GRIDVIEW (Editar / Eliminar)
        // =====================================================
        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idUsu = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Editar")
            {
                var u = CN_tbl_usuario.traer_por_id(idUsu);
                if (u != null)
                {
                    hfIdUsuario.Value = u.usu_id.ToString();
                    lblTituloForm.Text = $"✏️ Editar Usuario: {u.usu_nick}";
                    lblLabelPass.Text = "Nueva Contraseña (vacío = no cambia)";

                    txtCedula.Text = u.usu_cedula;
                    txtNick.Text = u.usu_nick;
                    txtNombres.Text = u.usu_nombres;
                    txtApellidos.Text = u.usu_apellidos;
                    txtCorreo.Text = u.usu_correo;
                    txtCelular.Text = u.usu_celular;
                    txtDireccion.Text = u.usu_direccion;
                    txtFechaCumple.Text = u.usu_fecha_cumple.HasValue
                                            ? u.usu_fecha_cumple.Value.ToString("yyyy-MM-dd")
                                            : "";
                    txtPassword.Text = "";

                    ddlRol.SelectedValue = u.tusu_id.ToString();
                    ddlEstado.SelectedValue = u.usu_estado.ToString();

                    // Mostrar foto actual si existe — solo visual, NO se guarda en ViewState
                    var foto = CN_tbl_usuario.ObtenerFotoPrincipal(idUsu);
                    if (foto != null)
                    {
                        string base64 = Convert.ToBase64String(foto.img_archivo.ToArray());
                        string mime = foto.img_extension.Replace(".", "") == "png" ? "image/png" : "image/jpeg";
                        imgPreviewAdmin.ImageUrl = $"data:{mime};base64,{base64}";
                        imgPreviewAdmin.Visible = true;
                    }

                    // Limpiar foto temporal de session al abrir un usuario diferente
                    Session["FotoAdminTemp"] = null;
                    Session["FotoAdminTempExt"] = null;

                    pnlLista.Visible = false;
                    pnlFormulario.Visible = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                bool ok = CN_tbl_usuario.EliminarUsuario(idUsu);
                if (ok)
                {
                    CargarTabla();
                    ScriptManager.RegisterStartupScript(this, GetType(), "ok",
                        "Swal.fire('Eliminado', 'El usuario fue eliminado correctamente.', 'success');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "err",
                        "Swal.fire('Error', 'No se pudo eliminar el usuario.', 'error');", true);
                }
            }
        }

        // =====================================================
        // VER FOTO PREVIA (Backend, sin JS)
        // =====================================================
        // =====================================================
        // VER FOTO PREVIA (Backend)
        // =====================================================
        protected void btnVerFotoAdmin_Click(object sender, EventArgs e)
        {
            if (fuFotoAdmin.HasFile)
            {
                string ext = Path.GetExtension(fuFotoAdmin.FileName).ToLower();
                int size = fuFotoAdmin.PostedFile.ContentLength;

                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    lblFotoError.Text = "✖ Solo PNG o JPG permitido.";
                    lblFotoError.CssClass = "text-xs text-red-400 mt-1 block";
                    lblFotoError.Visible = true;
                    imgPreviewAdmin.Visible = false;
                    Session["FotoAdminTemp"] = null;
                    return;
                }

                if (size > 5242880)
                {
                    lblFotoError.Text = "✖ La imagen supera el límite de 5MB.";
                    lblFotoError.CssClass = "text-xs text-red-400 mt-1 block";
                    lblFotoError.Visible = true;
                    imgPreviewAdmin.Visible = false;
                    Session["FotoAdminTemp"] = null;
                    return;
                }

                // FIX: Leer bytes primero
                byte[] bytes = fuFotoAdmin.FileBytes;

                if (!EsImagenValida(bytes))
                {
                    lblFotoError.Text = "✖ El archivo no es una imagen válida.";
                    lblFotoError.CssClass = "text-xs text-red-400 mt-1 block";
                    lblFotoError.Visible = true;
                    imgPreviewAdmin.Visible = false;
                    Session["FotoAdminTemp"] = null;
                    return;
                }

                string base64 = Convert.ToBase64String(bytes);
                string mime = ext == ".png" ? "image/png" : "image/jpeg";

                imgPreviewAdmin.ImageUrl = $"data:{mime};base64,{base64}";
                imgPreviewAdmin.Visible = true;
                lblFotoError.Text = "✔ Foto lista.";
                lblFotoError.CssClass = "text-xs text-emerald-400 mt-1 block";
                lblFotoError.Visible = true;

                Session["FotoAdminTemp"] = bytes;
                Session["FotoAdminTempExt"] = ext;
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
        // GUARDAR (Crear o Editar)
        // =====================================================
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtCedula.Text) ||
                string.IsNullOrWhiteSpace(txtNick.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val",
                    "Swal.fire('Faltan Datos', 'Cédula, Nick, Nombres, Apellidos y Correo son obligatorios.', 'warning');", true);
                return;
            }

            int idUsu = Convert.ToInt32(hfIdUsuario.Value);
            bool esNuevo = idUsu == 0;

            if (CN_tbl_usuario.CedulaExiste(txtCedula.Text.Trim(), idUsu))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val2",
                    "Swal.fire('Cédula Duplicada', 'Esa cédula ya está registrada.', 'warning');", true);
                return;
            }
            if (CN_tbl_usuario.NickExiste(txtNick.Text.Trim(), idUsu))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val3",
                    "Swal.fire('Nick Duplicado', 'Ese nick ya está en uso.', 'warning');", true);
                return;
            }
            if (esNuevo && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val4",
                    "Swal.fire('Falta Contraseña', 'Debes ingresar una contraseña para el nuevo usuario.', 'warning');", true);
                return;
            }

            try
            {
                if (esNuevo)
                {
                    // ── CREAR ────────────────────────────────────────────
                    var nuevoUsu = new tbl_usuario
                    {
                        usu_cedula = txtCedula.Text.Trim(),
                        usu_nick = txtNick.Text.Trim(),
                        usu_nombres = txtNombres.Text.Trim(),
                        usu_apellidos = txtApellidos.Text.Trim(),
                        usu_correo = txtCorreo.Text.Trim(),
                        usu_celular = txtCelular.Text.Trim(),
                        usu_direccion = txtDireccion.Text.Trim(),
                        usu_contraseña = dc.encriptacon(txtPassword.Text),
                        usu_estado = ddlEstado.SelectedValue[0],
                        tusu_id = Convert.ToInt32(ddlRol.SelectedValue),
                        usu_intentos = 0,
                        usu_fecha_creacion = DateTime.Now,
                        usu_fecha_cumple = string.IsNullOrEmpty(txtFechaCumple.Text)
                                                ? (DateTime?)null
                                                : Convert.ToDateTime(txtFechaCumple.Text)
                    };

                    // Foto desde Session (no ViewState)
                    tbl_imagen_perfil foto = null;
                    if (Session["FotoAdminTemp"] != null)
                    {
                        foto = new tbl_imagen_perfil
                        {
                            img_archivo = (byte[])Session["FotoAdminTemp"],
                            img_extension = Session["FotoAdminTempExt"].ToString(),
                            img_principal = true,
                            img_fecha_subida = DateTime.Now
                        };
                    }

                    bool ok = CN_tbl_usuario.CrearUsuario(nuevoUsu, foto);
                    if (ok)
                        Volver("Usuario creado exitosamente.", "success");
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), "err",
                            "Swal.fire('Error', 'No se pudo crear el usuario.', 'error');", true);
                }
                else
                {
                    // ── EDITAR ───────────────────────────────────────────
                    var datos = new tbl_usuario
                    {
                        usu_id = idUsu,
                        usu_cedula = txtCedula.Text.Trim(),
                        usu_nick = txtNick.Text.Trim(),
                        usu_nombres = txtNombres.Text.Trim(),
                        usu_apellidos = txtApellidos.Text.Trim(),
                        usu_correo = txtCorreo.Text.Trim(),
                        usu_celular = txtCelular.Text.Trim(),
                        usu_direccion = txtDireccion.Text.Trim(),
                        usu_estado = ddlEstado.SelectedValue[0],
                        tusu_id = Convert.ToInt32(ddlRol.SelectedValue),
                        usu_fecha_cumple = string.IsNullOrEmpty(txtFechaCumple.Text)
                                            ? (DateTime?)null
                                            : Convert.ToDateTime(txtFechaCumple.Text)
                    };

                    bool ok = CN_tbl_usuario.EditarUsuario(datos);

                    // Cambiar contraseña si llenó el campo
                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                        CN_tbl_usuario.CambiarContrasenaAdmin(idUsu, dc.encriptacon(txtPassword.Text));

                    // Actualizar foto si subió una nueva — desde Session (no ViewState)
                    if (Session["FotoAdminTemp"] != null)
                    {
                        CN_tbl_usuario.ActualizarFotoPerfil(
                            idUsu,
                            (byte[])Session["FotoAdminTemp"],
                            Session["FotoAdminTempExt"].ToString());
                    }

                    if (ok)
                        Volver("Usuario actualizado correctamente.", "success");
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), "err",
                            "Swal.fire('Error', 'No se pudo actualizar el usuario.', 'error');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ex",
                    $"Swal.fire('Error del Sistema', '{ex.Message.Replace("'", "\\'")}', 'error');", true);
            }
        }

        // =====================================================
        // CANCELAR
        // =====================================================
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Volver(null, null);
        }

        // =====================================================
        // HELPER — volver a la lista
        // =====================================================
        private void Volver(string mensaje, string tipo)
        {
            LimpiarFormulario();
            CargarTabla();
            pnlFormulario.Visible = false;
            pnlLista.Visible = true;

            if (!string.IsNullOrEmpty(mensaje))
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    $"Swal.fire('¡Listo!', '{mensaje}', '{tipo}');", true);
        }

        private void LimpiarFormulario()
        {
            hfIdUsuario.Value = "0";
            txtCedula.Text = txtNick.Text = txtNombres.Text = txtApellidos.Text = "";
            txtCorreo.Text = txtCelular.Text = txtDireccion.Text = txtFechaCumple.Text = "";
            txtPassword.Text = "";
            ddlRol.SelectedValue = "2";
            ddlEstado.SelectedValue = "A";
            imgPreviewAdmin.Visible = false;
            lblFotoError.Visible = false;

            // Limpiar sesión temporal de foto
            Session.Remove("FotoAdminTemp");
            Session.Remove("FotoAdminTempExt");
        }

        protected string ObtenerImagenBase64(object archivo, object extension)
        {
            // Si el usuario no tiene foto, devolvemos un avatar genérico
            if (archivo == null || extension == null)
                return "https://ui-avatars.com/api/?background=334155&color=fff&name=User&size=144";

            System.Data.Linq.Binary bin = archivo as System.Data.Linq.Binary;
            if (bin == null) return "https://ui-avatars.com/api/?background=334155&color=fff&name=User&size=144";

            // Limpiamos la extensión y armamos la cadena Base64
            string ext = extension.ToString().Replace(".", "").Trim().ToLower();
            string mime = (ext == "png") ? "image/png" : "image/jpeg";
            string base64 = Convert.ToBase64String(bin.ToArray());

            return $"data:{mime};base64,{base64}";
        }
    }
}