using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Capa_Datos;


namespace MSeguridad_PT.Mantenimiento
{
    public partial class Adm : System.Web.UI.Page
    {
        DataClasses1DataContext dc = new DataClasses1DataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargar_bloqueados();
                cargar_estadisticas();
            }
        }

        // =======================================================
        // MÉTODO NUEVO: CARGAR TARJETAS SUPERIORES
        // =======================================================
        private void cargar_estadisticas()
        {
            try
            {
                // Contar Jugadores (tusu_id == 2)
                int totalJugadores = dc.tbl_usuario.Count(x => x.tusu_id == 2);
                lblTotalJugadores.Text = totalJugadores.ToString();

                // Contar Bloqueados (intentos >= 3 o estado 'B')
                int totalBloqueados = dc.tbl_usuario.Count(x => x.usu_intentos >= 3 || x.usu_estado == 'B');
                lblBloqueados.Text = totalBloqueados.ToString();

                // Contar Administradores (tusu_id == 1)
                int totalAdmins = dc.tbl_usuario.Count(x => x.tusu_id == 1);
                lblAdmins.Text = totalAdmins.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar estadísticas: " + ex.Message);
            }
        }

        // =======================================================
        // MÉTODOS DE LA TABLA DE DESBLOQUEO
        // =======================================================
        private void cargar_bloqueados()
        {
            try
            {
                var bloqueados = dc.tbl_usuario.Where(x => x.usu_intentos >= 3 || x.usu_estado == 'B').ToList();
                gvUsuariosBloqueados.DataSource = bloqueados;
                gvUsuariosBloqueados.DataBind();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"Swal.fire('Error', 'No se pudieron cargar los datos: {ex.Message}', 'error');", true);
            }
        }

        protected void gvUsuariosBloqueados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Desbloquear")
            {
                try
                {
                    int idUsu = Convert.ToInt32(e.CommandArgument);
                    var u = dc.tbl_usuario.FirstOrDefault(x => x.usu_id == idUsu);

                    if (u != null)
                    {
                        u.usu_intentos = 0;
                        u.usu_estado = 'A';
                        dc.SubmitChanges();

                        // Recargamos la tabla y las estadísticas para que los números se actualicen en vivo
                        cargar_bloqueados();
                        cargar_estadisticas();

                        ScriptManager.RegisterStartupScript(this, GetType(), "Exito", "Swal.fire('Desbloqueado', 'El usuario ha recuperado su acceso exitosamente.', 'success');", true);
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"Swal.fire('Error', 'Hubo un problema: {ex.Message}', 'error');", true);
                }
            }
        }
    }
}