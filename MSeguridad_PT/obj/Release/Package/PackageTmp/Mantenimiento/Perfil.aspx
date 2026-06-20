<%@ Page Title="Mi Perfil" Language="C#" 
    MasterPageFile="~/Mantenimiento/Principal.Master"
    AutoEventWireup="true" CodeBehind="Perfil.aspx.cs" 
    Inherits="MSeguridad_PT.Mantenimiento.Perfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="mb-6 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <h2 class="text-3xl font-bold text-white tracking-wider">
            Mi <span class="text-purple-500">Perfil</span>
        </h2>
    </div>

    <div class="grid grid-cols-1 gap-6 lg:grid-cols-3">

        <!-- ===== COLUMNA IZQUIERDA — Foto de perfil ===== -->
        <div class="lg:col-span-1">
            <div class="rounded-2xl border border-slate-700 bg-slate-800/80 p-6 shadow-xl text-center">

                <!-- Avatar grande -->
                <div class="relative mx-auto mb-4 w-36 h-36">
                    <asp:Image ID="imgFotoGrande" runat="server"
                        CssClass="w-36 h-36 rounded-full object-cover border-4 border-purple-500 shadow-lg shadow-purple-900/50"
                        AlternateText="Foto de Perfil" />
                </div>

                <asp:Label ID="lblNickDisplay" runat="server"
                    CssClass="block text-xl font-bold text-purple-400 mb-1"></asp:Label>
                <asp:Label ID="lblRolDisplay" runat="server"
                    CssClass="block text-xs text-slate-500 mb-6"></asp:Label>

                <hr class="border-slate-700 mb-5" />

                <!-- Subir nueva foto -->
                <p class="text-xs font-semibold text-slate-400 uppercase tracking-widest mb-3">Cambiar Foto</p>

                <asp:FileUpload ID="fuFotoPerfil" runat="server"
                    CssClass="block w-full text-sm text-slate-400 mb-3
                        file:mr-3 file:py-2 file:px-4 file:rounded-lg file:border-0
                        file:text-xs file:font-bold file:bg-purple-600 file:text-white hover:file:bg-purple-700" 
                    accept=".jpg,.jpeg,.png,image/jpeg,image/png"/>

                <asp:Label ID="lblFotoMsg" runat="server" CssClass="block text-xs mb-3" Visible="false"></asp:Label>

                <asp:Button ID="btnVerFoto" runat="server" Text="👁 Ver Previa"
                    CssClass="w-full bg-slate-700 hover:bg-slate-600 text-white font-bold py-2 rounded-lg text-sm transition-all mb-2"
                    OnClick="btnVerFoto_Click" />

                <asp:Button ID="btnGuardarFoto" runat="server" Text="Guardar Foto"
                    CssClass="w-full bg-purple-600 hover:bg-purple-700 text-white font-bold py-2 rounded-lg text-sm transition-all"
                    OnClick="btnGuardarFoto_Click" />

            </div>
        </div>

        <!-- ===== COLUMNA DERECHA — Datos y contraseña ===== -->
        <div class="lg:col-span-2 flex flex-col gap-6">

            <!-- Datos personales -->
            <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-6 py-7 shadow-xl">
                <h3 class="text-lg font-bold text-white mb-5">Información Personal</h3>

                <div class="grid grid-cols-1 gap-4 md:grid-cols-2">

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Nombres</label>
                        <asp:TextBox ID="txtNombres" runat="server" MaxLength="50"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Apellidos</label>
                        <asp:TextBox ID="txtApellidos" runat="server" MaxLength="50"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Correo Electrónico</label>
                        <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="100"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Celular (WhatsApp)</label>
                        <asp:TextBox ID="txtCelular" runat="server" MaxLength="15"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                        <p class="text-xs text-slate-500 mt-1">⚠️ Este número recibe el código OTP por WhatsApp.</p>
                    </div>

                    <div class="md:col-span-2">
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Dirección</label>
                        <asp:TextBox ID="txtDireccion" runat="server" MaxLength="50"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                    <!-- Campos de solo lectura -->
                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Cédula (no editable)</label>
                        <asp:TextBox ID="txtCedula" runat="server" ReadOnly="true"
                            CssClass="w-full rounded-lg bg-slate-700/50 border border-slate-600 text-slate-500 px-4 py-2.5 cursor-not-allowed" />
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Nick / Usuario (no editable)</label>
                        <asp:TextBox ID="txtNick" runat="server" ReadOnly="true"
                            CssClass="w-full rounded-lg bg-slate-700/50 border border-slate-600 text-slate-500 px-4 py-2.5 cursor-not-allowed" />
                    </div>

                </div>

                <div class="mt-6">
                    <asp:Button ID="btnGuardarPerfil" runat="server" Text="Guardar Cambios"
                        CssClass="bg-purple-600 hover:bg-purple-700 text-white font-bold py-2.5 px-6 rounded-lg transition-all shadow-md"
                        OnClick="btnGuardarPerfil_Click" />
                </div>
            </div>

            <!-- Cambiar contraseña -->
            <div class="rounded-2xl border border-slate-700 bg-slate-800/80 px-6 py-7 shadow-xl">
                <h3 class="text-lg font-bold text-white mb-5">Cambiar Contraseña</h3>

                <div class="grid grid-cols-1 gap-4 md:grid-cols-3">

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Contraseña Actual</label>
                        <asp:TextBox ID="txtPassActual" runat="server" TextMode="Password" MaxLength="50"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Nueva Contraseña</label>
                        <asp:TextBox ID="txtPassNueva" runat="server" TextMode="Password" MaxLength="50"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-slate-400 mb-1 uppercase tracking-widest">Confirmar Nueva</label>
                        <asp:TextBox ID="txtPassConfirma" runat="server" TextMode="Password" MaxLength="50"
                            CssClass="w-full rounded-lg bg-slate-900 border border-slate-600 text-white px-4 py-2.5 focus:outline-none focus:border-purple-500" />
                    </div>

                </div>

                <div class="mt-6">
                    <asp:Button ID="btnCambiarPass" runat="server" Text="Cambiar Contraseña"
                        CssClass="bg-red-600 hover:bg-red-700 text-white font-bold py-2.5 px-6 rounded-lg transition-all shadow-md"
                        OnClick="btnCambiarPass_Click" />
                </div>
            </div>

        </div>
    </div>

</asp:Content>
