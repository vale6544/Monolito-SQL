using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos;


namespace Capa_Negocio
{
    public class CN_tbl_usuario
    {
        // ╔══════════════════════════════════════════════════════════════╗
        // ║  IMPORTANTE: NO usar DataContext estático compartido.        ║
        // ║  Cada método abre su propio using() para evitar contextos     ║
        // ║  corruptos entre requests, que causaban fotos vacías/null.   ║
        // ╚══════════════════════════════════════════════════════════════╝

        // ==============================================================
        // 1. VERIFICAR EXISTENCIA POR CÉDULA (Registro)
        // ==============================================================
        public static bool autentixced(string cedula)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.Any(x => x.usu_cedula == cedula && x.usu_estado == 'A');
            }
            catch { return false; }
        }

        public static tbl_usuario traerced(string cedula)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.FirstOrDefault(x => x.usu_cedula == cedula);
            }
            catch { return null; }
        }

        public static bool autentixcc(string cedula, string pass)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var usuario = dc.tbl_usuario.FirstOrDefault(x => x.usu_cedula == cedula && x.usu_contraseña == dc.encriptacon(pass));
                    return usuario != null;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 2. VERIFICAR POR NICK O CÉDULA (Login Principal)
        // ==============================================================
        public static bool autentixnick(string nickOCedula)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.Any(x => (x.usu_nick == nickOCedula || x.usu_cedula == nickOCedula) && x.usu_estado == 'A');
            }
            catch { return false; }
        }

        public static tbl_usuario traernick(string nickOCedula)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.FirstOrDefault(x => x.usu_nick == nickOCedula || x.usu_cedula == nickOCedula);
            }
            catch { return null; }
        }

        // ==============================================================
        // 3. AUTENTICAR CREDENCIALES
        // ==============================================================
        public static bool autentixcc_nick(string nickOCedula, string pass)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var usuario = dc.tbl_usuario.FirstOrDefault(x =>
                        (x.usu_nick == nickOCedula || x.usu_cedula == nickOCedula) && x.usu_estado == 'A');

                    if (usuario != null)
                    {
                        string claveBd = dc.desencriptacon(usuario.usu_contraseña);
                        return claveBd == pass;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 4. TRAER USUARIO POR ID
        // ==============================================================
        public static tbl_usuario traer_por_id(int id)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.FirstOrDefault(x => x.usu_id == id);
            }
            catch { return null; }
        }

        // ==============================================================
        // 5. MODIFICAR USUARIO (OTP / intentos / fecha)
        // ==============================================================
        public static void modificarusu(tbl_usuario user)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    tbl_usuario u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == user.usu_id);
                    if (u != null)
                    {
                        u.usu_codigo_OTP = user.usu_codigo_OTP;
                        u.usu_intentos = user.usu_intentos;
                        u.usu_estado = user.usu_estado;
                        u.usu_fecha_ultimo_intento = user.usu_fecha_ultimo_intento;
                        dc.SubmitChanges();
                    }
                }
            }
            catch { }
        }

        // ==============================================================
        // 6. REGISTRAR NUEVO JUGADOR CON SU FOTO DE PERFIL
        // ==============================================================
        public static bool RegistrarJugador(tbl_usuario nuevoUsuario, tbl_imagen_perfil fotoPerfil)
        {
            try
            {
                using (DataClasses1DataContext ctx = new DataClasses1DataContext())
                {
                    ctx.tbl_usuario.InsertOnSubmit(nuevoUsuario);
                    ctx.SubmitChanges();

                    if (fotoPerfil != null && fotoPerfil.img_archivo != null)
                    {
                        fotoPerfil.usu_id = nuevoUsuario.usu_id;
                        ctx.tbl_imagen_perfil.InsertOnSubmit(fotoPerfil);
                        ctx.SubmitChanges();
                    }
                    return true;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 7. GUARDAR CLAVE TEMPORAL
        // ==============================================================
        public static bool GuardarClaveTemporal(int idUsuario, System.Data.Linq.Binary claveTempEnc)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsuario);
                    if (u != null)
                    {
                        u.usu_clave_temporal = claveTempEnc;
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 8. ACTUALIZAR CONTRASEÑA FINAL
        // ==============================================================
        public static bool ActualizarContrasena(int idUsuario, System.Data.Linq.Binary nuevaClaveEnc)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsuario);
                    if (u != null)
                    {
                        u.usu_contraseña = nuevaClaveEnc;
                        u.usu_clave_temporal = null;
                        u.usu_intentos = 0;
                        u.usu_estado = 'A';
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 9. LISTAR TODOS LOS USUARIOS (Admin CRUD)
        // ==============================================================
        public static List<tbl_usuario> ListarTodos()
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.OrderByDescending(x => x.usu_fecha_creacion).ToList();
            }
            catch { return new List<tbl_usuario>(); }
        }

        public static List<tbl_usuario> ListarPorFiltro(string filtro)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario
                        .Where(x => x.usu_cedula.Contains(filtro) ||
                                    x.usu_nombres.Contains(filtro) ||
                                    x.usu_apellidos.Contains(filtro) ||
                                    x.usu_nick.Contains(filtro))
                        .OrderByDescending(x => x.usu_fecha_creacion)
                        .ToList();
            }
            catch { return new List<tbl_usuario>(); }
        }

        // ==============================================================
        // 10. VERIFICAR SI LA CÉDULA YA EXISTE
        // ==============================================================
        public static bool CedulaExiste(string cedula, int excluirId = 0)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.Any(x => x.usu_cedula == cedula && x.usu_id != excluirId);
            }
            catch { return false; }
        }

        public static bool NickExiste(string nick, int excluirId = 0)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                    return dc.tbl_usuario.Any(x => x.usu_nick == nick && x.usu_id != excluirId);
            }
            catch { return false; }
        }

        // ==============================================================
        // 11. CREAR USUARIO DESDE ADMIN (sin foto obligatoria)
        // ==============================================================
        public static bool CrearUsuario(tbl_usuario nuevoUsu, tbl_imagen_perfil foto)
        {
            try
            {
                using (DataClasses1DataContext ctx = new DataClasses1DataContext())
                {
                    ctx.tbl_usuario.InsertOnSubmit(nuevoUsu);
                    ctx.SubmitChanges();

                    if (foto != null && foto.img_archivo != null)
                    {
                        foto.usu_id = nuevoUsu.usu_id;
                        ctx.tbl_imagen_perfil.InsertOnSubmit(foto);
                        ctx.SubmitChanges();
                    }
                    return true;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 12. EDITAR DATOS BÁSICOS DE USUARIO (Admin)
        // ==============================================================
        public static bool EditarUsuario(tbl_usuario datos)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == datos.usu_id);
                    if (u != null)
                    {
                        u.usu_cedula = datos.usu_cedula;
                        u.usu_nombres = datos.usu_nombres;
                        u.usu_apellidos = datos.usu_apellidos;
                        u.usu_correo = datos.usu_correo;
                        u.usu_celular = datos.usu_celular;
                        u.usu_direccion = datos.usu_direccion;
                        u.usu_nick = datos.usu_nick;
                        u.usu_estado = datos.usu_estado;
                        u.tusu_id = datos.tusu_id;
                        u.usu_fecha_cumple = datos.usu_fecha_cumple;
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 13. CAMBIAR CONTRASEÑA DESDE ADMIN
        // ==============================================================
        public static bool CambiarContrasenaAdmin(int idUsuario, System.Data.Linq.Binary nuevaClaveEnc)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsuario);
                    if (u != null)
                    {
                        u.usu_contraseña = nuevaClaveEnc;
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 14. ELIMINAR USUARIO
        // ==============================================================
        public static bool EliminarUsuario(int idUsuario)
        {
            try
            {
                using (DataClasses1DataContext ctx = new DataClasses1DataContext())
                {
                    var fotos = ctx.tbl_imagen_perfil.Where(x => x.usu_id == idUsuario).ToList();
                    ctx.tbl_imagen_perfil.DeleteAllOnSubmit(fotos);
                    ctx.SubmitChanges();

                    var u = ctx.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsuario);
                    if (u != null)
                    {
                        ctx.tbl_usuario.DeleteOnSubmit(u);
                        ctx.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 15. ACTUALIZAR FOTO DE PERFIL
        // ==============================================================
        public static bool ActualizarFotoPerfil(int idUsuario, byte[] bytes, string extension)
        {
            try
            {
                using (DataClasses1DataContext ctx = new DataClasses1DataContext())
                {
                    // Desmarcar fotos anteriores
                    var fotosAnteriores = ctx.tbl_imagen_perfil.Where(x => x.usu_id == idUsuario).ToList();
                    foreach (var f in fotosAnteriores) f.img_principal = false;
                    ctx.SubmitChanges();

                    // Insertar nueva foto
                    var nuevaFoto = new tbl_imagen_perfil
                    {
                        usu_id = idUsuario,
                        img_archivo = bytes,          // System.Data.Linq.Binary acepta byte[] implícitamente
                        img_extension = extension,
                        img_principal = true,
                        img_fecha_subida = DateTime.Now
                    };
                    ctx.tbl_imagen_perfil.InsertOnSubmit(nuevaFoto);
                    ctx.SubmitChanges();
                    return true;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 16. OBTENER FOTO PRINCIPAL DE UN USUARIO
        // ⚠️  FIX CRÍTICO: usar nuevo DataContext para forzar lectura fresca
        //     desde BD (el contexto estático anterior cacheaba null/vacío)
        // ==============================================================
        public static tbl_imagen_perfil ObtenerFotoPrincipal(int idUsuario)
        {
            try
            {
                using (var ctx = new DataClasses1DataContext())
                {
                    // LoadWith fuerza la carga eagerly de img_archivo (evita lazy-load vacío)
                    var opts = new System.Data.Linq.DataLoadOptions();
                    opts.LoadWith<tbl_imagen_perfil>(f => f.tbl_usuario);
                    ctx.LoadOptions = opts;

                    return ctx.tbl_imagen_perfil
                              .FirstOrDefault(x => x.usu_id == idUsuario && x.img_principal == true);
                }
            }
            catch { return null; }
        }

        // ==============================================================
        // 17. EDITAR PERFIL PROPIO (Usuario)
        // ==============================================================
        public static bool EditarPerfil(int idUsuario, string nombres, string apellidos, string correo, string celular, string direccion)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsuario);
                    if (u != null)
                    {
                        u.usu_nombres = nombres;
                        u.usu_apellidos = apellidos;
                        u.usu_correo = correo;
                        u.usu_celular = celular;
                        u.usu_direccion = direccion;
                        dc.SubmitChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch { return false; }
        }

        // ==============================================================
        // 18. CAMBIAR CONTRASEÑA (verificando la clave actual)
        // ==============================================================
        public static bool CambiarContrasena(int idUsuario, string claveActual, System.Data.Linq.Binary nuevaClaveEnc)
        {
            try
            {
                using (var dc = new DataClasses1DataContext())
                {
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsuario);
                    if (u != null)
                    {
                        string claveEnBd = dc.desencriptacon(u.usu_contraseña);
                        if (claveEnBd == claveActual)
                        {
                            u.usu_contraseña = nuevaClaveEnc;
                            dc.SubmitChanges();
                            return true;
                        }
                    }
                    return false;
                }
            }
            catch { return false; }
        }
    }
}