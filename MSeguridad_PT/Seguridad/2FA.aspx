<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="2FA.aspx.cs" Inherits="MSeguridad_PT.Seguridad._2FA" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Verificación de Seguridad | Portal Gamer</title>
    
    <link href="https://fonts.googleapis.com/css2?family=Roboto+Serif:wght@300;400;700&display=swap" rel="stylesheet">
    <script src="https://cdn.tailwindcss.com"></script>
    <script src="https://unpkg.com/html5-qrcode"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        body { background-color: #0f172a; color: white; font-family: 'Roboto Serif', serif; }
        .bg-grid { background-image: radial-gradient(#334155 1px, transparent 1px); background-size: 30px 30px; }
    </style>
</head>
<body class="bg-grid h-screen flex items-center justify-center p-4">
    <form id="form1" runat="server" class="w-full max-w-md">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="bg-slate-900/90 backdrop-blur-xl border border-slate-700 rounded-3xl shadow-2xl p-8">
            <div class="text-center mb-6">
                <h1 class="text-3xl font-bold text-purple-500 tracking-widest mb-2">SEGURIDAD</h1>
                <p class="text-slate-400 text-sm">Autenticación en 2 Pasos</p>
            </div>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="space-y-5">
                        <div class="text-center bg-slate-800 rounded-lg p-4 border border-slate-700">
                            <p class="text-xs text-slate-300 mb-2">Hemos enviado un código a tu correo registrado. Puedes ingresarlo manualmente o escanear el código QR adjunto.</p>
                            <asp:TextBox ID="txt_otp" runat="server" CssClass="w-full bg-slate-900 border border-purple-500 rounded-lg px-4 py-3 text-white text-center tracking-widest text-2xl focus:outline-none focus:ring-2 focus:ring-purple-500" placeholder="XXXX-XXXX"></asp:TextBox>
                        </div>

                        <div id="qr-reader" class="w-full rounded-lg overflow-hidden border border-slate-600 hidden"></div>
                        
                        <div class="flex gap-3">
                            <button type="button" id="btnScanQR" onclick="startScanner()" class="w-1/2 bg-slate-700 hover:bg-slate-600 text-white font-bold text-sm py-3 rounded-lg transition-all flex items-center justify-center gap-2">
                                📷 Escanear QR
                            </button>
                            <asp:Button ID="btn_validar" runat="server" Text="VERIFICAR" CssClass="w-1/2 bg-purple-600 hover:bg-purple-700 text-white font-bold tracking-wider py-3 rounded-lg shadow-[0_0_15px_rgba(147,51,234,0.4)] transition-all" OnClick="btn_validar_Click" />
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>

    <script>
        let html5QrcodeScanner = null;

        function startScanner() {
            const qrReaderDiv = document.getElementById('qr-reader');
            qrReaderDiv.classList.remove('hidden');
            
            if (!html5QrcodeScanner) {
                html5QrcodeScanner = new Html5QrcodeScanner(
                    "qr-reader", { fps: 10, qrbox: { width: 250, height: 250 } }
                );
                html5QrcodeScanner.render(onScanSuccess, onScanError);
            }
        }

        function onScanSuccess(decodedText, decodedResult) {
            const txtOtp = document.getElementById('<%= txt_otp.ClientID %>');
        if (txtOtp) {
            txtOtp.value = decodedText;
        }
            
        html5QrcodeScanner.clear();
        document.getElementById('qr-reader').classList.add('hidden');
        html5QrcodeScanner = null;
    }

    function onScanError(errorMessage) {
        // Ignorar silenciosamente
    }
    </script>
</body>
</html>