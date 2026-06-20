<%@ Page Title="Gestión de Usuarios" Language="C#"
    MasterPageFile="~/Mantenimiento/Principal.Master"
    AutoEventWireup="true" CodeBehind="Adm_Usuarios.aspx.cs"
    Inherits="MSeguridad_PT.Mantenimiento.Adm_Usuarios"
    EnableViewStateMac="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />

    <!-- ===== CABECERA ===== -->
    <div class="mb-6 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <h2 class="text-3xl font-bold text-white tracking-wider">
            Gestión de <span class="text-purple-500">Usuarios</span>
        </h2>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo Usuario"
            CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2 px-5 rounded-lg transition-all shadow-md"
            OnClick="btnNuevo_Click" />
    </div>

    <!-- ===== PANEL LISTA ===== -->
    <asp:Panel ID="pnlLista" runat="server" Visible="true">

        <!-- Buscador -->
        <div class="mb-5 flex gap-3">
            <asp:TextBox ID="txtBuscar" runat="server" placeholder="Buscar por cédula, nombre, nick..."
                CssClass="flex-1 rounded-lg bg-slate-800 border border-slate-600 text-white px-4 py-2 focus:outline-none focus:border-purple-500" />
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                CssClass="bg-slate-700 hover:bg-slate-600 text-white font-bold py-2 px-4 rounded-lg transition-all"
                OnClick="btnBuscar_Click" />
            <asp:Button ID="btnMostrarTodos" runat="server" Text="Todos"
                CssClass="bg-slate-600 hover:bg-slate-500 text-white font-bold py-2 px-4 rounded-lg transition-all"
                OnClick="btnMostrarTodos_Click" />
        </div>

        <!-- Tabla -->
        <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-5 pt-6 pb-4 shadow-xl">
            <div class="max-w-full overflow-x-auto">
                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False"
                    CssClass="w-full table-auto text-sm text-left" GridLines="None"
                    OnRowCommand="gvUsuarios_RowCommand" DataKeyNames="usu_id">

                    <HeaderStyle CssClass="bg-slate-900 text-slate-300 uppercase font-semibold text-xs" />
                    <RowStyle CssClass="border-b border-slate-700 hover:bg-slate-700/50 transition-colors" />

                    <Columns>
