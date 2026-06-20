using Capa_Datos;
using Capa_Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Capa_Negocio.CN_Producto;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Adm_Productos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["adm"] == null)
                Response.Redirect("../Seguridad/Login.aspx");

            if (!IsPostBack)
            {
                CargarProveedoresDdl();
                CargarTabla();
            }
        }

        // =====================================================
        // CRUD MANUAL Y GRIDVIEW PRINCIPAL
        // =====================================================
        private void CargarTabla()
        {
            int provId = Convert.ToInt32(ddlFiltroProv.SelectedValue);
            char estado = ddlFiltroEstado.SelectedValue[0];

            // Obtenemos los productos filtrados
            var productos = CN_Producto.BuscarProductos(txtBuscar.Text.Trim(), provId, 0, 0, estado);

            // 2. NUEVO: Lógica de Ordenamiento Dinámico
            if (ddlOrden != null && !string.IsNullOrEmpty(ddlOrden.SelectedValue))
            {
                switch (ddlOrden.SelectedValue)
                {
                    case "CodAsc":
                        productos = productos.OrderBy(p => p.pro_codigo).ToList(); break;
                    case "CodDesc":
                        productos = productos.OrderByDescending(p => p.pro_codigo).ToList(); break;
                    case "NomAsc":
                        productos = productos.OrderBy(p => p.pro_nombre).ToList(); break;
                    case "NomDesc":
                        productos = productos.OrderByDescending(p => p.pro_nombre).ToList(); break;
                    case "PreAsc":
                        productos = productos.OrderBy(p => p.pro_precio).ToList(); break;
                    case "PreDesc":
                        productos = productos.OrderByDescending(p => p.pro_precio).ToList(); break;
                }
            }

            // 3. Pintamos la tabla
            gvProductos.DataSource = productos;
            gvProductos.DataBind();

            // ==========================================
            // LOGICA PARA LAS ESTADÍSTICAS (CHART.JS)
            // ==========================================
            // Tomamos los 10 productos con mayor stock de la búsqueda actual
            var topProductos = productos.OrderByDescending(p => p.pro_stock).Take(10).ToList();

            if (topProductos.Count > 0)
            {
                // Formateamos los nombres como arreglo JSON: ["Laptop", "Mouse"]
                var nombresArray = topProductos.Select(p => "\"" + p.pro_nombre.Replace("\"", "'") + "\"").ToArray();
                hfGraficoNombres.Value = "[" + string.Join(",", nombresArray) + "]";

                // Formateamos los valores como arreglo JSON: [15, 50]
                var valoresArray = topProductos.Select(p => p.pro_stock.ToString()).ToArray();
                hfGraficoValores.Value = "[" + string.Join(",", valoresArray) + "]";
            }
            else
            {
                // Si la tabla está vacía, limpiamos el gráfico
                hfGraficoNombres.Value = "[]";
                hfGraficoValores.Value = "[]";
            }
        }



        private void CargarProveedoresDdl()
        {
            var activos = CN_Proveedor.ListarActivos();

            // Llenamos el dropdown del formulario
            ddlProveedor.DataSource = activos;
            ddlProveedor.DataTextField = "prov_nombre";
            ddlProveedor.DataValueField = "prov_id";
            ddlProveedor.DataBind();

            // Llenamos el dropdown del FILTRO
            ddlFiltroProv.DataSource = activos;
            ddlFiltroProv.DataTextField = "prov_nombre";
            ddlFiltroProv.DataValueField = "prov_id";
            ddlFiltroProv.DataBind();
            ddlFiltroProv.Items.Insert(0, new ListItem("Todos los Prov.", "0"));
        }

        protected void gvProductos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProductos.PageIndex = e.NewPageIndex;
            CargarTabla(); // Refresca en la nueva página
        }

        protected void FiltrosTabla_Changed(object sender, EventArgs e) { gvProductos.PageIndex = 0; CargarTabla(); }

        protected void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditarManual")
            {
                int idProd = Convert.ToInt32(e.CommandArgument);
                var pro = CN_Producto.ObtenerPorId(idProd);

                if (pro != null)
                {
                    hfIdProducto.Value = pro.pro_id.ToString();
                    lblTituloForm.Text = $"✏️ Editar Producto";

                    txtCodigo.Text = pro.pro_codigo;
                    txtNombre.Text = pro.pro_nombre;
                    txtDesc.Text = pro.pro_descripcion;
                    txtPrecio.Text = pro.pro_precio.ToString("0.00").Replace(",", ".");
                    txtStock.Text = pro.pro_stock.ToString();
                    ddlProveedor.ClearSelection();
                    divEstado.Visible = true;
                    ddlEstado.SelectedValue = pro.pro_estado.ToString();

                    // Verificamos si el proveedor está en la lista actual (activo)
                    if (ddlProveedor.Items.FindByValue(pro.prov_id.ToString()) != null)
                    {
                        ddlProveedor.SelectedValue = pro.prov_id.ToString();
                    }
                    else if (pro.prov_id != null)
                    {
                        // Si no está, significa que está INACTIVO. Lo buscamos en la BD.
                        var provInactivo = CN_Proveedor.ObtenerPorId(Convert.ToInt32(pro.prov_id));
                        if (provInactivo != null)
                        {
                            // Lo agregamos temporalmente a la lista solo para que se vea, con una etiqueta de aviso.
                            ddlProveedor.Items.Add(new ListItem(provInactivo.prov_nombre + " (Inactivo)", provInactivo.prov_id.ToString()));
                            ddlProveedor.SelectedValue = pro.prov_id.ToString();
                        }
                    }
                    else
                    {
                        // Si de verdad es NULL (Sin proveedor)
                        ddlProveedor.Items.Insert(0, new ListItem("Sin Proveedor", "0"));
                        ddlProveedor.SelectedValue = "0";
                    }
                    divEstado.Visible = true;
                    ddlEstado.SelectedValue = pro.pro_estado.ToString();

                    // Mostrar galería de fotos
                    pnlImagenes.Visible = true;
                    CargarImagenesGaleria(pro.pro_id);
                    CargarImagenesServidorDdl();

                    pnlLista.Visible = false;
                    pnlHerramientasExcel.Visible = false;
                    pnlFormulario.Visible = true;
                }

            }
            else if (e.CommandName == "BorradoLogico")
            {
                if (CN_Producto.CambiarEstado(id, 'I')) { CargarTabla(); }
            }
            else if (e.CommandName == "BorradoFisico")
            {
                if (CN_Producto.EliminarFisico(id)) { CargarTabla(); }
            }
            else if (e.CommandName == "VerDetalle")
            {
                var pro = CN_Producto.ObtenerPorId(id);
                string img = ResolveUrl(CN_Producto.ObtenerRutaImagenPrincipal(id));
                string html = $"<b>Precio:</b> ${pro.pro_precio} <br/> <b>Stock:</b> {pro.pro_stock} <br/> <b>Estado:</b> {(pro.pro_estado == 'A' ? "Activo" : "Inactivo")}";
                ScriptManager.RegisterStartupScript(this, GetType(), "modal", $"Swal.fire({{ title: '{pro.pro_nombre}', html: '{html}', imageUrl: '{img}', imageWidth: 200 }});", true);
            }
        }




        // =====================================================
        // MANEJO DEL PATH DE IMÁGENES (Subir y Borrar Físicamente)
        // =====================================================
        private void CargarImagenesGaleria(int idProd)
        {
            gvImagenes.DataSource = CN_Producto.ListarImagenes(idProd);
            gvImagenes.DataBind();
        }

        protected void btnNuevoManual_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            hfIdProducto.Value = "0";
            lblTituloForm.Text = "✨ Nuevo Producto";
            txtCodigo.Text = CN_Producto.GenerarSiguienteCodigo(); // Llama a nuestro nuevo método automático

            pnlImagenes.Visible = false; // No mostramos fotos en productos nuevos
            divEstado.Visible = false;

            pnlLista.Visible = false;
            pnlHerramientasExcel.Visible = false;
            pnlFormulario.Visible = true;
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = ""; txtDesc.Text = ""; txtPrecio.Text = ""; txtStock.Text = "";
            ddlProveedor.SelectedIndex = 0;
            chkEsPrincipal.Checked = false;
        }

        protected void btnSubirFoto_Click(object sender, EventArgs e)
        {
            if (fuSubirFoto.HasFile)
            {
                int idProd = Convert.ToInt32(hfIdProducto.Value);

                // 1. Extraemos la extensión real (.jpg, .png)
                string ext = System.IO.Path.GetExtension(fuSubirFoto.FileName).ToLower();

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                {
                    // 2. Creamos un nombre único para que no se sobreescriban fotos en el servidor
                    string nombreArchivo = $"prod_{idProd}_{DateTime.Now.Ticks}{ext}";

                    // 3. Convertimos la ruta virtual (~) a una ruta física real en el disco duro (Path)
                    string rutaFisica = Server.MapPath("~/ImagenesProductos/") + nombreArchivo;
                    string rutaVirtual = "~/ImagenesProductos/" + nombreArchivo;

                    try
                    {
                        // 4. Guardamos la imagen física en la carpeta
                        fuSubirFoto.SaveAs(rutaFisica);

                        // 5. Guardamos solo el texto de la ruta en SQL Server
                        CN_Producto.AgregarImagenPath(idProd, rutaVirtual, chkEsPrincipal.Checked);

                        ScriptManager.RegisterStartupScript(this, GetType(), "okFoto", "Swal.fire('Subida', 'La imagen se guardó en el servidor.', 'success');", true);
                        CargarImagenesGaleria(idProd); // Refrescamos el grid
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "errF", $"Swal.fire('Error de Escritura', 'Verifica los permisos de IIS. {ex.Message}', 'error');", true);
                    }
                }
            }
        }

        protected void gvImagenes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "BorrarFoto")
            {
                int idImg = Convert.ToInt32(e.CommandArgument);
                string rutaRelativa;

                // Borramos de SQL
                if (CN_Producto.EliminarImagen(idImg, out rutaRelativa))
                {
                    // Borramos físicamente del disco duro para ahorrar espacio en el Hosting
                    string rutaFisica = Server.MapPath(rutaRelativa);
                    if (System.IO.File.Exists(rutaFisica))
                    {
                        System.IO.File.Delete(rutaFisica);
                    }

                    CargarImagenesGaleria(Convert.ToInt32(hfIdProducto.Value));
                }
            }
        }

        protected void btnCancelarManual_Click(object sender, EventArgs e)
        {
            pnlLista.Visible = true;
            pnlHerramientasExcel.Visible = true;
            pnlFormulario.Visible = false;
        }

        protected void btnGuardarManual_Click(object sender, EventArgs e)
        {
            int idProd = Convert.ToInt32(hfIdProducto.Value);
            bool esNuevo = (idProd == 0);

            try
            {
                var pro = new tbl_pro
                {
                    pro_codigo = txtCodigo.Text.Trim(),
                    pro_nombre = txtNombre.Text.Trim(),
                    pro_descripcion = txtDesc.Text.Trim(),
                    pro_precio = Convert.ToDecimal(txtPrecio.Text.Replace(".", ",")),
                    pro_stock = Convert.ToInt32(txtStock.Text),
                    prov_id = Convert.ToInt32(ddlProveedor.SelectedValue),
                    pro_estado = esNuevo ? 'A' : ddlEstado.SelectedValue[0]
                };

                if (esNuevo)
                {
                    if (CN_Producto.Crear(pro))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "ok", "Swal.fire('Guardado', 'Producto creado. Ahora puedes editarlo para subirle fotos.', 'success');", true);
                        btnCancelarManual_Click(null, null); // Volver
                    }
                }
                else
                {
                    pro.pro_id = idProd;
                    if (CN_Producto.Editar(pro))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "ok", "Swal.fire('Actualizado', 'Los cambios fueron guardados.', 'success');", true);
                        btnCancelarManual_Click(null, null); // Volver
                    }
                }
                CargarTabla();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err", $"Swal.fire('Error', '{ex.Message}', 'error');", true);
            }
        }










        // =====================================================
        // SUBIR EL BANCO DE IMÁGENES (Paso 1)
        // =====================================================
        protected void btnSubirBanco_Click(object sender, EventArgs e)
        {
            if (fuBancoImagenes.HasFiles)
            {
                int contador = 0;
                string rutaFisicaCarpeta = Server.MapPath("~/ImagenesProductos/");

                foreach (var archivo in fuBancoImagenes.PostedFiles)
                {
                    string ext = System.IO.Path.GetExtension(archivo.FileName).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    {
                        // Guardamos el archivo con su nombre original para que el Excel lo pueda encontrar
                        string rutaDestino = System.IO.Path.Combine(rutaFisicaCarpeta, archivo.FileName);
                        archivo.SaveAs(rutaDestino);
                        contador++;
                    }
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "okBanco", $"Swal.fire('Bodega Lista', 'Se subieron {contador} imágenes al servidor.', 'success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "errBanco", "Swal.fire('Atención', 'Selecciona al menos una imagen.', 'warning');", true);
            }
        }

        // =====================================================
        // EXCEL: EXPORTAR CON COLUMNA DE FOTOS
        // =====================================================
        protected void btnDescargarActuales_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            // Cabecera estricta
            sb.AppendLine("Codigo,Nombre,Descripcion,Precio,Stock,Proveedor_ID,Imagenes");

            using (var dc = new Capa_Datos.DataClasses1DataContext())
            {
                // Traemos todos los productos registrados
                var listaActual = dc.tbl_pro.ToList();

                foreach (var p in listaActual)
                {
                    // 1. Limpiamos la descripción de comas y saltos de línea para no romper el CSV
                    string descLimpia = p.pro_descripcion?.Replace(",", " ").Replace("\n", " ").Replace("\r", "") ?? "";

                    // 2. Aseguramos que el precio mantenga el punto decimal
                    string precioStr = p.pro_precio.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

                    // 3. Traemos las fotos asociadas a este producto
                    var imagenes = dc.tbl_img.Where(img => img.pro_id == p.pro_id).ToList();
                    string fotosTexto = "";

                    if (imagenes.Count > 0)
                    {
                        // Extraemos solo el nombre limpio del archivo (de "~/ImagenesProductos/foto.jpg" a "foto.jpg")
                        var nombres = imagenes.Select(img => System.IO.Path.GetFileName(img.imgpro_path));

                        // IMPORTANTE: Unimos los nombres con PUNTO Y COMA (;) para no romper el formato CSV
                        fotosTexto = string.Join(";", nombres);
                    }

                    // 4. VALIDACIÓN DE NULOS: Si prov_id es null, exportamos un "0"
                    string idProveedorExport = p.prov_id.HasValue ? p.prov_id.Value.ToString() : "0";

                    // Escribimos la fila completa con el proveedor ya validado
                    sb.AppendLine($"{p.pro_codigo},{p.pro_nombre},{descLimpia},{precioStr},{p.pro_stock},{idProveedorExport},{fotosTexto}");
                }
            }

            // dESCARGUE EL ARCHIVO
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", $"attachment;filename=Inventario_{DateTime.Now:yyyyMMdd_HHmm}.csv");
            Response.Charset = "UTF-8";
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        // Forzamos la descarga del archivo con la fecha y hora actual
        Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", $"attachment;filename=Inventario_{DateTime.Now:yyyyMMdd_HHmm}.csv");
            Response.Charset = "UTF-8";
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        // =====================================================
        // EXCEL: PREVISUALIZAR Y LEER LA COLUMNA DE IMÁGENES
        // =====================================================
        protected void btnPrevisualizar_Click(object sender, EventArgs e)
        {
            if (!fuExcel.HasFile) return;

            try
            {
                string csvData = Encoding.UTF8.GetString(fuExcel.FileBytes);
                string[] filas = csvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                DataTable dtPrevia = new DataTable();
                dtPrevia.Columns.Add("Codigo", typeof(string));
                dtPrevia.Columns.Add("Nombre", typeof(string));
                dtPrevia.Columns.Add("Precio", typeof(string));
                dtPrevia.Columns.Add("Fotos", typeof(string)); // Nueva columna en la previa
                dtPrevia.Columns.Add("EsValido", typeof(bool));
                dtPrevia.Columns.Add("Mensaje", typeof(string));

                // AHORA USAMOS NUESTRO DTO
                List<ProductoExcelDTO> listaValidada = new List<ProductoExcelDTO>();
                bool hayErrores = false;

                for (int i = 1; i < filas.Length; i++)
                {
                    string[] columnas = filas[i].Split(',');
                    DataRow dr = dtPrevia.NewRow();

                    if (columnas.Length < 6)
                    {
                        dr["EsValido"] = false; dr["Mensaje"] = "Faltan columnas"; hayErrores = true;
                    }
                    else
                    {
                        string codigo = columnas[0].Trim();
                        string nombre = columnas[1].Trim();
                        string desc = columnas[2].Trim();

                        decimal precio = 0; int stock = 0; int provId = 0;
                        bool precioOk = decimal.TryParse(columnas[3].Replace(".", ","), out precio);
                        bool stockOk = int.TryParse(columnas[4], out stock);
                        bool provOk = int.TryParse(columnas[5], out provId);

                        // Si existe la columna 7, atrapamos los nombres de las fotos
                        string fotos = columnas.Length >= 7 ? columnas[6].Trim() : "";

                        dr["Codigo"] = codigo;
                        dr["Nombre"] = nombre;
                        dr["Precio"] = precioOk ? "$" + precio.ToString("0.00") : "Error";
                        dr["Fotos"] = fotos; // Mostramos qué fotos se intentarán vincular

                        if (!precioOk || !stockOk || !provOk)
                        {
                            dr["EsValido"] = false; dr["Mensaje"] = "Error numérico"; hayErrores = true;
                        }
                        else
                        {
                            var proveedor = CN_Proveedor.ObtenerPorId(provId);
                            if (proveedor == null)
                            {
                                dr["EsValido"] = false; dr["Mensaje"] = "Proveedor no existe"; hayErrores = true;
                            }
                            else
                            {
                                dr["EsValido"] = true; dr["Mensaje"] = "OK";

                                // Empaquetamos el producto y sus fotos en el DTO
                                listaValidada.Add(new ProductoExcelDTO
                                {
                                    Producto = new tbl_pro { pro_codigo = codigo, pro_nombre = nombre, pro_descripcion = desc, pro_precio = precio, pro_stock = stock, prov_id = provId, pro_estado = 'A' },
                                    NombresImagenes = fotos // Aquí va "laptop.jpg, lado.jpg"
                                });
                            }
                        }
                    }
                    dtPrevia.Rows.Add(dr);
                }

                gvPrevia.DataSource = dtPrevia;
                gvPrevia.DataBind();

                pnlLista.Visible = false; pnlVistaPrevia.Visible = true;

                if (hayErrores) { btnConfirmarCarga.Enabled = false; ScriptManager.RegisterStartupScript(this, GetType(), "err", "Swal.fire('Errores', 'Corrige el CSV.', 'error');", true); }
                else { btnConfirmarCarga.Enabled = true; Session["ListaMasivaDTO"] = listaValidada; }
            }
            catch (Exception ex) { ScriptManager.RegisterStartupScript(this, GetType(), "ex", $"Swal.fire('Error', '{ex.Message}', 'error');", true); }
        }

        // =====================================================
        // EXCEL: CONFIRMAR Y GUARDAR EN BASE DE DATOS
        // =====================================================
        protected void btnConfirmarCarga_Click(object sender, EventArgs e)
        {
            if (Session["ListaMasivaDTO"] != null)
            {
                var listaDTO = (List<ProductoExcelDTO>)Session["ListaMasivaDTO"];
                string rutaBaseFisica = Server.MapPath("~/ImagenesProductos/");

                try
                {
                    if (CN_Producto.CargaMasivaExcel(listaDTO, rutaBaseFisica))
                    {
                        Session.Remove("ListaMasivaDTO");
                        pnlVistaPrevia.Visible = false;
                        pnlLista.Visible = true;
                        CargarTabla();
                        ScriptManager.RegisterStartupScript(this, GetType(), "final", "Swal.fire('¡Magia Hecha!', 'Productos cargados y fotos vinculadas exitosamente.', 'success');", true);
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "exFinal", $"Swal.fire('Error Grave', '{ex.Message}', 'error');", true);
                }
            }
        }


        protected void btnCancelarCarga_Click(object sender, EventArgs e)
        {
            Session.Remove("ListaMasivaDTO");
            pnlVistaPrevia.Visible = false;
            pnlLista.Visible = true;
        }









        // 1. Método que lee los archivos físicos de la carpeta
        private void CargarImagenesServidorDdl()
        {
            string rutaFisica = Server.MapPath("~/ImagenesProductos/");

            ddlImagenesServidor.Items.Clear();
            ddlImagenesServidor.Items.Add(new ListItem("-- Seleccione de la bodega --", ""));

            if (System.IO.Directory.Exists(rutaFisica))
            {
                // Leemos todos los archivos y filtramos solo las fotos
                var archivos = System.IO.Directory.GetFiles(rutaFisica)
                    .Select(f => System.IO.Path.GetFileName(f))
                    .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png") || f.EndsWith(".jpeg"))
                    .OrderBy(f => f)
                    .ToList();

                foreach (var archivo in archivos)
                {
                    ddlImagenesServidor.Items.Add(new ListItem(archivo, archivo));
                }
            }
        }

        // 2. Método para el botón "Vincular Existente"
        protected void btnVincularExistente_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlImagenesServidor.SelectedValue))
            {
                int idProd = Convert.ToInt32(hfIdProducto.Value);
                string nombreArchivo = ddlImagenesServidor.SelectedValue;

                // Creamos la ruta virtual
                string rutaVirtual = "~/ImagenesProductos/" + nombreArchivo;

                // Guardamos en la base de datos
                CN_Producto.AgregarImagenPath(idProd, rutaVirtual, chkEsPrincipal.Checked);

                // Refrescamos la tablita de fotos y avisamos al usuario
                CargarImagenesGaleria(idProd);
                ScriptManager.RegisterStartupScript(this, GetType(), "okVinc", "Swal.fire('Vinculada', 'Imagen enlazada correctamente al producto.', 'success');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "errVinc", "Swal.fire('Atención', 'Selecciona una imagen de la lista.', 'warning');", true);
            }
        }




    }
}