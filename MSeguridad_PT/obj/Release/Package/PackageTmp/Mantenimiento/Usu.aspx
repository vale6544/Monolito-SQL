<%@ Page Title="Zona Gamer" Language="C#" MasterPageFile="~/Mantenimiento/Principal.Master" AutoEventWireup="true" CodeBehind="Usu.aspx.cs" Inherits="MSeguridad_PT.Mantenimiento.Usu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <style>
        .game-card { transition: transform 0.2s; }
        .game-card:hover { transform: translateY(-4px); box-shadow: 0 8px 32px rgba(168, 85, 247, 0.25); }
        .instruction-box { background: rgba(30, 41, 59, 0.5); border-left: 4px solid #7c3aed; padding: 1.5rem; border-radius: 0.75rem; }
        
        /* TRES EN RAYA */
        .ttt-cell { width: 90px; height: 90px; font-size: 38px; font-weight: 900; border: 2px solid #475569; background-color: #1e293b; color: white; border-radius: 8px;}
        .ttt-x { color: #a855f7 !important; }
        .ttt-o { color: #06b6d4 !important; }

        /* AHORCADO */
        .letra-btn { width: 36px; height: 36px; font-weight: 700; font-size: 13px; border-radius: 6px; cursor: pointer; transition: all 0.2s;}
        .letra-btn:disabled { cursor: not-allowed; }
        .blancos-palabra { letter-spacing: 8px; font-size: 24px; font-family: 'Courier New', monospace; }

        /* SNAKE */
        #snakeCanvas { background-color: #0f172a; border: 4px solid #7c3aed; border-radius: 12px; display: block; margin: 0 auto; box-shadow: 0 0 20px rgba(124, 58, 237, 0.3); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<asp:ScriptManager ID="ScriptManager1" runat="server" />

<asp:UpdatePanel ID="upGeneral" runat="server">
    <ContentTemplate>
        <asp:HiddenField ID="hdnPanelActivo" runat="server" Value="menu" />

        <asp:Panel ID="pnlMenu" runat="server">
            <div class="mb-8 text-center lg:text-left">
                <h2 class="text-3xl font-bold text-white tracking-wider">Zona de <span class="text-purple-400">Juegos</span></h2>
                <p class="text-slate-400">Selecciona un juego para comenzar</p>
            </div>
            <div class="grid grid-cols-1 gap-6 md:grid-cols-2 xl:grid-cols-4">
                <div class="game-card rounded-2xl border border-slate-700 bg-slate-800/70 p-6 text-center shadow-lg">
                    <div class="text-4xl mb-3">🔢</div>
                    <h4 class="text-xl font-bold text-white mb-4">Adivinar Número</h4>
                    <asp:Button ID="btnIrAdivinar" runat="server" Text="JUGAR" CssClass="w-full bg-yellow-600 hover:bg-yellow-500 text-white font-bold py-2 rounded-lg" OnClick="btnIrAdivinar_Click" />
                </div>
                <div class="game-card rounded-2xl border border-slate-700 bg-slate-800/70 p-6 text-center shadow-lg">
                    <div class="text-4xl mb-3">❌⭕</div>
                    <h4 class="text-xl font-bold text-white mb-4">Tres en Raya</h4>
                    <asp:Button ID="btnIrTresRaya" runat="server" Text="JUGAR" CssClass="w-full bg-emerald-600 hover:bg-emerald-500 text-white font-bold py-2 rounded-lg" OnClick="btnIrTresRaya_Click" />
                </div>
                <div class="game-card rounded-2xl border border-slate-700 bg-slate-800/70 p-6 text-center shadow-lg">
                    <div class="text-4xl mb-3">🔤</div>
                    <h4 class="text-xl font-bold text-white mb-4">Ahorcado</h4>
                    <asp:Button ID="btnIrAhorcado" runat="server" Text="JUGAR" CssClass="w-full bg-red-600 hover:bg-red-500 text-white font-bold py-2 rounded-lg" OnClick="btnIrAhorcado_Click" />
                </div>
                <div class="game-card rounded-2xl border border-slate-700 bg-slate-800/70 p-6 text-center shadow-lg">
                    <div class="text-4xl mb-3">🐍</div>
                    <h4 class="text-xl font-bold text-white mb-4">Serpiente</h4>
                    <asp:Button ID="btnIrSerpiente" runat="server" Text="JUGAR" CssClass="w-full bg-purple-600 hover:bg-purple-500 text-white font-bold py-2 rounded-lg" OnClick="btnIrSerpiente_Click" />
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlContenedorJuego" runat="server" Visible="false">
            <div class="mb-6 flex items-center justify-between">
                <asp:Label ID="lblTituloJuego" runat="server" CssClass="text-2xl font-bold text-white" />
                <asp:Button ID="btnVolver" runat="server" Text="← Volver al Menú" CssClass="bg-slate-700 hover:bg-slate-600 text-white px-4 py-2 rounded-lg text-sm" OnClick="btnVolver_Click" />
            </div>

            <div class="grid grid-cols-1 lg:grid-cols-4 gap-8">
                <div class="lg:col-span-1">
                    <div class="instruction-box">
                        <h3 class="text-purple-400 font-bold mb-3 flex items-center gap-2">📜 Cómo Jugar</h3>
                        <asp:Literal ID="litInstrucciones" runat="server" />
                    </div>
                </div>

                <div class="lg:col-span-3 bg-slate-800/80 rounded-2xl p-8 border border-slate-700 shadow-2xl flex flex-col items-center justify-center">
                    
                    <asp:Panel ID="pnlAdivinar" runat="server" Visible="false" CssClass="text-center w-full">
                        <p class="text-slate-300 mb-6">Intentos restantes: <asp:Label ID="lblAN_Intentos" runat="server" CssClass="text-yellow-400 font-bold text-2xl" /></p>
                        <div class="flex gap-2 max-w-xs mx-auto">
                            <asp:TextBox ID="txtAN_Numero" runat="server" TextMode="Number" CssClass="w-full bg-slate-900 border border-purple-500 rounded-lg px-4 py-3 text-white text-center text-xl outline-none" placeholder="000" />
                            <asp:Button ID="btnAN_Adivinar" runat="server" Text="OK" CssClass="bg-purple-600 hover:bg-purple-500 px-6 rounded-lg font-bold text-white transition-colors" OnClick="btnAN_Adivinar_Click" />
                        </div>
                        <asp:Label ID="lblAN_Mensaje" runat="server" CssClass="block mt-6 font-bold text-lg" />
                        
                        <div class="mt-6">
                            <asp:Button ID="btnAN_Reiniciar" runat="server" Text="🔄 Reiniciar Juego" CssClass="bg-slate-700 hover:bg-slate-600 text-white px-4 py-2 rounded-lg font-bold text-sm" OnClick="btnAN_Reiniciar_Click" />
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlTresRaya" runat="server" Visible="false">
                        <div class="text-center mb-6">
                            <asp:Label ID="lblTurnoTR" runat="server" CssClass="bg-slate-900 px-6 py-2 rounded-full border border-purple-500 text-white font-bold" />
                        </div>
                        <div style="display:grid; grid-template-columns: repeat(3, 90px); gap: 8px;">
                            <asp:Button ID="btnTR0" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="0" />
                            <asp:Button ID="btnTR1" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="1" />
                            <asp:Button ID="btnTR2" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="2" />
                            <asp:Button ID="btnTR3" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="3" />
                            <asp:Button ID="btnTR4" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="4" />
                            <asp:Button ID="btnTR5" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="5" />
                            <asp:Button ID="btnTR6" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="6" />
                            <asp:Button ID="btnTR7" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="7" />
                            <asp:Button ID="btnTR8" runat="server" CssClass="ttt-cell" OnClick="BtnTR_Click" CommandArgument="8" />
                        </div>
                        
                        <div class="text-center mt-6">
                            <asp:Button ID="btnNuevoTR" runat="server" Text="🔄 Reiniciar Partida" CssClass="bg-emerald-700 hover:bg-emerald-600 text-white font-bold rounded-lg px-4 py-2 text-sm" OnClick="btnNuevoTR_Click" />
                        </div>
                    </asp:Panel>

<asp:Panel ID="pnlAhorcado" runat="server" Visible="false" CssClass="w-full">
                        <div class="flex flex-col md:flex-row gap-8 items-center justify-center">
                            
                            <div class="text-center">
                                <asp:Label ID="lblDibujoAhorcado" runat="server" CssClass="font-mono text-white bg-slate-900 p-4 rounded-xl border border-slate-700 whitespace-pre inline-block" />
                                <p class="text-xs text-slate-500 uppercase mt-3">Errores: <asp:Label ID="lblErroresAhorcado" runat="server" CssClass="text-red-500 font-bold text-base" /></p>
                            </div>

                            <div class="text-center">
                                <p class="text-sm text-slate-400 mb-2">Pista: <asp:Label ID="lblCategoriaAhorcado" runat="server" CssClass="text-purple-400 font-bold uppercase tracking-widest" /></p>
                                
                                <asp:Label ID="lblPalabraAhorcado" runat="server" CssClass="blancos-palabra text-white font-bold block mb-6" />
                                
                                <div class="flex flex-wrap gap-1 justify-center max-w-sm mx-auto bg-slate-900 p-3 rounded-xl border border-slate-700">
                                    <asp:Repeater ID="rptTeclado" runat="server" OnItemCommand="rptTeclado_ItemCommand">
                                        <ItemTemplate>
                                            <asp:Button ID="btnLetra" runat="server" Text='<%# Container.DataItem %>' CommandArgument='<%# Container.DataItem %>' 
                                                Enabled='<%# !LetraUsada(Container.DataItem.ToString()) %>'
                                                CssClass='<%# ClaseLetra(Container.DataItem.ToString()) %>' />
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                                
                                <div class="mt-6">
                                    <asp:Button ID="btnNuevoAhorcado" runat="server" Text="🔄 Nueva Palabra" CssClass="bg-red-700 hover:bg-red-600 text-white font-bold rounded-lg px-4 py-2 text-sm" OnClick="btnNuevoAhorcado_Click" />
                                </div>
                            </div>
                            
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlSerpiente" runat="server" Visible="false" CssClass="text-center">
                        <div class="flex justify-between w-full max-w-[400px] mb-4 mx-auto">
                            <span class="text-emerald-400 font-mono font-bold text-lg">PUNTOS: <span id="scoreVal">0</span></span>
                            <button type="button" onclick="reiniciarSnake()" class="bg-purple-600 hover:bg-purple-500 text-white px-4 py-1 rounded font-bold text-sm transition-colors">▶ REINICIAR</button>
                        </div>
                        <canvas id="snakeCanvas" width="400" height="400"></canvas>
                        <p class="text-slate-500 text-xs mt-4">🎮 Usa las flechas de tu teclado para mover la serpiente.</p>
                    </asp:Panel>

                </div>
            </div>
        </asp:Panel>
    </ContentTemplate>
</asp:UpdatePanel>

<script>
// LÓGICA DE LA SERPIENTE (Totalmente en JS para evitar lag del servidor)
let canvas, ctx, snake, food, dx, dy, score, gameInterval;

function initSnake() {
    canvas = document.getElementById("snakeCanvas");
    if (!canvas) return;
    ctx = canvas.getContext("2d");
    document.addEventListener("keydown", cambiarDireccion);
    reiniciarSnake();
}

function reiniciarSnake() {
    if (gameInterval) clearInterval(gameInterval);
    snake = [{ x: 200, y: 200 }, { x: 180, y: 200 }, { x: 160, y: 200 }];
    dx = 20; dy = 0; score = 0;
    document.getElementById("scoreVal").innerText = score;
    crearComida();
    gameInterval = setInterval(dibujarJuego, 100);
}

function dibujarJuego() {
    if (perdio()) {
        clearInterval(gameInterval);
        Swal.fire({ title: '¡Auch!', text: 'Puntaje final: ' + score, icon: 'error', confirmButtonColor: '#7c3aed', background: '#1e293b', color: '#fff' });
        return;
    }
        
    // Dibujar fondo
    ctx.fillStyle = "#0f172a";
    ctx.fillRect(0, 0, canvas.width, canvas.height);
        
    // Dibujar Comida
    ctx.fillStyle = "#10b981";
    ctx.fillRect(food.x, food.y, 20, 20);

    // Mover Serpiente
    const cabeza = { x: snake[0].x + dx, y: snake[0].y + dy };
    snake.unshift(cabeza);

    if (cabeza.x === food.x && cabeza.y === food.y) {
        score += 10;
        document.getElementById("scoreVal").innerText = score;
        crearComida();
    } else {
        snake.pop(); // Solo borra la cola si no comió
    }

    // Dibujar cuerpo de la serpiente
    snake.forEach((p, i) => {
        ctx.fillStyle = i === 0 ? "#a855f7" : "#6b21a8";
        ctx.fillRect(p.x, p.y, 20, 20);
    });
}

function crearComida() {
    food = {
        x: Math.floor(Math.random() * 19) * 20,
        y: Math.floor(Math.random() * 19) * 20
    };
}

function cambiarDireccion(e) {
    const ar = 38, ab = 40, iz = 37, de = 39;
    if (e.keyCode === ar && dy === 0) { dx = 0; dy = -20; }
    if (e.keyCode === ab && dy === 0) { dx = 0; dy = 20; }
    if (e.keyCode === iz && dx === 0) { dx = -20; dy = 0; }
    if (e.keyCode === de && dx === 0) { dx = 20; dy = 0; }
    // Prevenir que la página haga scroll al jugar
    if ([32, 37, 38, 39, 40].indexOf(e.keyCode) > -1) e.preventDefault();
}

function perdio() {
    const c = snake[0];
    const choqueCuerpo = snake.slice(1).some(p => p.x === c.x && p.y === c.y);
    return c.x < 0 || c.x >= 400 || c.y < 0 || c.y >= 400 || choqueCuerpo;
}

// Asegurar que el script se cargue al iniciar y al usar los UpdatePanels
document.addEventListener("DOMContentLoaded", function() {
    if (document.getElementById("snakeCanvas")) initSnake();
});
    
if (typeof Sys !== 'undefined') {
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function() {
        if (document.getElementById("snakeCanvas")) initSnake();
    });
}
</script>
</asp:Content>