<%-- Foto --%>
                        <asp:TemplateField HeaderText="Foto" ItemStyle-CssClass="py-3 px-3" ItemStyle-Width="60px">
                            <ItemTemplate>
                                <asp:Image ID="imgGrid" runat="server" CssClass="w-10 h-10 rounded-full object-cover border border-purple-500 bg-slate-700" 
                                    ImageUrl='<%# ObtenerFotoUrl(Eval("usu_id")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="usu_cedula" HeaderText="Cédula" ItemStyle-CssClass="py-3 px-3 text-white font-mono text-xs" />
                        <asp:BoundField DataField="usu_nombres" HeaderText="Nombres" ItemStyle-CssClass="py-3 px-3 text-slate-300" />
                        <asp:BoundField DataField="usu_apellidos" HeaderText="Apellidos" ItemStyle-CssClass="py-3 px-3 text-slate-300" />
                        <asp:BoundField DataField="usu_nick" HeaderText="Nick" ItemStyle-CssClass="py-3 px-3 text-purple-400 font-bold" />
                        <asp:BoundField DataField="usu_correo" HeaderText="Correo" ItemStyle-CssClass="py-3 px-3 text-slate-400 text-xs" />

                        <%-- Estado badge --%>
                        <asp:TemplateField HeaderText="Estado" ItemStyle-CssClass="py-3 px-3 text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# (char)Eval("usu_estado") == "A"[0] ? "bg-emerald-900/50 text-emerald-400 text-xs font-bold px-2 py-1 rounded-full" : "bg-red-900/50 text-red-400 text-xs font-bold px-2 py-1 rounded-full" %>'>
                                    <%# (char)Eval("usu_estado") == "A"[0] ? "Activo" : "Bloqueado" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%-- Rol --%>
                        <asp:TemplateField HeaderText="Rol" ItemStyle-CssClass="py-3 px-3 text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='<%# (int)Eval("tusu_id") == 1 ? "bg-purple-900/50 text-purple-300 text-xs px-2 py-1 rounded-full" : "bg-blue-900/50 text-blue-300 text-xs px-2 py-1 rounded-full" %>'>
                                    <%# (int)Eval("tusu_id") == 1 ? "Admin" : "Jugador" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%-- Acciones --%>
                        <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="py-3 px-3 text-right" HeaderStyle-CssClass="text-right">
                            <ItemTemplate>
                                <asp:Button ID="btnEditar" runat="server" Text="Editar"
                                    CommandName="Editar" CommandArgument='<%# Eval("usu_id") %>'
                                    CssClass="bg-blue-600 hover:bg-blue-500 text-white font-bold py-1 px-3 rounded-md text-xs transition-all mr-1" />
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar"
                                    CommandName="Eliminar" CommandArgument='<%# Eval("usu_id") %>'
                                    CssClass="bg-red-600 hover:bg-red-500 text-white font-bold py-1 px-3 rounded-md text-xs transition-all"
                                    OnClientClick="return confirm('¿Eliminar este usuario permanentemente?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <EmptyDataTemplate>
                        <div class="p-8 text-center text-slate-400 font-bold text-lg">
                            😶 No se encontraron usuarios con ese criterio.
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <!-- ===== PANEL FORMULARIO (Crear / Editar) ===== -->
    <asp:Panel ID="pnlFormulario" runat="server" Visible="false">

        <asp:HiddenField ID="hfIdUsuario" runat="server" Value="0" />

        <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-6 py-8 shadow-xl">
            <h3 class="text-xl font-bold text-white mb-6">
                <asp:Label ID="lblTituloForm" runat="server" Text="Nuevo Usuario"></asp:Label>
            </h3>

            <div class="grid grid-cols-1 gap-5 md:grid-cols-2">

                <!-- Cédula -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Cédula *</label>
                    <asp:TextBox ID="txtCedula" runat="server" MaxLength="10"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Nick -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Nick / Usuario *</label>
                    <asp:TextBox ID="txtNick" runat="server" MaxLength="50"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Nombres -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Nombres *</label>
                    <asp:TextBox ID="txtNombres" runat="server" MaxLength="50"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Apellidos -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Apellidos *</label>
                    <asp:TextBox ID="txtApellidos" runat="server" MaxLength="50"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Correo -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Correo *</label>
                    <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="100"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Celular -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Celular</label>
                    <asp:TextBox ID="txtCelular" runat="server" MaxLength="15"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Dirección -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Dirección</label>
                    <asp:TextBox ID="txtDireccion" runat="server" MaxLength="50"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Fecha de nacimiento -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Fecha de Nacimiento</label>
                    <asp:TextBox ID="txtFechaCumple" runat="server" TextMode="Date"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Rol -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Rol</label>
                    <asp:DropDownList ID="ddlRol" runat="server"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500">
                        <asp:ListItem Text="🎮 Jugador" Value="2" Selected="True" />
                        <asp:ListItem Text="🛡️ Administrador" Value="1" />
                    </asp:DropDownList>
                </div>

                <!-- Estado -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500">
                        <asp:ListItem Text="✓ Activo" Value="A" Selected="True" />
                        <asp:ListItem Text="✗ Bloqueado" Value="B" />
                    </asp:DropDownList>
                </div>

                <!-- Contraseña (solo al crear, o campo para resetear) -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">
                        <asp:Label ID="lblLabelPass" runat="server" Text="Contraseña *"></asp:Label>
                    </label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="50"
                        placeholder="Dejar vacío para no cambiar (en edición)"
                        CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                </div>

                <!-- Foto de perfil -->
                <div>
                    <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Foto de Perfil</label>
                    <div class="flex items-center gap-3">
                        <asp:FileUpload ID="fuFotoAdmin" runat="server"
                            CssClass="flex-1 text-sm text-slate-400 file:mr-3 file:py-2 file:px-4 file:rounded-lg file:border-0 file:text-xs file:font-bold file:bg-purple-600 file:text-white hover:file:bg-purple-700" accept=".jpg,.jpeg,.png,image/jpeg,image/png" />
                        <asp:Button ID="btnVerFotoAdmin" runat="server" Text="Ver" OnClick="btnVerFotoAdmin_Click"
                            CssClass="bg-slate-600 hover:bg-slate-500 text-white font-bold py-2 px-3 rounded-lg text-sm transition-all" />
                    </div>
                    <asp:Label ID="lblFotoError" runat="server" CssClass="text-xs text-red-400 mt-1 block" Visible="false"></asp:Label>
                    <asp:Image ID="imgPreviewAdmin" runat="server" Visible="false"
                        CssClass="mt-3 w-20 h-20 rounded-full object-cover border-2 border-purple-500" AlternateText="Vista previa" />
                </div>

            </div>

            <!-- Botones -->
            <div class="flex gap-3 mt-8">
                <asp:Button ID="btnGuardar" runat="server" Text="💾 Guardar"
                    CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2.5 px-6 rounded-lg transition-all shadow-md"
                    OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="✖ Cancelar"
                    CssClass="bg-slate-600 hover:bg-slate-500 text-white font-bold py-2.5 px-6 rounded-lg transition-all"
                    OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>

        </div>
    </asp:Panel>

</asp:Content>
