<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MSeguridad_PT.Seguridad.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Acceso al Sistema | Portal Gamer</title>
    
    <link href="https://fonts.googleapis.com/css2?family=Roboto+Serif:wght@300;400;700&display=swap" rel="stylesheet">
    <script src="https://cdn.tailwindcss.com"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        body { background-color: #0f172a; color: white; overflow: hidden; font-family: 'Roboto Serif', serif; }
        .bg-grid { background-image: radial-gradient(#334155 1px, transparent 1px); background-size: 30px 30px; }
        .panel-transition { transition: transform 0.6s cubic-bezier(0.4, 0, 0.2, 1); }
        .hide-form { opacity: 0; pointer-events: none; position: absolute; z-index: -1; transition: opacity 0.3s; }
        .show-form { opacity: 1; pointer-events: auto; position: relative; z-index: 10; transition: opacity 0.5s 0.2s; }
        
        .custom-scrollbar::-webkit-scrollbar { width: 6px; }
        .custom-scrollbar::-webkit-scrollbar-track { background: #1e293b; border-radius: 8px; }
        .custom-scrollbar::-webkit-scrollbar-thumb { background-color: #9333ea; border-radius: 8px; }
        input[type=number]::-webkit-inner-spin-button, input[type=number]::-webkit-outer-spin-button { -webkit-appearance: none; margin: 0; }

        /* ANIMACIÓN Y DISEÑO DEL ROBOT */
        :root { --robot-bg: #1e293b; --robot-outline: #9333ea; --robot-face: #f3e8ff; --robot-tongue: #f472b6; }
        @keyframes float { 0% { transform: translateX(-50%) translateY(0px); } 50% { transform: translateX(-50%) translateY(-15px); } 100% { transform: translateX(-50%) translateY(0px); } }
        
        .cute-robot-v1 { height: 100%; display: flex; justify-content: center; align-items: center; transform: scale(0.65); }
        .cute-robot-v1 * { box-sizing: border-box; }
        .circle-bg { background: var(--robot-face); width: 250px; height: 250px; border-radius: 100%; border: 8px solid var(--robot-outline); position: relative; }
        .circle-bg:after { content: ""; position: absolute; z-index: 2; height: 100%; width: 100%; top: -3px; left: 0; border-radius: 100%; border-bottom: 10px solid var(--robot-outline); pointer-events: none; }
        
        .circle-bg:hover .robot-face { top: 40px; }
        .circle-bg:hover .eyes { top: 30px; }
        .circle-bg:hover .mouth { background: var(--robot-outline); border-color: var(--robot-outline); clip-path: polygon(0% 30%, 100% 30%, 100% 100%, 0% 100%); }
        .circle-bg:hover .mouth:after { content: ""; position: absolute; height: 80%; width: 80%; bottom: -30%; left: 50%; transform: translateX(-50%); background: var(--robot-tongue); border-radius: 100%; }
        
        .robot-head { height: 200px; width: 200px; position: absolute; left: 50%; transform: translateX(-50%); top: -20px; border: 8px solid var(--robot-outline); border-radius: 85px/ 60px; background: var(--robot-bg); z-index: 4; animation: float 4s ease-in-out infinite; }
        .robot-head:after { content: ""; position: absolute; top: -30px; height: 30px; width: 10px; left: 50%; transform: translateX(-50%); background: var(--robot-outline); }
        .robot-head:before { content: ""; position: absolute; top: -60px; left: 50%; transform: translateX(-50%); height: 20px; width: 20px; background: var(--robot-face); border: 8px solid var(--robot-outline); border-radius: 100%; }
        .robot-face { height: 120px; width: 160px; background: var(--robot-face); position: absolute; top: 45px; left: 50%; transform: translateX(-50%); border: 8px solid var(--robot-outline); transition: all 300ms ease; border-radius: 45px; }
        .eyes { height: 20px; width: 20px; background: var(--robot-outline); border-radius: 100%; position: absolute; transition: all 300ms ease; top: 40px; }
        .eyes.left { left: 30px; }
        .eyes.right { right: 30px; }
        .mouth { height: 45px; width: 45px; border-radius: 100%; border: 8px solid transparent; border-bottom-color: var(--robot-outline); position: absolute; left: 50%; transform: translateX(-50%); top: 50px; overflow: hidden; transition: all 300ms ease; }
        .robot-ear { position: absolute; height: 100px; width: 100px; border-radius: 100%; background: var(--robot-bg); border: 8px solid var(--robot-outline); z-index: 3; top: 30px; }
        .robot-ear.left { left: -20px; }
        .robot-ear.right { right: -20px; }
        .robot-body { height: 50px; width: 100px; border: 8px solid var(--robot-outline); background: var(--robot-bg); position: absolute; bottom: -5px; left: 50%; transform: translateX(-50%); border-radius: 25px 25px 30px 30px; }
    </style>
</head>
<body class="bg-grid h-screen flex items-center justify-center p-4">
    <form id="form1" runat="server" class="w-full max-w-5xl">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="relative w-full h-[600px] bg-slate-900/90 backdrop-blur-xl border border-slate-700 rounded-3xl shadow-2xl overflow-hidden flex flex-col md:flex-row">
            
            <div id="animPanel" class="hidden md:flex w-1/2 h-full bg-slate-800 flex-col items-center justify-center panel-transition relative z-20 shadow-[10px_0_30px_rgba(0,0,0,0.5)]">
                <div class="text-center absolute top-10">
                    <h1 id="animTitle" class="text-3xl font-bold text-purple-500 tracking-widest">PORTAL GAMER</h1>
                    <p id="animSub" class="text-slate-400 text-sm mt-1">¡Nos alegra verte de nuevo!</p>
                </div>
                
                <div class="cute-robot-v1 mt-10 cursor-pointer">
                  <div class="circle-bg">
                    <div class="robot-ear left"></div>
                    <div class="robot-head">
                      <div class="robot-face">
                        <div class="eyes left"></div>
                        <div class="eyes right"></div>
                        <div class="mouth"></div>
                      </div>
                    </div>
                    <div class="robot-ear right"></div>
                    <div class="robot-body"></div>
                  </div>
                </div>
            </div>

            <div id="formPanel" class="w-full md:w-1/2 h-full relative panel-transition p-6 lg:p-8 flex flex-col justify-center">
                
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="w-full h-full flex flex-col justify-center">
                    <ContentTemplate>
                        <asp:HiddenField ID="hdfView" runat="server" Value="login" />
                        
<div id="loginSection" class="show-form w-full flex flex-col justify-center">
                            <h2 class="text-2xl font-bold mb-2 text-center text-white">Iniciar Sesión</h2>
                            
                            <asp:Panel ID="oculto" runat="server" CssClass="space-y-4 mt-4">
                                <div>
                                    <asp:TextBox ID="txt_user" runat="server" placeholder="Usuario o Cédula" CssClass="w-full bg-slate-800 border border-slate-600 rounded-lg px-4 py-3 text-white focus:border-purple-500 outline-none"></asp:TextBox>
                                </div>
                                <div class="relative">
                                    <asp:TextBox ID="txt_pass" runat="server" TextMode="Password" placeholder="Contraseña" CssClass="w-full bg-slate-800 border border-slate-600 rounded-lg px-4 py-3 text-white focus:border-purple-500 outline-none pr-10"></asp:TextBox>
                                    <button type="button" onclick="togglePassword()" class="absolute inset-y-0 right-3 flex items-center text-slate-400 hover:text-purple-400 focus:outline-none">
                                        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                                        </svg>
                                    </button>
                                </div>
                                
                                <div class="flex items-center justify-between mt-2">
                                    <label class="flex items-center text-[11px] text-slate-400 cursor-pointer hover:text-purple-300">
                                        <asp:CheckBox ID="chkRemember" runat="server" CssClass="mr-2 accent-purple-600" /> Recordar usuario
                                    </label>
                                    <a href="Recuperar.aspx" class="text-[11px] text-purple-400 hover:text-purple-300 font-bold transition-colors">¿Olvidaste tu clave?</a>
                                </div>
                                
                                <asp:Button ID="btn_inicio" runat="server" Text="ENTRAR AL JUEGO" CssClass="w-full bg-purple-600 hover:bg-purple-700 text-white font-bold tracking-wider py-3 rounded-lg mt-6 shadow-[0_0_15px_rgba(147,51,234,0.4)] transition-all" OnClick="btn_inicio_Click1" />
                            </asp:Panel>

                            <p class="text-center text-slate-400 text-xs mt-6">
                                ¿Nuevo jugador? <button type="button" onclick="toggleView()" class="text-purple-400 hover:text-purple-300 font-bold">Crea tu avatar aquí</button>
                            </p>
                        </div>

                        <div id="registerSection" class="hide-form w-full h-full flex flex-col">
                            <h2 class="text-xl font-bold mb-4 text-center text-white shrink-0">Registro de Jugador</h2>
                            
                            <div class="flex-1 overflow-y-auto custom-scrollbar pr-3 pb-2 space-y-3">
                                
                                <div class="grid grid-cols-2 gap-2">
                                    <div class="col-span-2 md:col-span-1">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Nombres</label>
                                        <asp:TextBox ID="txtRegNombres" runat="server" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    </div>
                                    <div class="col-span-2 md:col-span-1">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Apellidos</label>
                                        <asp:TextBox ID="txtRegApellidos" runat="server" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    </div>
                                    
                                    <div class="col-span-2 md:col-span-1">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Cédula</label>
                                        <asp:TextBox ID="txtRegCedula" runat="server" MaxLength="10" AutoPostBack="true" OnTextChanged="txtRegCedula_TextChanged" onkeypress="return event.charCode >= 48 && event.charCode <= 57" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                        <asp:Label ID="lblErrorCedula" runat="server" CssClass="text-[10px] text-red-400 font-bold" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-span-2 md:col-span-1">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Nacimiento (+18)</label>
                                        <asp:TextBox ID="txtRegFecha" runat="server" TextMode="Date" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    </div>
                                    
                                    <div class="col-span-2 md:col-span-1">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Celular</label>
                                        <asp:TextBox ID="txtRegCelular" runat="server" MaxLength="10" onkeypress="return event.charCode >= 48 && event.charCode <= 57" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    </div>
                                    <div class="col-span-2 md:col-span-1">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Dirección</label>
                                        <asp:TextBox ID="txtRegDireccion" runat="server" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    </div>

                                    <div class="col-span-2">
                                        <label class="block text-[10px] text-slate-400 mb-0.5">Correo</label>
                                        <asp:TextBox ID="txtRegCorreo" runat="server" TextMode="Email" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="mt-2 text-right">
                                    <asp:Button ID="btnGenerarCred" runat="server" Text="✨ Generar Sugerencias" CssClass="bg-purple-600/30 border border-purple-500 text-purple-300 hover:bg-purple-600 hover:text-white text-[10px] px-3 py-1 rounded transition-colors" OnClick="btnGenerarCred_Click" />
                                </div>

                                <div class="grid grid-cols-2 gap-2 mt-2 p-2 bg-purple-900/10 border border-purple-500/30 rounded">
                                    <div>
                                        <label class="block text-[10px] text-purple-400 mb-0.5">Usuario</label>
                                        <asp:TextBox ID="txtRegUser" runat="server" CssClass="w-full bg-transparent border-b border-purple-500 text-xs px-1 py-1 text-white outline-none focus:border-b-2"></asp:TextBox>
                                    </div>
                                    <div>
                                        <label class="block text-[10px] text-purple-400 mb-0.5">Clave Sugerida</label>
                                        <asp:TextBox ID="txtRegPassSugerida" runat="server" CssClass="w-full bg-transparent border-b border-purple-500 text-xs px-1 py-1 text-white outline-none focus:border-b-2"></asp:TextBox>
                                    </div>
                                </div>
                                
                                <div class="mt-2">
                                    <label class="block text-[10px] text-slate-400 mb-0.5">Confirma tu Contraseña</label>
                                    <asp:TextBox ID="txtRegPassConfirma" runat="server" TextMode="Password" placeholder="Escribe la clave..." onkeyup="checkPasswordMatch()" CssClass="w-full bg-slate-800 border border-slate-600 rounded text-xs px-2 py-1.5 text-white outline-none focus:border-purple-500"></asp:TextBox>
                                    <div id="passMatchIndicator" class="text-[10px] mt-1 h-3"></div> 
                                </div>

                                <div class="border border-slate-600 rounded p-2 bg-slate-800/50 mt-2">
                                    <label class="block text-[10px] text-slate-400 mb-1">Foto Perfil (Solo PNG/JPG - Max 5MB)</label>
                                    <div class="flex items-center gap-2">
                                        <asp:FileUpload ID="fuPerfil" runat="server" accept=".jpg,.jpeg,.png,image/jpeg,image/png" CssClass="flex-1 text-[10px] text-slate-400 file:rounded file:border-0 file:bg-slate-600 file:text-white" />
                                        <asp:Button ID="btnVistaPrevia" runat="server" Text="Ver Foto" OnClick="btnVistaPrevia_Click" CssClass="bg-purple-600 hover:bg-purple-500 text-white text-[10px] px-3 py-1 rounded transition-colors" />
                                    </div>
                                    <div class="flex items-center gap-3 mt-2">
                                        <asp:Image ID="imgPreview" runat="server" CssClass="w-10 h-10 rounded-full border border-purple-500 object-cover bg-slate-700" ImageUrl="https://via.placeholder.com/150" />
                                        <asp:Label ID="lblErrorFoto" runat="server" CssClass="text-[10px] text-slate-400 flex-1" Text="Sube y previsualiza tu foto."></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="shrink-0 mt-4">
                                <asp:Button ID="btnRegistrar" runat="server" Text="COMPLETAR REGISTRO" CssClass="w-full bg-slate-700 hover:bg-slate-600 text-white text-sm font-bold tracking-wider py-2.5 rounded-lg transition-all shadow-md" OnClick="btnRegistrar_Click" />
                                <p class="text-center text-slate-400 text-xs mt-3">
                                    ¿Ya tienes cuenta? <button type="button" onclick="toggleView()" class="text-purple-400 hover:text-purple-300 font-bold transition-colors">Volver al Login</button>
                                </p>
                            </div>
                        </div>

                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnVistaPrevia" />
                        <asp:PostBackTrigger ControlID="btnRegistrar" />
                    </Triggers>
                </asp:UpdatePanel>

            </div>
        </div>
    </form>

    <script>
        function checkPasswordMatch() {
            const passSug = document.getElementById('<%= txtRegPassSugerida.ClientID %>').value;
    const passConf = document.getElementById('<%= txtRegPassConfirma.ClientID %>').value;
            const indicator = document.getElementById('passMatchIndicator');

            if (passConf.length === 0) { indicator.innerHTML = ''; return; }
            if (passSug === passConf) {
                indicator.innerHTML = '✔ Coincide con la clave sugerida';
                indicator.className = 'text-[10px] text-emerald-400 mt-1 font-bold';
            } else {
                indicator.innerHTML = '✖ No coincide';
                indicator.className = 'text-[10px] text-red-400 mt-1 font-bold';
            }
        }

        function toggleView() {
            const hdf = document.getElementById('<%= hdfView.ClientID %>');
            if(hdf) hdf.value = (hdf.value === 'login') ? 'register' : 'login';
            applyViewState();
        }

        function applyViewState() {
            const hdf = document.getElementById('<%= hdfView.ClientID %>');
            const isRegister = (hdf && hdf.value === 'register');
            
            const animPanel = document.getElementById('animPanel');
            const formPanel = document.getElementById('formPanel');
            const loginSection = document.getElementById('loginSection');
            const registerSection = document.getElementById('registerSection');
            const animTitle = document.getElementById('animTitle');
            const animSub = document.getElementById('animSub');
            const isDesktop = window.innerWidth >= 768;

            if (isRegister) {
                if(isDesktop && animPanel && formPanel) { 
                    animPanel.style.transform = 'translateX(100%)'; 
                    formPanel.style.transform = 'translateX(-100%)'; 
                }
                if (loginSection) { loginSection.classList.remove('show-form'); loginSection.classList.add('hide-form'); }
                if (registerSection) { registerSection.classList.remove('hide-form'); registerSection.classList.add('show-form'); }
                if (animTitle) animTitle.innerText = "NUEVO JUGADOR";
                if (animSub) animSub.innerText = "Configura tu avatar y credenciales";
            } else {
                if(isDesktop && animPanel && formPanel) { 
                    animPanel.style.transform = 'translateX(0)'; 
                    formPanel.style.transform = 'translateX(0)'; 
                }
                if (registerSection) { registerSection.classList.remove('show-form'); registerSection.classList.add('hide-form'); }
                if (loginSection) { loginSection.classList.remove('hide-form'); loginSection.classList.add('show-form'); }
                if (animTitle) animTitle.innerText = "PORTAL GAMER";
                if (animSub) animSub.innerText = "¡Nos alegra verte de nuevo!";
            }
        }

        document.addEventListener('DOMContentLoaded', applyViewState);
        if (typeof window.Sys !== 'undefined') {
            window.Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function() { applyViewState(); });
        }

        function togglePassword() {
        const pwd = document.getElementById('<%= txt_pass.ClientID %>');
        pwd.type = (pwd.type === 'password') ? 'text' : 'password';
        }

    </script>
</body>
</html>