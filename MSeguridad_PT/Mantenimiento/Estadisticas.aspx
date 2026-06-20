<%@ Page Title="Estadísticas de Producto" Language="C#" MasterPageFile="~/Mantenimiento/Principal.Master" AutoEventWireup="true" CodeBehind="Estadisticas.aspx.cs" Inherits="MSeguridad_PT.Mantenimiento.Estadisticas" EnableViewStateMac="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Importamos la librería de Gráficos -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    
    <style>
        /* CSS para un carrusel suave sin necesidad de JavaScript pesado */
        .carrusel-contenedor {
            display: flex;
            overflow-x: auto;
            scroll-snap-type: x mandatory;
            scroll-behavior: smooth;
            gap: 1rem;
            padding-bottom: 1rem;
        }
        .carrusel-item {
            flex: 0 0 100%;
            scroll-snap-align: center;
            border-radius: 0.75rem;
            overflow: hidden;
        }
        /* Ocultar la barra de desplazamiento para que se vea más limpio */
        .carrusel-contenedor::-webkit-scrollbar { height: 8px; }
        .carrusel-contenedor::-webkit-scrollbar-track { background: #1e293b; border-radius: 4px; }
        .carrusel-contenedor::-webkit-scrollbar-thumb { background: #7c3aed; border-radius: 4px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="mb-6 flex justify-between items-center">
        <h2 class="text-3xl font-bold text-white tracking-wider">
            Detalles y <span class="text-purple-500">Estadísticas</span>
        </h2>
        <a href="Catalogo.aspx" class="bg-slate-700 hover:bg-slate-600 text-white font-bold py-2 px-4 rounded-lg transition-all text-sm">
            ⬅️ Volver al Catálogo
        </a>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        
        <!-- ========================================== -->
        <!-- COLUMNA 1: EL CARRUSEL CON REPEATER (1 a N)-->
        <!-- ========================================== -->
        <div class="lg:col-span-1 rounded-2xl border border-slate-700 bg-slate-800/80 p-5 shadow-xl">
            <h3 class="text-lg font-bold text-white mb-4">📸 Galería del Producto</h3>
            
            <div class="carrusel-contenedor">
                <asp:Repeater ID="rptCarrusel" runat="server">
                    <ItemTemplate>
                        <div class="carrusel-item bg-slate-900 border border-slate-600 flex items-center justify-center h-64">
                            <!-- ResolveUrl transforma el texto de la base de datos en una ruta real -->
                            <img src='<%# ResolveUrl(Eval("imgpro_path").ToString()) %>' 
                                 alt="Foto Producto" 
                                 class="max-w-full max-h-full object-cover" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                
                <!-- Mensaje por si no hay fotos -->
                <asp:Label ID="lblSinFotos" runat="server" Visible="false" 
                    CssClass="w-full text-center text-slate-400 py-10 block">
                    No hay imágenes registradas.
                </asp:Label>
            </div>
            <p class="text-xs text-slate-500 text-center mt-2">Desliza para ver más imágenes</p>
        </div>

        <!-- ========================================== -->
        <!-- COLUMNA 2: INFO Y GRÁFICOS (CHARTS)        -->
        <!-- ========================================== -->
        <div class="lg:col-span-2 rounded-2xl border border-slate-700 bg-slate-800/80 p-5 shadow-xl">
            
            <!-- Cabecera de Información -->
            <div class="border-b border-slate-700 pb-4 mb-6">
                <asp:Label ID="lblCodigo" runat="server" CssClass="text-purple-400 font-mono text-sm block mb-1"></asp:Label>
                <asp:Label ID="lblNombre" runat="server" CssClass="text-2xl font-bold text-white block mb-2"></asp:Label>
                <div class="flex gap-6">
                    <span class="text-emerald-400 font-bold text-xl">
                        Precio: $<asp:Label ID="lblPrecio" runat="server"></asp:Label>
                    </span>
                    <span class="text-blue-400 font-bold text-xl">
                        Stock: <asp:Label ID="lblStock" runat="server"></asp:Label>
                    </span>
                </div>
            </div>

            <!-- El Lienzo (Canvas) para el Gráfico -->
            <h3 class="text-lg font-bold text-white mb-4">Rendimiento (Últimos 6 meses)</h3>
            <div class="bg-slate-900 rounded-lg p-4 border border-slate-700 h-72 w-full flex justify-center">
                <canvas id="graficoVentas"></canvas>
            </div>
            
            <!-- HiddenField para pasar los datos de C# a JavaScript -->
            <asp:HiddenField ID="hfDatosGrafico" runat="server" />
        </div>
    </div>

    <!-- Script para dibujar el gráfico -->
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            // 1. Leemos los datos que C# dejó escondidos en el HiddenField
            var datosEscondidos = document.getElementById('<%= hfDatosGrafico.ClientID %>').value;
            
            // Si hay datos, dibujamos el chart
            if (datosEscondidos) {
                var arregloDatos = JSON.parse(datosEscondidos); // Convertimos el texto a un arreglo de JS

                var ctx = document.getElementById('graficoVentas').getContext('2d');
                var miGrafico = new Chart(ctx, {
                    type: 'bar', // Tipo de gráfico: barras
                    data: {
                        labels: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio'],
                        datasets: [{
                            label: 'Unidades Vendidas',
                            data: arregloDatos, // Usamos los datos de C#
                            backgroundColor: 'rgba(124, 58, 237, 0.5)', // Morado Tailwind (Purple-600)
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
        });
    </script>
</asp:Content>