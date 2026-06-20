<%@ Page Title="Catálogo" Language="C#" MasterPageFile="~/Mantenimiento/Principal.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="MSeguridad_PT.Mantenimiento.Catalogo" EnableViewStateMac="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <style>
        .pager-style table { margin: 1rem auto; }
        .pager-style td { padding: 0 4px; }
        .pager-style a, .pager-style span { display: inline-block; padding: 6px 14px; border-radius: 6px; font-weight: bold; text-decoration: none; }
        .pager-style a { background-color: #334155; color: #cbd5e1; border: 1px solid #475569; }
        .pager-style a:hover { background-color: #7c3aed; color: white; }
        .pager-style span { background-color: #9333ea; color: white; }
        
        /* Animación suave para el carrusel horizontal */
        .carrusel-global { display: flex; overflow-x: auto; scroll-snap-type: x mandatory; gap: 1rem; padding-bottom: 0.5rem; }
        .carrusel-global::-webkit-scrollbar { height: 6px; }
        .carrusel-global::-webkit-scrollbar-thumb { background: #7c3aed; border-radius: 4px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />
    <h2 class="text-3xl font-bold text-white tracking-wider mb-6">Explorar <span class="text-purple-500">Catálogo</span></h2>

    <asp:UpdatePanel ID="upCatalogo" runat="server">
        <ContentTemplate>
            <div class="bg-slate-800/80 p-4 rounded-xl border border-slate-700 shadow-lg mb-6 flex flex-wrap gap-4 items-end">
                <div class="flex-1 min-w-[200px]">
                    <label class="text-xs text-slate-400 font-bold mb-1 block">Buscar (Código/Nombre)</label>
                    <asp:TextBox ID="txtBusquedaGlobal" runat="server" AutoPostBack="true" OnTextChanged="AplicarFiltros_Click" placeholder="Ej. Laptop..." CssClass="w-full bg-slate-900 border border-slate-600 rounded-lg px-4 py-2.5 text-white focus:border-purple-500" />
                </div>
                <div class="w-48">
                    <label class="text-xs text-slate-400 font-bold mb-1 block">Proveedor</label>
                    <asp:DropDownList ID="ddlProveedorFiltro" runat="server" AutoPostBack="true" OnSelectedIndexChanged="AplicarFiltros_Click" CssClass="w-full bg-slate-900 border border-slate-600 rounded-lg px-3 py-2.5 text-white"></asp:DropDownList>
                </div>
                <div class="w-32">
                    <label class="text-xs text-slate-400 font-bold mb-1 block">Precio Máx ($)</label>
                    <asp:TextBox ID="txtPrecioMax" runat="server" AutoPostBack="true" OnTextChanged="AplicarFiltros_Click" TextMode="Number" CssClass="w-full bg-slate-900 border border-slate-600 rounded-lg px-3 py-2.5 text-white focus:border-purple-500" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="btnLimpiarFiltros_Click" CssClass="bg-slate-700 hover:bg-slate-600 text-white font-bold py-2.5 px-5 rounded-lg transition-all" />
                </div>
            </div>

            <div class="mb-8 rounded-xl border border-slate-700 bg-slate-900/50 p-4 shadow-xl">
                <h3 class="text-sm font-bold text-slate-300 mb-3">📸 Galería Destacada</h3>
                <div class="carrusel-global">
                    <asp:Repeater ID="rptCarruselGlobal" runat="server">
                        <ItemTemplate>
                            <img src='<%# ResolveUrl(Eval("imgpro_path").ToString()) %>' class="h-40 w-64 object-cover rounded-lg border border-slate-600 shrink-0" style="scroll-snap-align: start;" />
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-5 pt-6 pb-6 shadow-xl">
                <div class="max-w-full overflow-x-auto">
                    <asp:GridView ID="gvCatalogo" runat="server" AutoGenerateColumns="False" CssClass="w-full table-auto text-sm text-left" GridLines="None" DataKeyNames="pro_id" OnRowCommand="gvCatalogo_RowCommand" AllowPaging="True" PageSize="6" OnPageIndexChanging="gvCatalogo_PageIndexChanging">
                        <HeaderStyle CssClass="bg-slate-900 text-slate-300 uppercase font-semibold text-xs" />
                        <RowStyle CssClass="border-b border-slate-700 hover:bg-slate-700/50 transition-colors h-24" />
                        <PagerStyle CssClass="pager-style text-center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Imagen" ItemStyle-CssClass="py-2 px-4 w-24">
                                <ItemTemplate>
                                <div class="w-16 h-16 rounded-lg overflow-hidden bg-slate-900 border border-slate-600 flex items-center justify-center">
                                    <img src='<%# ObtenerFotoProducto(Eval("pro_id")) %>' class="max-w-full max-h-full object-cover" alt="Producto" />
                                </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Producto" ItemStyle-CssClass="py-2 px-4">
                                <ItemTemplate>
                                    <span class="block text-xs font-mono text-purple-400"><%# Eval("pro_codigo") %></span>
                                    <span class="block text-base font-bold text-white"><%# Eval("pro_nombre") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Precio" ItemStyle-CssClass="py-2 px-4 w-32">
                                <ItemTemplate><span class="text-lg font-bold text-emerald-400">$<%# Convert.ToDecimal(Eval("pro_precio")).ToString("0.00") %></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-CssClass="py-2 px-4 text-right w-40">
                                <ItemTemplate>
                                    <asp:Button ID="btnVer" runat="server" Text="👁️ Detalles" CommandName="VerDetalle" CommandArgument='<%# Eval("pro_id") %>' CssClass="bg-purple-600 hover:bg-purple-500 text-white font-bold py-2 px-4 rounded-lg text-xs transition-all shadow-md" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>