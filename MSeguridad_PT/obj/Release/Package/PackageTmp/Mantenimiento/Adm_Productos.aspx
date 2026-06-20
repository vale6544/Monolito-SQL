<%@ Page Title="Gestión de Productos" Language="C#" MasterPageFile="~/Mantenimiento/Principal.Master" AutoEventWireup="true" CodeBehind="Adm_Productos.aspx.cs" Inherits="MSeguridad_PT.Mantenimiento.Adm_Productos" EnableViewStateMac="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
        /* Estilos de paginación para que combine con el catálogo */
        .pager-style table { margin: 1rem 0; }
        .pager-style td { padding: 0 4px; }
        .pager-style a, .pager-style span { 
            display: inline-block; padding: 4px 10px; border-radius: 4px; 
            font-weight: bold; text-decoration: none; font-size: 0.8rem;
        }
        .pager-style a { background-color: #334155; color: #cbd5e1; border: 1px solid #475569; }
        .pager-style a:hover { background-color: #7c3aed; color: white; }
        .pager-style span { background-color: #9333ea; color: white; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />



    <div class="mb-6 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <h2 class="text-3xl font-bold text-white tracking-wider">
            Gestión de <span class="text-purple-500">Productos</span>
        </h2>
        <asp:Button ID="btnNuevoManual" runat="server" Text="+ Nuevo Producto" 
            CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2 px-5 rounded-lg transition-all shadow-md" 
            OnClick="btnNuevoManual_Click" />
    </div>


    <asp:Panel ID="pnlBancoImagenes" runat="server" CssClass="mb-4 p-4 bg-slate-900 border border-slate-700 rounded-xl shadow-md flex flex-wrap items-center justify-between gap-4">
        <div class="flex items-center gap-3">
            <span class="text-2xl">📸</span>
            <div>
                <h4 class="text-sm font-bold text-white">1. Bodega de Imágenes Previas</h4>
                <p class="text-xs text-slate-400">Sube las fotos de tus productos aquí antes de subir el Excel.</p>
            </div>
        </div>
        
        <div class="flex flex-wrap items-center gap-3">
            <asp:FileUpload ID="fuBancoImagenes" runat="server" AllowMultiple="true" accept=".jpg,.jpeg,.png"
                CssClass="text-xs text-slate-400 file:mr-2 file:py-1.5 file:px-3 file:rounded file:border-0 file:text-xs file:font-bold file:bg-purple-600 file:text-white hover:file:bg-purple-700 w-64" />
            
            <asp:Button ID="btnSubirBanco" runat="server" Text="☁️ Subir al Servidor" 
                CssClass="bg-purple-600 hover:bg-purple-500 text-white font-bold py-1.5 px-4 rounded text-xs transition-all shadow-md" 
                OnClick="btnSubirBanco_Click" />
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlHerramientasExcel" runat="server" CssClass="mb-6 p-4 bg-slate-800/80 border border-slate-700 rounded-xl shadow-md flex flex-wrap items-center justify-between gap-4">
        <div class="flex items-center gap-3">
            <span class="text-2xl"></span>
            <div>
                <h4 class="text-sm font-bold text-white">Herramientas de Lote</h4>
                <p class="text-xs text-slate-400">Exporta o reemplaza el inventario completo.</p>
            </div>
        </div>
        
        <div class="flex flex-wrap items-center gap-3">
            <asp:Button ID="btnDescargarActuales" runat="server" Text="Exportar CSV" 
                CssClass="bg-slate-700 hover:bg-slate-600 text-white font-bold py-1.5 px-4 rounded text-xs transition-all border border-slate-600" 
                OnClick="btnDescargarActuales_Click" />
            
            <div class="h-6 w-px bg-slate-600 hidden sm:block"></div>
            
            <asp:FileUpload ID="fuExcel" runat="server" accept=".csv"
                onchange="if(!this.value.match(/\.(csv)$/i)) { Swal.fire('Formato Inválido','Solo archivos CSV.','error'); this.value=''; }"
                CssClass="text-xs text-slate-400 file:mr-2 file:py-1.5 file:px-3 file:rounded file:border-0 file:text-xs file:font-bold file:bg-blue-600 file:text-white hover:file:bg-blue-700 w-56" />
            
            <asp:Button ID="btnPrevisualizar" runat="server" Text="Previsualizar" 
                CssClass="bg-blue-600 hover:bg-blue-500 text-white font-bold py-1.5 px-4 rounded text-xs transition-all shadow-md" 
                OnClick="btnPrevisualizar_Click" />
        </div>
    </asp:Panel>

<asp:Panel ID="pnlLista" runat="server" Visible="true">
        <div class="mb-5 flex flex-wrap gap-3 items-end">
            <div class="flex-1 min-w-[200px]">
                <label class="text-xs text-slate-400 mb-1 block">Buscar</label>
                <asp:TextBox ID="txtBuscar" runat="server" AutoPostBack="true" OnTextChanged="FiltrosTabla_Changed" placeholder="Código o Nombre..." CssClass="w-full rounded-lg bg-slate-800 border border-slate-600 text-white px-4 py-2 focus:border-purple-500" />
            </div>
            <div class="w-48">
                <label class="text-xs text-slate-400 mb-1 block">Proveedor</label>
                <asp:DropDownList ID="ddlFiltroProv" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FiltrosTabla_Changed" CssClass="w-full rounded-lg bg-slate-800 border border-slate-600 text-white px-3 py-2"></asp:DropDownList>
            </div>
            <div class="w-32">
                <label class="text-xs text-slate-400 mb-1 block">Estado</label>
                <asp:DropDownList ID="ddlFiltroEstado" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FiltrosTabla_Changed" CssClass="w-full rounded-lg bg-slate-800 border border-slate-600 text-white px-3 py-2">
                    <asp:ListItem Text="Todos" Value="T" />
                    <asp:ListItem Text="Activos" Value="A" />
                    <asp:ListItem Text="Inactivos" Value="I" />
                </asp:DropDownList>
            </div>
        </div>

        <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-5 pt-6 pb-4 shadow-xl">
            <div class="max-w-full overflow-x-auto pb-4">
                <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False" CssClass="w-full table-auto text-sm text-left min-w-[800px]" GridLines="None" AllowPaging="True" PageSize="8" OnPageIndexChanging="gvProductos_PageIndexChanging" OnRowCommand="gvProductos_RowCommand" DataKeyNames="pro_id">
                    <HeaderStyle CssClass="bg-slate-900 text-slate-300 uppercase font-semibold text-xs" />
                    <RowStyle CssClass="border-b border-slate-700 hover:bg-slate-700/50 transition-colors h-14" />
                    <PagerStyle CssClass="pager-style" />
                    <Columns>
                        <asp:BoundField DataField="pro_codigo" HeaderText="CÓDIGO" ItemStyle-CssClass="py-3 px-3 text-purple-400 font-mono font-bold" />
                        <asp:BoundField DataField="pro_nombre" HeaderText="NOMBRE" ItemStyle-CssClass="py-3 px-3 text-white font-bold" />
                        <asp:BoundField DataField="pro_precio" HeaderText="PRECIO" DataFormatString="${0:F2}" ItemStyle-CssClass="py-3 px-3 text-emerald-400 font-bold" />
                        <asp:BoundField DataField="pro_stock" HeaderText="STOCK" ItemStyle-CssClass="py-3 px-3 text-slate-300" />
                        
                        <asp:TemplateField HeaderText="ESTADO" ItemStyle-CssClass="py-3 px-3">
                            <ItemTemplate>
                                <span class='<%# (char)Eval("pro_estado") == "A"[0] ? "text-emerald-400 font-bold" : "text-red-400 font-bold" %>'>
                                    <%# (char)Eval("pro_estado") == "A"[0] ? "Activo" : "Inactivo" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="ACCIONES" ItemStyle-CssClass="py-3 px-3 text-right">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnVer" runat="server" ToolTip="Ver Detalles" CommandName="VerDetalle" CommandArgument='<%# Eval("pro_id") %>' CssClass="inline-flex items-center justify-center bg-blue-600 hover:bg-blue-500 text-white p-1.5 rounded text-xs mr-1 w-7 h-7 align-middle">
                                    <svg width="16" height="16" viewBox="0 0 64 64" version="1.1" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" xml:space="preserve" style="fill-rule:evenodd;clip-rule:evenodd;stroke-linejoin:round;stroke-miterlimit:2;">
                                        <path fill="currentColor" d="M32.513,13.926c10.574,0.15 19.249,9.657 23.594,17.837c0,0 -1.529,3.129 -2.963,5.132c-0.694,0.969 -1.424,1.913 -2.191,2.826c-0.547,0.65 -1.112,1.283 -1.698,1.898c-5.237,5.5 -12.758,9.603 -20.7,8.01c-8.823,-1.77 -16.02,-9.33 -20.346,-17.461c0,0 1.536,-3.132 2.978,-5.132c0.646,-0.897 1.324,-1.77 2.034,-2.617c0.544,-0.649 1.108,-1.282 1.691,-1.897c4.627,-4.876 10.564,-8.63 17.601,-8.596Zm-0.037,4c-5.89,-0.022 -10.788,3.267 -14.663,7.35c-0.527,0.555 -1.035,1.127 -1.527,1.713c-0.647,0.772 -1.265,1.569 -1.854,2.386c-0.589,0.816 -1.193,1.846 -1.672,2.721c3.814,6.409 9.539,12.198 16.582,13.611c6.563,1.317 12.688,-2.301 17.016,-6.846c0.529,-0.555 1.04,-1.128 1.534,-1.715c0.7,-0.833 1.366,-1.694 1.999,-2.579c0.586,-0.819 1.189,-1.851 1.667,-2.727c-3.958,-6.625 -10.73,-13.784 -19.082,-13.914Z"/>
                                        <path fill="currentColor" d="M32.158,23.948c4.425,0 8.018,3.593 8.018,8.017c0,4.425 -3.593,8.017 -8.018,8.017c-4.424,0 -8.017,-3.592 -8.017,-8.017c0,-4.424 3.593,-8.017 8.017,-8.017Zm0,4.009c2.213,0 4.009,1.796 4.009,4.008c0,2.213 -1.796,4.009 -4.009,4.009c-2.212,0 -4.008,-1.796 -4.008,-4.009c0,-2.212 1.796,-4.008 4.008,-4.008Z"/>
                                    </svg>
                                </asp:LinkButton>                                
                                <asp:LinkButton ID="btnEditar" runat="server" ToolTip="Editar" CommandName="EditarManual" CommandArgument='<%# Eval("pro_id") %>' CssClass="inline-flex items-center justify-center bg-slate-600 hover:bg-slate-500 text-white p-1.5 rounded text-xs mr-1 w-7 h-7 align-middle"> 
                                    <svg viewBox="0 0 48 48" width="16" height="16" xmlns="http://www.w3.org/2000/svg"> <g fill="currentColor">
                                            <path d="M16,0H8C6.3,0,5,1.3,5,3v42c0,1.7,1.3,3,3,3h8c1.7,0,3-1.3,3-3V3C19,1.3,17.7,0,16,0z M17,45 c0,0.6-0.4,1-1,1H8c-0.6,0-1-0.4-1-1v-2h4v-2H7v-2h2v-2H7v-2h2v-2H7v-2h4v-2H7v-2h2v-2H7v-2h2v-2H7v-2h4v-2H7v-2h2v-2H7v-2h2V9 H7V7h4V5H7V3c0-0.6,0.4-1,1-1h8c0.6,0,1,0.4,1,1V45z"/>
                                            <path d="M40,0h-8c-1.7,0-3,1.3-3,3v34.2l4.3,8.7c0.9,1.8,2.1,2,2.7,2s1.8-0.3,2.7-2l4.3-8.7V3 C43,1.3,41.7,0,40,0z M33.8,42.4l-2.5-5.1c1.1-1.5,2.9-2.3,4.7-2.3c1.9,0,3.6,0.9,4.7,2.3l-2.5,5.1 C36.8,41.9,35.2,41.9,33.8,42.4z M32,2h8c0.6,0,1,0.4,1,1v31.8c-1.1-0.9-2.5-1.5-4-1.7V12h-2v21.1c-1.5,0.2-2.9,0.8-4,1.7V3 C31,2.4,31.4,2,32,2z"/>
                                            <rect height="2" width="10" x="31" y="11"/>
                                            <rect height="2" width="10" x="31" y="7"/> </g>  </svg>
                                </asp:LinkButton> 
                                <asp:Button ID="btnDesactivar" runat="server" Text="⚠️" ToolTip="Borrado Lógico" CommandName="BorradoLogico" CommandArgument='<%# Eval("pro_id") %>' CssClass="bg-orange-600 hover:bg-orange-500 text-white p-1.5 rounded text-xs mr-1" OnClientClick="return confirm('¿Desactivar este producto?');" />
                                <asp:Button ID="btnEliminar" runat="server" Text="🗑️" ToolTip="Borrado Físico" CommandName="BorradoFisico" CommandArgument='<%# Eval("pro_id") %>' CssClass="bg-red-600 hover:bg-red-500 text-white p-1.5 rounded text-xs" OnClientClick="return confirm('¡PELIGRO! ¿Borrar definitivamente de la base de datos?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="p-8 text-center text-slate-400 font-bold">No hay productos registrados.</div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>


            <div class="border-t border-slate-700 pt-3 mt-1 flex flex-wrap justify-between items-center bg-slate-900/50 p-3 rounded-lg">
                <div class="flex items-center gap-2">
                    <span class="text-xs font-bold text-slate-400 uppercase tracking-wider">Ordenar Tabla:</span>
                    <asp:DropDownList ID="ddlOrden" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FiltrosTabla_Changed" CssClass="rounded-lg bg-slate-800 border border-slate-600 text-slate-300 px-3 py-1.5 text-xs focus:border-purple-500">
                        <asp:ListItem Text="Por Defecto (Más Recientes)" Value="Defecto" />
                        <asp:ListItem Text="Código (Ascendente)" Value="CodAsc" />
                        <asp:ListItem Text="Código (Descendente)" Value="CodDesc" />
                        <asp:ListItem Text="Nombre (A - Z)" Value="NomAsc" />
                        <asp:ListItem Text="Nombre (Z - A)" Value="NomDesc" />
                        <asp:ListItem Text="Menor Precio" Value="PreAsc" />
                        <asp:ListItem Text="Mayor Precio" Value="PreDesc" />
                    </asp:DropDownList>
                </div>
            </div>


        </div>
            <!-- ========================================== -->
                <!-- SECCIÓN DE ESTADÍSTICAS (CHART.JS)         -->
                <!-- ========================================== -->
                <div class="mt-8 rounded-2xl border border-slate-700 bg-slate-800/80 p-5 shadow-xl">
                    <h3 class="text-lg font-bold text-white mb-4">Estadísticas - Unidades en Stock</h3>
                    <div class="bg-slate-900 rounded-lg p-4 border border-slate-700 h-72 w-full flex justify-center">
                        <canvas id="graficoEstadisticas"></canvas>
                    </div>
            
                    <!-- HiddenFields para transportar datos de C# a JavaScript -->
                    <asp:HiddenField ID="hfGraficoNombres" runat="server" />
                    <asp:HiddenField ID="hfGraficoValores" runat="server" />
                </div>

                <script>
                    let miGraficoProductos;

                    function renderizarGrafico() {
                        const nombresStr = document.getElementById('<%= hfGraficoNombres.ClientID %>').value;
                        const valoresStr = document.getElementById('<%= hfGraficoValores.ClientID %>').value;

                        if (nombresStr && valoresStr) {
                            const nombres = JSON.parse(nombresStr);
                            const valores = JSON.parse(valoresStr);
                            const ctx = document.getElementById('graficoEstadisticas').getContext('2d');

                            // Destruir el gráfico anterior si existe para redibujar al filtrar
                            if (miGraficoProductos) {
                                miGraficoProductos.destroy(); 
                            }

                            miGraficoProductos = new Chart(ctx, {
                                type: 'bar', // Tipo barra
                                data: {
                                    labels: nombres,
                                    datasets: [{
                                        label: 'Unidades Disponibles (Stock)',
                                        data: valores,
                                        backgroundColor: 'rgba(124, 58, 237, 0.5)', // Morado Tailwind
                                        borderColor: 'rgba(124, 58, 237, 1)',
                                        borderWidth: 2,
                                        borderRadius: 4
                                    }]
                                },
                                options: {
                                    responsive: true,
                                    maintainAspectRatio: false,
                                    scales: {
                                        y: { beginAtZero: true, grid: { color: '#334155' }, ticks: { color: '#94a3b8' } },
                                        x: { grid: { color: '#334155' }, ticks: { color: '#94a3b8' } }
                                    },
                                    plugins: {
                                        legend: { labels: { color: '#e2e8f0' } }
                                    }
                                }
                            });
                        }
                    }

                    // Renderizar al cargar la página
                    document.addEventListener("DOMContentLoaded", renderizarGrafico);
            
                    // Re-renderizar si la página hace postback parcial (filtros)
                    if (typeof Sys !== 'undefined') {
                        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(renderizarGrafico);
                    }
                </script>

    </asp:Panel>

    <asp:Panel ID="pnlVistaPrevia" runat="server" Visible="false">
        <div class="rounded-2xl border border-yellow-600 bg-slate-800/90 p-6 shadow-2xl mb-6">
            <h3 class="text-xl font-bold text-yellow-500 mb-2">Vista Previa de Carga Masiva</h3>
            <p class="text-sm text-slate-300 mb-4">Si confirmas, se borrarán los productos actuales y se reemplazarán por esta lista.</p>
            
            <div class="max-w-full overflow-x-auto max-h-80 custom-scrollbar mb-4 border border-slate-700 rounded-lg">
                <asp:GridView ID="gvPrevia" runat="server" AutoGenerateColumns="False" CssClass="w-full text-xs text-left" GridLines="None">
                    <HeaderStyle CssClass="bg-slate-900 text-slate-300 font-semibold sticky top-0" />
                    <RowStyle CssClass="border-b border-slate-700" />
                    <Columns>
                        <asp:BoundField DataField="Codigo" HeaderText="Código" ItemStyle-CssClass="p-2 text-white" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" ItemStyle-CssClass="p-2 text-slate-300" />
                        <asp:BoundField DataField="Precio" HeaderText="Precio" ItemStyle-CssClass="p-2 text-emerald-400" />
                        <asp:TemplateField HeaderText="Estado Validación" ItemStyle-CssClass="p-2">
                            <ItemTemplate>
                                <span class='<%# (bool)Eval("EsValido") ? "text-emerald-400 font-bold" : "text-red-400 font-bold" %>'>
                                    <%# Eval("Mensaje") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="flex justify-end gap-3">
                <asp:Button ID="btnCancelarCarga" runat="server" Text="Cancelar" CssClass="bg-slate-600 hover:bg-slate-500 text-white font-bold py-2 px-4 rounded-lg" OnClick="btnCancelarCarga_Click" />
                <asp:Button ID="btnConfirmarCarga" runat="server" Text="APLICAR REEMPLAZO MASIVO" CssClass="bg-red-600 hover:bg-red-700 text-white font-bold py-2 px-4 rounded-lg shadow-md" OnClick="btnConfirmarCarga_Click" OnClientClick="return confirm('¿Borrar todo y reemplazar?');" />
            </div>
        </div>
    </asp:Panel>

<!-- ========================================== -->
    <!-- PANEL 3: FORMULARIO MANUAL Y FOTOS         -->
    <!-- ========================================== -->
    <asp:Panel ID="pnlFormulario" runat="server" Visible="false">
        <asp:HiddenField ID="hfIdProducto" runat="server" Value="0" />

        <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-6 py-8 shadow-xl max-w-4xl mx-auto mt-4">
            <h3 class="text-xl font-bold text-white mb-6">
                <asp:Label ID="lblTituloForm" runat="server" Text="Nuevo Producto"></asp:Label>
            </h3>
            
            <div class="grid grid-cols-1 gap-5 md:grid-cols-2">
                <!-- Se bloqueó el textbox con ReadOnly="true" y un color más oscuro -->
                <div>
                    <label class="block text-xs text-slate-400 mb-1">Código Único (Automático)</label>
                    <asp:TextBox ID="txtCodigo" runat="server" ReadOnly="true" CssClass="w-full rounded-lg bg-slate-950 border border-slate-700 text-slate-500 font-mono px-3 py-2 cursor-not-allowed" />
                </div>
                <div>
                    <label class="block text-xs text-slate-400 mb-1">Proveedor *</label>
                    <asp:DropDownList ID="ddlProveedor" runat="server" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-3 py-2"></asp:DropDownList>
                </div>
                <div class="md:col-span-2">
                    <label class="block text-xs text-slate-400 mb-1">Nombre del Producto *</label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="150" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-3 py-2" />
                </div>
                <div class="md:col-span-2">
                    <label class="block text-xs text-slate-400 mb-1">Descripción</label>
                    <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine" Rows="2" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-3 py-2" />
                </div>
                <div>
                    <label class="block text-xs text-slate-400 mb-1">Precio ($) *</label>
                    <asp:TextBox ID="txtPrecio" runat="server" TextMode="Number" step="0.01" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-3 py-2" />
                </div>
                <div>
                    <label class="block text-xs text-slate-400 mb-1">Stock Inicial *</label>
                    <asp:TextBox ID="txtStock" runat="server" TextMode="Number" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-3 py-2" />
                </div>
                <!-- Dropdown de estado para cuando se edite -->
                <div id="divEstado" runat="server" visible="false">
                    <label class="block text-xs text-slate-400 mb-1">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-3 py-2">
                        <asp:ListItem Text="Activo" Value="A" />
                        <asp:ListItem Text="Inactivo" Value="I" />
                    </asp:DropDownList>
                </div>
            </div>

<!-- SECCIÓN DE IMÁGENES (Solo visible al editar) -->
            <asp:Panel ID="pnlImagenes" runat="server" Visible="false" CssClass="mt-8 border-t border-slate-700 pt-6">
                <h4 class="text-lg font-bold text-white mb-4">📸 Galería de Imágenes (Path)</h4>
                
                <div class="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
                    <!-- Opción A: Subir nueva foto -->
                    <div class="bg-slate-900 p-4 rounded-lg border border-slate-700">
                        <label class="block text-xs font-bold text-purple-400 mb-2 uppercase tracking-widest">Opción A: Subir nueva desde tu PC</label>
                        <asp:FileUpload ID="fuSubirFoto" runat="server" accept=".jpg,.jpeg,.png" CssClass="w-full text-xs text-slate-400 file:mr-2 file:py-1.5 file:px-3 file:rounded file:border-0 file:text-xs file:font-bold file:bg-blue-600 file:text-white hover:file:bg-blue-700 mb-2" />
                        <asp:Button ID="btnSubirFoto" runat="server" Text="☁️ Subir y Vincular" CssClass="bg-blue-600 hover:bg-blue-500 text-white font-bold py-1.5 px-3 rounded shadow-md text-xs w-full" OnClick="btnSubirFoto_Click" />
                    </div>

                    <!-- Opción B: Seleccionar de la Bodega (El listado que pediste) -->
                    <div class="bg-slate-900 p-4 rounded-lg border border-slate-700">
                        <label class="block text-xs font-bold text-emerald-400 mb-2 uppercase tracking-widest">Opción B: Seleccionar de la Bodega</label>
                        <asp:DropDownList ID="ddlImagenesServidor" runat="server" CssClass="w-full rounded-lg bg-slate-950 border border-slate-600 text-slate-300 px-3 py-2 text-sm mb-2"></asp:DropDownList>
                        <asp:Button ID="btnVincularExistente" runat="server" Text="🔗 Vincular Existente" CssClass="bg-emerald-600 hover:bg-emerald-500 text-white font-bold py-1.5 px-3 rounded shadow-md text-xs w-full" OnClick="btnVincularExistente_Click" />
                    </div>
                </div>

                <asp:CheckBox ID="chkEsPrincipal" runat="server" Text="Marcar como imagen principal del producto" CssClass="text-slate-300 text-sm font-bold block mb-4" />

                <!-- Grid de imágenes actuales -->
                <asp:GridView ID="gvImagenes" runat="server" AutoGenerateColumns="False" CssClass="w-full table-auto text-sm text-left border border-slate-700" GridLines="None" OnRowCommand="gvImagenes_RowCommand">
                    <HeaderStyle CssClass="bg-slate-900 text-slate-300 uppercase text-xs" />
                    <RowStyle CssClass="border-b border-slate-700 bg-slate-800" />
                    <Columns>
                        <asp:TemplateField HeaderText="Miniatura" ItemStyle-CssClass="p-2 w-20">
                            <ItemTemplate><img src='<%# ResolveUrl(Eval("imgpro_path").ToString()) %>' class="h-12 w-12 object-cover rounded" /></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="imgpro_path" HeaderText="Ruta en Servidor" ItemStyle-CssClass="p-2 text-slate-400 text-xs font-mono" />
                        <asp:TemplateField HeaderText="Principal" ItemStyle-CssClass="p-2 text-center w-24">
                            <ItemTemplate><%# (bool)Eval("imgpro_principal") ? "⭐ Sí" : "" %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-CssClass="p-2 text-right w-20">
                            <ItemTemplate>
                                <asp:Button ID="btnBorrarFoto" runat="server" Text="Quitar" CommandName="BorrarFoto" CommandArgument='<%# Eval("imgpro_id") %>' CssClass="bg-red-600 hover:bg-red-500 text-white p-1.5 rounded text-xs" OnClientClick="return confirm('¿Quitar esta foto del producto?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate><div class="p-4 text-center text-slate-500 text-xs">Sin imágenes asignadas.</div></EmptyDataTemplate>
                </asp:GridView>
            </asp:Panel>
            <div class="flex gap-3 mt-8">
                <asp:Button ID="btnGuardarManual" runat="server" Text="Guardar Cambios" CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2.5 px-6 rounded-lg shadow-md" OnClick="btnGuardarManual_Click" />
                <asp:Button ID="btnCancelarManual" runat="server" Text="✖ Cancelar" CssClass="bg-slate-600 hover:bg-slate-500 text-white font-bold py-2.5 px-6 rounded-lg" OnClick="btnCancelarManual_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>