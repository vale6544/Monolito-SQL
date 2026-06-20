using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Capa_Datos;
using Capa_Negocio;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Adm_Proveedores : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        
        {
            if (Session["adm"] == null)
                Response.Redirect("../Seguridad/Login.aspx");

            if (!IsPostBack)
            {
                CargarTabla();
            }
        }

        // =====================================================
        // CARGA DE TABLA Y FILTROS
        // =====================================================
        private void CargarTabla()
        {
            char estado = ddlFiltroEstado.SelectedValue[0];
            gvProveedores.DataSource = CN_Proveedor.BuscarProveedores(txtBuscar.Text.Trim(), estado);
            gvProveedores.DataBind();
        }

        protected void FiltrosTabla_Changed(object sender, EventArgs e)
        {
            gvProveedores.PageIndex = 0;
            CargarTabla();
        }

        protected void gvProveedores_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProveedores.PageIndex = e.NewPageIndex;
            CargarTabla();
        }

        // =====================================================
        // ACCIONES DEL GRID (Ver, Editar, Borrar)
        // =====================================================
        protected void gvProveedores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idProv = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "VerDetalle")
            {
                var prov = CN_Proveedor.ObtenerPorId(idProv);
                string estadoTexto = prov.prov_estado == 'A' ? "<span style='color:green'>Activo</span>" : "<span style='color:red'>Inactivo</span>";
                string htmlModal = $"<b>Contacto:</b> {prov.prov_contacto} <br/> <br/> <b>Estado:</b> {estadoTexto}";

                ScriptManager.RegisterStartupScript(this, GetType(), "modal",
                    $"Swal.fire({{ title: '🏢 {prov.prov_nombre}', html: \"{htmlModal}\", icon: 'info', confirmButtonColor: '#7c3aed' }});", true);
            }
            else if (e.CommandName == "EditarManual")
            {
                var prov = CN_Proveedor.ObtenerPorId(idProv);
                if (prov != null)
                {
                    hfIdProveedor.Value = prov.prov_id.ToString();
                    lblTituloForm.Text = $"✏️ Editar Proveedor";

                    txtNombre.Text = prov.prov_nombre;
                    txtContacto.Text = prov.prov_contacto;

                    divEstado.Visible = true;
                    ddlEstado.SelectedValue = prov.prov_estado.ToString();

                    pnlLista.Visible = false;
                    pnlFormulario.Visible = true;
                }
            }
            else if (e.CommandName == "BorradoLogico")
            {
                var prov = CN_Proveedor.ObtenerPorId(idProv);
                char nuevoEstado = prov.prov_estado == 'A' ? 'I' : 'A'; // Alterna entre Activo e Inactivo

                if (CN_Proveedor.CambiarEstado(idProv, nuevoEstado)) { CargarTabla(); }
            }
            else if (e.CommandName == "BorradoFisico")
            {
                if (CN_Proveedor.EliminarFisico(idProv))
                {
                    CargarTabla();
                    ScriptManager.RegisterStartupScript(this, GetType(), "okDel", "Swal.fire('Eliminado', 'Proveedor borrado de la BD.', 'success');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "errDel", "Swal.fire('Error', 'No se pudo eliminar. Verifique que no tenga productos asociados.', 'error');", true);
                }
            }
        }

        // =====================================================
        // FORMULARIO (Crear / Actualizar)
        // =====================================================
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            hfIdProveedor.Value = "0";
            lblTituloForm.Text = "✨ Nuevo Proveedor";
            divEstado.Visible = false;

            pnlLista.Visible = false;
            pnlFormulario.Visible = true;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtContacto.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "val", "Swal.fire('Faltan Datos', 'El nombre y el contacto son obligatorios.', 'warning');", true);
                return;
            }

            int idProv = Convert.ToInt32(hfIdProveedor.Value);
            bool esNuevo = idProv == 0;

            try
            {
                var prov = new tbl_prov
                {
                    prov_nombre = txtNombre.Text.Trim(),
                    prov_contacto = txtContacto.Text.Trim(),
                    prov_estado = esNuevo ? 'A' : ddlEstado.SelectedValue[0]
                };

                if (esNuevo)
                {
                    if (CN_Proveedor.Crear(prov))
                        Volver("Proveedor registrado exitosamente.", "success");
                }
                else
                {
                    prov.prov_id = idProv;
                    if (CN_Proveedor.Editar(prov))
                        Volver("Proveedor actualizado correctamente.", "success");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ex", $"Swal.fire('Error', '{ex.Message}', 'error');", true);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Volver(null, null);
        }

        private void Volver(string mensaje, string tipo)
        {
            LimpiarFormulario();
            CargarTabla();
            pnlFormulario.Visible = false;
            pnlLista.Visible = true;

            if (!string.IsNullOrEmpty(mensaje))
                ScriptManager.RegisterStartupScript(this, GetType(), "msg", $"Swal.fire('¡Listo!', '{mensaje}', '{tipo}');", true);
        }

        private void LimpiarFormulario()
        {
            hfIdProveedor.Value = "0";
            txtNombre.Text = "";
            txtContacto.Text = "";
        }
    }
}