using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Capa_Datos;
using Capa_Negocio;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Catalogo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["adm"] == null && Session["usu"] == null) Response.Redirect("../Seguridad/Login.aspx");
            if (!IsPostBack) { CargarFiltroProveedores(); CargarCatalogo(); CargarCarruselGlobal(); }
        }

        private void CargarFiltroProveedores()
        {
            ddlProveedorFiltro.DataSource = CN_Proveedor.ListarActivos();
            ddlProveedorFiltro.DataTextField = "prov_nombre";
            ddlProveedorFiltro.DataValueField = "prov_id";
            ddlProveedorFiltro.DataBind();
            ddlProveedorFiltro.Items.Insert(0, new ListItem("Todos", "0"));
        }

        private void CargarCatalogo()
        {
            decimal.TryParse(txtPrecioMax.Text, out decimal max);
            gvCatalogo.DataSource = CN_Producto.BuscarProductos(txtBusquedaGlobal.Text.Trim(), Convert.ToInt32(ddlProveedorFiltro.SelectedValue), 0, max, 'A');
            gvCatalogo.DataBind();
        }

        private void CargarCarruselGlobal()
        {
            using (var dc = new DataClasses1DataContext())
            {
                // Traemos las últimas 8 imágenes subidas al sistema
                rptCarruselGlobal.DataSource = dc.tbl_img.OrderByDescending(x => x.imgpro_id).Take(8).ToList();
                rptCarruselGlobal.DataBind();
            }
        }

        protected void AplicarFiltros_Click(object sender, EventArgs e) { gvCatalogo.PageIndex = 0; CargarCatalogo(); }
        protected void btnLimpiarFiltros_Click(object sender, EventArgs e) { txtBusquedaGlobal.Text = ""; txtPrecioMax.Text = ""; ddlProveedorFiltro.SelectedIndex = 0; CargarCatalogo(); }
        protected void gvCatalogo_PageIndexChanging(object sender, GridViewPageEventArgs e) { gvCatalogo.PageIndex = e.NewPageIndex; CargarCatalogo(); }
        protected string ObtenerFotoProducto(object id)
        {
            try
            {
                int proId = Convert.ToInt32(id);

                // Conectamos directo a la BD desde aquí para no fallar
                using (var dc = new Capa_Datos.DataClasses1DataContext())
                {
                    // Buscamos la primera foto que le pertenezca a este producto
                    var foto = dc.tbl_img.FirstOrDefault(x => x.pro_id == proId);

                    if (foto != null && !string.IsNullOrEmpty(foto.imgpro_path))
                    {
                        // Si la encuentra, transformamos el "~/" para que el navegador lo entienda
                        return ResolveUrl(foto.imgpro_path);
                    }
                }

                // Si el producto no tiene fotos en la tabla tbl_img, mandamos un comodín
                return ResolveUrl("~/ImagenesProductos/default.png");
            }
            catch
            {
                return ResolveUrl("~/ImagenesProductos/default.png");
            }
        }
        protected void gvCatalogo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerDetalle")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                var pro = CN_Producto.ObtenerPorId(id);

                // AQUÍ USAMOS LA FUNCIÓN SEGURA PARA SACAR LA RUTA
                string img = ObtenerFotoProducto(id);

                string html = $"<div class='text-left'><p><b>Código:</b> {pro.pro_codigo}</p><p><b>Descripción:</b> {pro.pro_descripcion}</p><p><b>Stock Disponible:</b> {pro.pro_stock} uds.</p></div>";

                ScriptManager.RegisterStartupScript(this, GetType(), "modal",
                    $"Swal.fire({{ title: '{pro.pro_nombre}', html: \"{html}\", imageUrl: '{img}', imageWidth: 250, confirmButtonColor: '#7c3aed' }});", true);
            }
        }
    }
}