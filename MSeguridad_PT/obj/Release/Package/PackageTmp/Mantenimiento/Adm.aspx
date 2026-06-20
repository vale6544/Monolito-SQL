<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Mantenimiento/Principal.Master" AutoEventWireup="true" CodeBehind="Adm.aspx.cs" Inherits="MSeguridad_PT.Mantenimiento.Adm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="mb-6 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <h2 class="text-3xl font-bold text-white tracking-wider">
            Panel de Control <span class="text-purple-500">Administrativo</span>
        </h2>
    </div>

    <div class="grid grid-cols-1 gap-4 md:grid-cols-3 md:gap-6 mb-8">
        
        <div class="rounded-2xl border border-slate-700 bg-slate-800/50 p-6 shadow-lg backdrop-blur-sm hover:border-purple-500 transition-colors">
            <div class="flex items-center justify-between">
                <div>
                    <span class="text-sm font-medium text-slate-400">Jugadores Registrados</span>
                    <h4 class="text-3xl font-bold text-white mt-1">
                        <asp:Label ID="lblTotalJugadores" runat="server" Text="0"></asp:Label>
                    </h4>
                </div>
                <div class="text-purple-500 text-4xl">🎮</div>
            </div>
        </div>

        <div class="rounded-2xl border border-slate-700 bg-slate-800/50 p-6 shadow-lg backdrop-blur-sm hover:border-red-500 transition-colors">
            <div class="flex items-center justify-between">
                <div>
                    <span class="text-sm font-medium text-slate-400">Cuentas Bloqueadas</span>
                    <h4 class="text-3xl font-bold text-red-400 mt-1">
                        <asp:Label ID="lblBloqueados" runat="server" Text="0"></asp:Label>
                    </h4>
                </div>
                <div class="text-red-500 text-4xl">🔒</div>
            </div>
        </div>

        <div class="rounded-2xl border border-slate-700 bg-slate-800/50 p-6 shadow-lg backdrop-blur-sm hover:border-emerald-500 transition-colors">
            <div class="flex items-center justify-between">
                <div>
                    <span class="text-sm font-medium text-slate-400">Administradores Activos</span>
                    <h4 class="text-3xl font-bold text-emerald-400 mt-1">
                        <asp:Label ID="lblAdmins" runat="server" Text="0"></asp:Label>
                    </h4>
                </div>
                <div class="text-emerald-500 text-4xl">🛡️</div>
            </div>
        </div>

    </div>

    <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-5 pt-6 pb-4 shadow-xl backdrop-blur-sm sm:px-7.5">
        <h4 class="mb-6 text-xl font-bold text-white">
            Atención Requerida (Usuarios Bloqueados)
        </h4>
        
        <div class="max-w-full overflow-x-auto">
            <asp:GridView ID="gvUsuariosBloqueados" runat="server" AutoGenerateColumns="False" 
                CssClass="w-full table-auto text-sm text-left" GridLines="None" OnRowCommand="gvUsuariosBloqueados_RowCommand">
                
                <HeaderStyle CssClass="bg-slate-900 text-slate-300 uppercase font-semibold" />
                <RowStyle CssClass="border-b border-slate-700 hover:bg-slate-700/50 transition-colors" />
                
                <Columns>
                    <asp:BoundField DataField="usu_cedula" HeaderText="Cédula" ItemStyle-CssClass="py-4 px-4 text-white font-mono" />
                    <asp:BoundField DataField="usu_nombres" HeaderText="Nombres" ItemStyle-CssClass="py-4 px-4 text-slate-300" />
                    <asp:BoundField DataField="usu_apellidos" HeaderText="Apellidos" ItemStyle-CssClass="py-4 px-4 text-slate-300" />
                    <asp:BoundField DataField="usu_intentos" HeaderText="Intentos" ItemStyle-CssClass="py-4 px-4 text-red-400 font-bold text-center" HeaderStyle-CssClass="text-center" />
                    
                    <asp:TemplateField HeaderText="Acción" ItemStyle-CssClass="text-right pr-4">
                        <ItemTemplate>
                            <asp:Button ID="btnDesbloquear" runat="server" Text="🔓 Desbloquear" 
                                CommandName="Desbloquear" CommandArgument='<%# Eval("usu_id") %>' 
                                CssClass="bg-emerald-600 hover:bg-emerald-500 text-white font-bold py-2 px-4 rounded-lg transition-all shadow-md" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="p-8 text-center text-emerald-400 font-bold text-lg">
                        Sistema limpio. No hay usuarios bloqueados en este momento.
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>