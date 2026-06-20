<%@ Page Title="Gestión de Proveedores" Language="C#" MasterPageFile="~/Mantenimiento/Principal.Master" AutoEventWireup="true" CodeBehind="Adm_Proveedores.aspx.cs" Inherits="MSeguridad_PT.Mantenimiento.Adm_Proveedores" EnableViewStateMac="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <style>
        .pager-style table { margin: 1rem 0; }
        .pager-style td { padding: 0 4px; }
        .pager-style a, .pager-style span { display: inline-block; padding: 4px 10px; border-radius: 4px; font-weight: bold; text-decoration: none; font-size: 0.8rem; }
        .pager-style a { background-color: #334155; color: #cbd5e1; border: 1px solid #475569; }
        .pager-style a:hover { background-color: #7c3aed; color: white; }
        .pager-style span { background-color: #9333ea; color: white; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />

    <div class="mb-6 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <h2 class="text-3xl font-bold text-white tracking-wider">
            Gestión de <span class="text-purple-500">Proveedores</span>
        </h2>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo Proveedor" CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2 px-5 rounded-lg transition-all shadow-md" OnClick="btnNuevo_Click" />
    </div>

    <asp:Panel ID="pnlLista" runat="server" Visible="true">
        
        <div class="mb-5 flex flex-wrap gap-3 items-end">
            <div class="flex-1 min-w-[200px]">
                <label class="text-xs text-slate-400 mb-1 block">Buscar (Razón Social o Contacto)</label>
                <asp:TextBox ID="txtBuscar" runat="server" AutoPostBack="true" OnTextChanged="FiltrosTabla_Changed" placeholder="Escribe para buscar..." CssClass="w-full rounded-lg bg-slate-800 border border-slate-600 text-white px-4 py-2 focus:border-purple-500" />
            </div>
            <div class="w-48">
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
                <asp:GridView ID="gvProveedores" runat="server" AutoGenerateColumns="False" CssClass="w-full table-auto text-sm text-left min-w-[700px]" GridLines="None" AllowPaging="True" PageSize="8" OnPageIndexChanging="gvProveedores_PageIndexChanging" OnRowCommand="gvProveedores_RowCommand" DataKeyNames="prov_id">
                    <HeaderStyle CssClass="bg-slate-900 text-slate-300 uppercase font-semibold text-xs" />
                    <RowStyle CssClass="border-b border-slate-700 hover:bg-slate-700/50 transition-colors h-14" />
                    <PagerStyle CssClass="pager-style" />
                    <Columns>
                        <asp:BoundField DataField="prov_id" HeaderText="ID" ItemStyle-CssClass="py-3 px-3 text-purple-400 font-mono font-bold w-16" />
                        <asp:BoundField DataField="prov_nombre" HeaderText="Razón Social / Nombre" ItemStyle-CssClass="py-3 px-3 text-white font-bold" />
                        <asp:BoundField DataField="prov_contacto" HeaderText="Contacto" ItemStyle-CssClass="py-3 px-3 text-slate-300" />
                        
                        <asp:TemplateField HeaderText="ESTADO" ItemStyle-CssClass="py-3 px-3 w-28">
                            <ItemTemplate>
                                <span class='<%# (char)Eval("prov_estado") == "A"[0] ? "text-emerald-400 font-bold text-xs" : "text-red-400 font-bold text-xs" %>'>
                                    <%# (char)Eval("prov_estado") == "A"[0] ? "Activo" : "Inactivo" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="ACCIONES" ItemStyle-CssClass="py-3 px-3 text-right">
                            <ItemTemplate>
                                <asp:Button ID="btnVer" runat="server" Text="👁️" ToolTip="Ver Detalles" CommandName="VerDetalle" CommandArgument='<%# Eval("prov_id") %>' CssClass="bg-blue-600 hover:bg-blue-500 text-white p-1.5 rounded text-xs mr-1" />
                                <asp:Button ID="btnEditar" runat="server" Text="✏️" ToolTip="Editar" CommandName="EditarManual" CommandArgument='<%# Eval("prov_id") %>' CssClass="bg-slate-600 hover:bg-slate-500 text-white p-1.5 rounded text-xs mr-1" />
                                <asp:Button ID="btnDesactivar" runat="server" Text="⚠️" ToolTip="Cambiar Estado" CommandName="BorradoLogico" CommandArgument='<%# Eval("prov_id") %>' CssClass="bg-orange-600 hover:bg-orange-500 text-white p-1.5 rounded text-xs mr-1" OnClientClick="return confirm('¿Cambiar el estado de este proveedor?');" />
                                <asp:Button ID="btnEliminar" runat="server" Text="🗑️" ToolTip="Borrado Físico" CommandName="BorradoFisico" CommandArgument='<%# Eval("prov_id") %>' CssClass="bg-red-600 hover:bg-red-500 text-white p-1.5 rounded text-xs" OnClientClick="return confirm('¡PELIGRO! ¿Borrar definitivamente de la base de datos? Si tiene productos asociados, estos quedarán sin proveedor.');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="p-8 text-center text-slate-400 font-bold">No hay proveedores registrados con estos filtros.</div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlFormulario" runat="server" Visible="false">
        <asp:HiddenField ID="hfIdProveedor" runat="server" Value="0" />

        <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-6 py-8 shadow-xl max-w-3xl mx-auto">
            <h3 class="text-xl font-bold text-white mb-6">
                <asp:Label ID="lblTituloForm" runat="server" Text="Nuevo Proveedor"></asp:Label>
            </h3>

            <div class="grid grid-cols-1 gap-5 md:grid-cols-2">
                <div class="md:col-span-2">
                    <label class="block text-xs text-slate-400 mb-1">Razón Social / Nombre *</label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2 focus:border-purple-500" />
                </div>
                <div>
                    <label class="block text-xs text-slate-400 mb-1">Contacto (Tel / Email) *</label>
                    <asp:TextBox ID="txtContacto" runat="server" MaxLength="50" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2 focus:border-purple-500" />
                </div>
                <div id="divEstado" runat="server" visible="false">
                    <label class="block text-xs text-slate-400 mb-1">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2">
                        <asp:ListItem Text="Activo" Value="A" />
                        <asp:ListItem Text="Inactivo" Value="I" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="flex gap-3 mt-8">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios" CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2.5 px-6 rounded-lg shadow-md" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="bg-slate-600 hover:bg-slate-500 text-white font-bold py-2.5 px-6 rounded-lg" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>