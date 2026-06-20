<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Recuperar.aspx.cs" Inherits="MSeguridad_PT.Seguridad.Recuperar" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Recuperar Contraseña | Portal Gamer</title>
    
    <link href="https://fonts.googleapis.com/css2?family=Roboto+Serif:wght@300;400;700&display=swap" rel="stylesheet">
    <script src="https://cdn.tailwindcss.com"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        body { background-color: #0f172a; color: white; font-family: 'Roboto Serif', serif; }
        .bg-grid { background-image: radial-gradient(#334155 1px, transparent 1px); background-size: 30px 30px; }
    </style>
</head>
<body class="bg-grid h-screen flex items-center justify-center p-4">
    <form id="form1" runat="server" class="w-full max-w-md">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="bg-slate-900/90 backdrop-blur-xl border border-slate-700 rounded-3xl shadow-2xl p-8 transition-all">
            <div class="text-center mb-6">
                <h1 class="text-3xl font-bold text-purple-500 tracking-widest mb-2">S.O.S</h1>
                <p class="text-slate-400 text-sm">Recuperación de Credenciales</p>
            </div>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    
                    <asp:Panel ID="pnlPaso1" runat="server" CssClass="space-y-4">
                        <p class="text-xs text-slate-300 text-center mb-4">Ingresa tu Cédula o Nombre de Usuario. Te enviaremos una clave temporal a tu correo registrado.</p>
                        <div>
                            <asp:TextBox ID="txtUsuario" runat="server" placeholder="Usuario o Cédula" CssClass="w-full bg-slate-800 border border-slate-600 rounded-lg px-4 py-3 text-white focus:border-purple-500 outline-none"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnEnviarCorreo" runat="server" Text="ENVIAR CLAVE TEMPORAL" CssClass="w-full bg-purple-600 hover:bg-purple-700 text-white font-bold tracking-wider py-3 rounded-lg mt-4 shadow-md transition-all" OnClick="btnEnviarCorreo_Click" />
                    </asp:Panel>

                    <asp:Panel ID="pnlPaso2" runat="server" Visible="false" CssClass="space-y-4">
                        <p class="text-xs text-emerald-400 font-bold text-center mb-4">¡Correo enviado! Revisa tu bandeja de entrada e ingresa la clave temporal aquí.</p>
                        <div>
                            <asp:TextBox ID="txtClaveTemporal" runat="server" placeholder="Clave Temporal (Ej: A1b2C3d4)" CssClass="w-full bg-slate-800 border border-purple-500 rounded-lg px-4 py-3 text-white text-center tracking-widest focus:outline-none"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnValidarTemporal" runat="server" Text="VERIFICAR CLAVE" CssClass="w-full bg-emerald-600 hover:bg-emerald-700 text-white font-bold tracking-wider py-3 rounded-lg mt-4 shadow-md transition-all" OnClick="btnValidarTemporal_Click" />
                    </asp:Panel>

                    <asp:Panel ID="pnlPaso3" runat="server" Visible="false" CssClass="space-y-4">
                        <p class="text-xs text-emerald-400 font-bold text-center mb-4">¡Identidad verificada! Crea tu nueva contraseña.</p>
                        
                        <div class="relative">
                            <asp:TextBox ID="txtNuevaClave" runat="server" TextMode="Password" placeholder="Nueva Contraseña" onkeyup="checkPasswordMatch()" CssClass="w-full bg-slate-800 border border-slate-600 rounded-lg px-4 py-3 text-white focus:border-purple-500 outline-none pr-10"></asp:TextBox>
                            <button type="button" onclick="togglePassword('txtNuevaClave')" class="absolute inset-y-0 right-3 flex items-center text-slate-400 hover:text-purple-400 focus:outline-none">👁️</button>
                        </div>
                        
                        <div class="relative mt-2">
                            <asp:TextBox ID="txtConfirmaClave" runat="server" TextMode="Password" placeholder="Confirma tu Contraseña" onkeyup="checkPasswordMatch()" CssClass="w-full bg-slate-800 border border-slate-600 rounded-lg px-4 py-3 text-white focus:border-purple-500 outline-none pr-10"></asp:TextBox>
                            <button type="button" onclick="togglePassword('txtConfirmaClave')" class="absolute inset-y-0 right-3 flex items-center text-slate-400 hover:text-purple-400 focus:outline-none">👁️</button>
                        </div>
                        
                        <div id="passMatchIndicator" class="text-[10px] mt-1 h-3 text-center"></div>

                        <asp:Button ID="btnCambiarClave" runat="server" Text="ACTUALIZAR CONTRASEÑA" CssClass="w-full bg-blue-600 hover:bg-blue-700 text-white font-bold tracking-wider py-3 rounded-lg mt-4 shadow-md transition-all" OnClick="btnCambiarClave_Click" />
                    </asp:Panel>

                    <div class="mt-6 text-center">
                        <a href="Login.aspx" class="text-slate-400 text-xs hover:text-purple-400 transition-colors font-bold">⬅ Volver al Login</a>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>

    <script>
        function togglePassword(id) {
    // Usamos un selector que termine con el ID porque ASP.NET le agrega prefijos (ej: ContentPlaceHolder1_txtNuevaClave)
    const pwd = document.querySelector('[id$="' + id + '"]');
    if (pwd) { pwd.type = (pwd.type === 'password') ? 'text' : 'password'; }
}

function checkPasswordMatch() {
    const passNew = document.querySelector('[id$="txtNuevaClave"]').value;
    const passConf = document.querySelector('[id$="txtConfirmaClave"]').value;
    const indicator = document.getElementById('passMatchIndicator');

    if (passConf.length === 0) { indicator.innerHTML = ''; return; }
    if (passNew === passConf) {
        indicator.innerHTML = '✔ Las contraseñas coinciden';
        indicator.className = 'text-[10px] text-emerald-400 mt-1 font-bold text-center';
    } else {
        indicator.innerHTML = '✖ Las contraseñas no coinciden';
        indicator.className = 'text-[10px] text-red-400 mt-1 font-bold text-center';
    }
}
    </script>
</body>
</html>