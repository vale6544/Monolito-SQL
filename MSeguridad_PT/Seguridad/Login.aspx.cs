using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Capa_Datos;
using Capa_Negocio;
using SimpleCrypto;

namespace MSeguridad_PT.Seguridad
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtRegNombres.Attributes.Add("autocomplete", "off");
                txtRegApellidos.Attributes.Add("autocomplete", "off");
                txtRegCedula.Attributes.Add("autocomplete", "off");
                txtRegCorreo.Attributes.Add("autocomplete", "off");
                txt_user.Attributes.Add("autocomplete", "new-password");
                txt_pass.Attributes.Add("autocomplete", "new-password");

                txtRegFecha.Attributes["max"] = DateTime.Now.AddYears(-18).ToString("yyyy-MM-dd");

                if (Request.Cookies["UsuarioRecuerdame"] != null)
                {
                    txt_user.Text = Request.Cookies["UsuarioRecuerdame"].Value;
                    chkRemember.Checked = true;
                }
            }

            DataClasses1DataContext dc = new DataClasses1DataContext();
            dc.sp_ReiniciarIntentosDiarios();
        }

        protected void txtRegCedula_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtRegCedula.Text) && txtRegCedula.Text.Length == 10)
            {
                if (CN_tbl_usuario.autentixced(txtRegCedula.Text))
                {
                    lblErrorCedula.Text = "✖ Cédula ya registrada.";
                    lblErrorCedula.CssClass = "text-[10px] text-red-400 font-bold";
                    lblErrorCedula.Visible = true;
                }
                else
                {
                    lblErrorCedula.Text = "✔ Cédula disponible.";
                    lblErrorCedula.CssClass = "text-[10px] text-emerald-400 font-bold";
                    lblErrorCedula.Visible = true;
                }
            }
            else
            {
                lblErrorCedula.Visible = false;
            }
        }

        protected void btnGenerarCred_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRegNombres.Text) ||
                string.IsNullOrEmpty(txtRegApellidos.Text) ||
                string.IsNullOrEmpty(txtRegFecha.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    "Swal.fire('Atención', 'Llena Nombres, Apellidos y Fecha para sugerirte un usuario.', 'warning');", true);
                return;
            }

            try
            {
                string nom = txtRegNombres.Text.Trim().Replace(" ", "");
                string ape = txtRegApellidos.Text.Trim().Replace(" ", "");
                DateTime fecha = Convert.ToDateTime(txtRegFecha.Text);

                string preNom = nom.Length >= 3 ? nom.Substring(0, 3) : nom;
                string preApe = ape.Length >= 3 ? ape.Substring(0, 3) : ape;

                txtRegUser.Text = (preNom + preApe + fecha.Day.ToString("00")).ToLower();
                txtRegPassSugerida.Text = RandomPassword.Generate(8,
                    PasswordGroup.Uppercase, PasswordGroup.Lowercase,
                    PasswordGroup.Numeric, PasswordGroup.Special);
            }
            catch { }
        }

        // =====================================================
        // VER PREVIA DE FOTO EN REGISTRO (backend puro, sin JS)
        // =====================================================
        // =====================================================
        // VER PREVIA DE FOTO EN REGISTRO
        // =====================================================
        protected void btnVistaPrevia_Click(object sender, EventArgs e)
        {
            if (fuPerfil.HasFile)
            {
                string extension = Path.GetExtension(fuPerfil.FileName).ToLower();
                int fileSize = fuPerfil.PostedFile.ContentLength;

                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    lblErrorFoto.Text = "✖ Archivo inválido. Solo PNG o JPG.";
                    lblErrorFoto.CssClass = "text-[10px] text-red-400 font-bold flex-1";
                    imgPreview.ImageUrl = "https://via.placeholder.com/150";
                    Session["FotoTemp"] = null;
                    return;
                }

                if (fileSize > 5242880)
                {
                    lblErrorFoto.Text = "✖ Imagen muy pesada (Máx 5MB).";
                    lblErrorFoto.CssClass = "text-[10px] text-red-400 font-bold flex-1";
                    imgPreview.ImageUrl = "https://via.placeholder.com/150";
                    Session["FotoTemp"] = null;
                    return;
                }

                // FIX: Extraer los bytes PRIMERO, antes de hacer cualquier validación
                byte[] imgBytes = fuPerfil.FileBytes;

                // Validar magic bytes desde el arreglo en memoria
                if (!EsImagenValida(imgBytes))
                {
                    lblErrorFoto.Text = "✖ El archivo no es una imagen válida.";
                    lblErrorFoto.CssClass = "text-[10px] text-red-400 font-bold flex-1";
                    imgPreview.ImageUrl = "https://via.placeholder.com/150";
                    Session["FotoTemp"] = null;
                    return;
                }

                string base64String = Convert.ToBase64String(imgBytes);
                string mime = extension == ".png" ? "image/png" : "image/jpeg";

                imgPreview.ImageUrl = $"data:{mime};base64,{base64String}";

                Session["FotoTemp"] = imgBytes;
                Session["FotoTempExt"] = extension;

                lblErrorFoto.Text = "✔ Foto lista para guardar.";
                lblErrorFoto.CssClass = "text-[10px] text-emerald-400 font-bold flex-1";
            }
        }

        // =====================================================
        // HELPER — Validar magic bytes (Actualizado)
        // =====================================================
        private bool EsImagenValida(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 8) return false;

            // JPG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return true;
            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47) return true;

            return false;
        }

        // =====================================================
        // REGISTRAR NUEVO USUARIO
        // =====================================================
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtRegPassSugerida.Text != txtRegPassConfirma.Text)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    "Swal.fire('Error', 'La contraseña no coincide con la sugerida.', 'error');", true);
                return;
            }

            // Verificar que se haya cargado y validado la foto
            if (Session["FotoTemp"] == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    "Swal.fire('Falta Foto', 'Selecciona tu foto y presiona \"Ver Foto\".', 'warning');", true);
                return;
            }

            try
            {
                // Leer foto desde Session (no ViewState)
                byte[] bytesImg = (byte[])Session["FotoTemp"];
                string extImg = Session["FotoTempExt"].ToString();

                tbl_imagen_perfil objFoto = new tbl_imagen_perfil
                {
                    img_archivo = bytesImg,
                    img_extension = extImg,
                    img_principal = true,
                    img_fecha_subida = DateTime.Now
                };

                DataClasses1DataContext dc = new DataClasses1DataContext();
                tbl_usuario objUser = new tbl_usuario
                {
                    usu_cedula = txtRegCedula.Text.Trim(),
                    usu_nombres = txtRegNombres.Text.Trim(),
                    usu_apellidos = txtRegApellidos.Text.Trim(),
                    usu_fecha_cumple = Convert.ToDateTime(txtRegFecha.Text),
                    usu_correo = txtRegCorreo.Text.Trim(),
                    usu_celular = txtRegCelular.Text.Trim(),
                    usu_direccion = txtRegDireccion.Text.Trim(),
                    usu_nick = txtRegUser.Text.Trim(),
                    usu_contraseña = dc.encriptacon(txtRegPassConfirma.Text),
                    usu_intentos = 0,
                    usu_estado = 'A',
                    tusu_id = 2,
                    usu_fecha_creacion = DateTime.Now
                };

                bool exito = CN_tbl_usuario.RegistrarJugador(objUser, objFoto);

                if (exito)
                {
                    // Limpiar sesión temporal de foto
                    Session.Remove("FotoTemp");
                    Session.Remove("FotoTempExt");

                    ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                        "Swal.fire('¡Cuenta Creada!', 'Registro exitoso. Ahora puedes iniciar sesión.', 'success').then(() => { toggleView(); });", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                        "Swal.fire('Error', 'Verifica que la cédula o usuario no existan ya.', 'error');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    $"Swal.fire('Error del Sistema', '{ex.Message.Replace("'", "\\'")}', 'error');", true);
            }
        }

        // =====================================================
        // BTN LOGIN - OTP
        // =====================================================
        protected void btn_inicio_Click1(object sender, EventArgs e)
        {
            // 1. Validar campos vacíos
            if (string.IsNullOrEmpty(txt_user.Text) || string.IsNullOrEmpty(txt_pass.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    "Swal.fire('Atención', 'Complete sus credenciales', 'warning');", true);
                return;
            }

            // 2. Verificar que el nick/cédula exista
            if (!CN_tbl_usuario.autentixnick(txt_user.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    "Swal.fire('Alerta', 'El usuario no existe.', 'warning');", true);
                return;
            }

            // 3. Traer datos del usuario
            tbl_usuario usinfo = CN_tbl_usuario.traernick(txt_user.Text);

            // 4. Verificar bloqueo
            if (usinfo.usu_estado == 'B' || usinfo.usu_intentos >= 3)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                    "Swal.fire('Cuenta Bloqueada', 'Tu cuenta está bloqueada. Contacta al administrador.', 'error');", true);
                return;
            }

            // 5. Verificar contraseña
            bool claveCorrecta = CN_tbl_usuario.autentixcc_nick(txt_user.Text, txt_pass.Text);

            if (claveCorrecta)
            {
                // ── LOGIN EXITOSO ─────────────────────────────────────

                string codOTP = RandomPassword.Generate(8,
                    PasswordGroup.Uppercase, PasswordGroup.Numeric, PasswordGroup.Special);

                usinfo.usu_intentos = 0;
                usinfo.usu_codigo_OTP = codOTP;
                CN_tbl_usuario.modificarusu(usinfo);

                // Cookie "Recuérdame"
                if (chkRemember.Checked)
                {
                    Response.Cookies.Add(new HttpCookie("UsuarioRecuerdame", txt_user.Text)
                    {
                        Expires = DateTime.Now.AddDays(30)
                    });
                }
                else if (Request.Cookies["UsuarioRecuerdame"] != null)
                {
                    Response.Cookies.Add(new HttpCookie("UsuarioRecuerdame")
                    {
                        Expires = DateTime.Now.AddDays(-1)
                    });
                }

                // Enviar correo con QR (no bloquea el flujo si falla)
                try
                {
                    new Mail().envia_correo(usinfo.usu_correo, codOTP);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR CORREO: " + ex.Message);
                }

                // WhatsApp automático vía UltraMsg
                string celular = usinfo.usu_celular ?? "";
                string mensajeWa = $"🎮 *Portal Gamer* 🎮\nHola {usinfo.usu_nombres}," +
                                    $" tu código OTP es: *{codOTP}*\n⚠️ _No lo compartas._";
                bool waEnviado = CN_WhatsApp.EnviarMensaje(celular, mensajeWa);

                if (!waEnviado)
                    System.Diagnostics.Debug.WriteLine("WhatsApp no enviado para: " + celular);

                // Guardar sesión temporal y redirigir al 2FA
                Session["TempUserId"] = usinfo.usu_id;
                Response.Redirect("2FA.aspx");
            }
            else
            {
                // ── CREDENCIALES INCORRECTAS ──────────────────────────
                int intentos = (usinfo.usu_intentos ?? 0) + 1;
                usinfo.usu_intentos = intentos;
                usinfo.usu_fecha_ultimo_intento = DateTime.Now;

                if (intentos >= 3)
                {
                    usinfo.usu_estado = 'B';
                    CN_tbl_usuario.modificarusu(usinfo);
                    ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                        "Swal.fire('Cuenta Bloqueada', 'Has superado los 3 intentos. Tu cuenta fue bloqueada.', 'error');", true);
                }
                else
                {
                    CN_tbl_usuario.modificarusu(usinfo);
                    ScriptManager.RegisterStartupScript(this, GetType(), "SweetAlert",
                        $"Swal.fire('Alerta', 'Credenciales incorrectas. Intento {intentos}/3', 'warning');", true);
                }
            }
        }
    }
}