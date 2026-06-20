using System;
using System.Linq;
using System.Web.UI;
using Capa_Datos;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Estadisticas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["adm"] == null && Session["usu"] == null)
                Response.Redirect("../Seguridad/Login.aspx");

            if (!IsPostBack)
            {
                CargarDatosProducto();
            }
        }

        private void CargarDatosProducto()
        {
            // 1. LEER LA URL ENCRIPTADA
            string idEncriptado = Request.QueryString["pid"];

            if (string.IsNullOrEmpty(idEncriptado))
            {
                Response.Redirect("Catalogo.aspx");
                return;
            }

            try
            {
                // 2. DESENCRIPTAR EL ID (De Base64 a Texto, y de Texto a Entero)
                byte[] bytes = Convert.FromBase64String(idEncriptado);
                string idTexto = System.Text.Encoding.UTF8.GetString(bytes);
                int prodId = Convert.ToInt32(idTexto);

                // 3. BUSCAR EN LA BASE DE DATOS
                using (var dc = new DataClasses1DataContext())
                {
                    // Buscar la info general del producto
                    var producto = dc.tbl_pro.FirstOrDefault(p => p.pro_id == prodId);

                    if (producto != null)
                    {
                        // Llenar etiquetas HTML
                        lblCodigo.Text = "CÓDIGO: " + producto.pro_codigo;
                        lblNombre.Text = producto.pro_nombre;
                        lblPrecio.Text = producto.pro_precio.ToString("0.00");
                        lblStock.Text = producto.pro_stock.ToString();

                        // ==========================================
                        // 4. EL REPEATER (CARRUSEL DE IMÁGENES)
                        // ==========================================
                        // Traemos TODAS las fotos de este producto específico (1 a N)
                        var listaImagenes = dc.tbl_img.Where(i => i.pro_id == prodId).ToList();

                        if (listaImagenes.Count > 0)
                        {
                            rptCarrusel.DataSource = listaImagenes;
                            rptCarrusel.DataBind();
                        }
                        else
                        {
                            lblSinFotos.Visible = true;
                        }

                        // ==========================================
                        // 5. LOS DATOS PARA EL CHART (Simulación)
                        // ==========================================
                        // En la vida real esto saldría de un "SELECT COUNT(ventas)", 
                        // pero como no tenemos tabla de ventas, generamos datos simulados 
                        // basados en el ID del producto para que parezcan reales.
                        Random rnd = new Random(prodId);
                        int v1 = rnd.Next(5, 50);
                        int v2 = rnd.Next(10, 60);
                        int v3 = rnd.Next(2, 30);
                        int v4 = rnd.Next(15, 80);
                        int v5 = rnd.Next(5, 40);
                        int v6 = rnd.Next(20, 100);

                        // Formateamos como un arreglo de JavaScript ej: "[12, 45, 10, 33, 15, 80]"
                        string datosParaGrafico = $"[{v1}, {v2}, {v3}, {v4}, {v5}, {v6}]";

                        // Guardamos el texto en el HiddenField para que el JS lo lea y dibuje el gráfico
                        hfDatosGrafico.Value = datosParaGrafico;
                    }
                    else
                    {
                        Response.Redirect("Catalogo.aspx"); // Si el ID no existe en la BD
                    }
                }
            }
            catch (Exception)
            {
                // Si alguien intenta manipular la URL con texto que no es Base64, el código fallará aquí
                // Simplemente lo regresamos al catálogo para evitar pantallas de error amarillas
                Response.Redirect("Catalogo.aspx");
            }
        }
    }
}