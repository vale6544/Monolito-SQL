using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MSeguridad_PT.Mantenimiento
{
    public partial class Usu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["_panel"] = "menu";
                ActualizarInterfaz();
            }
            else
            {
                string panel = (string)Session["_panel"];
                if (panel == "tresraya") ActualizarTableroTR();

                // IMPORTANTE: Para el Ahorcado ahora llamamos a DibujarAhorcado en el Postback
                // para que la categoría y la palabra no se borren de la pantalla.
                if (panel == "ahorcado") DibujarAhorcado();
            }
        }

        private void ActualizarInterfaz()
        {
            string panel = (string)Session["_panel"];
            pnlMenu.Visible = (panel == "menu");
            pnlContenedorJuego.Visible = (panel != "menu");

            pnlAdivinar.Visible = (panel == "adivinar");
            pnlTresRaya.Visible = (panel == "tresraya");
            pnlAhorcado.Visible = (panel == "ahorcado");
            pnlSerpiente.Visible = (panel == "serpiente");

            if (panel == "adivinar")
            {
                lblTituloJuego.Text = "🔢 Adivinar Número";
                litInstrucciones.Text = "<p class='text-slate-300 text-sm'>He pensado un número secreto entre <b>1 y 1000</b>.<br><br>Tienes 10 intentos para encontrarlo. Después de cada intento, te diré si el número es mayor o menor al que escribiste.</p>";
                IniciarAdivinar();
            }
            else if (panel == "tresraya")
            {
                lblTituloJuego.Text = "❌⭕ Tres en Raya";
                litInstrucciones.Text = "<p class='text-slate-300 text-sm'>El clásico Tic-Tac-Toe. Juegas con las <b>X</b>.<br><br>Intenta alinear tres marcas en horizontal, vertical o diagonal antes que la CPU. ¡La máquina no te lo pondrá fácil!</p>";
                IniciarTresRaya();
            }
            else if (panel == "ahorcado")
            {
                lblTituloJuego.Text = "🔤 Ahorcado";
                litInstrucciones.Text = "<p class='text-slate-300 text-sm'>Adivina la palabra oculta seleccionando letras del teclado.<br><br>Si fallas <b>6 veces</b>, el personaje será ahorcado y perderás la partida. ¡Suerte!</p>";
                IniciarAhorcado();
            }
            else if (panel == "serpiente")
            {
                lblTituloJuego.Text = "🐍 Serpiente Neón";
                litInstrucciones.Text = "<p class='text-slate-300 text-sm'>Mueve la serpiente con las <b>flechas del teclado</b>.<br><br>Come los cuadros verdes para crecer. El juego termina si chocas con las paredes o con tu propio cuerpo.</p>";
            }
        }

        protected void btnIrAdivinar_Click(object sender, EventArgs e) { Session["_panel"] = "adivinar"; ActualizarInterfaz(); }
        protected void btnIrTresRaya_Click(object sender, EventArgs e) { Session["_panel"] = "tresraya"; ActualizarInterfaz(); }
        protected void btnIrAhorcado_Click(object sender, EventArgs e) { Session["_panel"] = "ahorcado"; ActualizarInterfaz(); }
        protected void btnIrSerpiente_Click(object sender, EventArgs e) { Session["_panel"] = "serpiente"; ActualizarInterfaz(); }
        protected void btnVolver_Click(object sender, EventArgs e) { Session["_panel"] = "menu"; ActualizarInterfaz(); }

        // ==========================================
        //  1. LOGICA ADIVINAR NÚMERO
        // ==========================================
        private void IniciarAdivinar()
        {
            Session["AN_Sec"] = new Random().Next(1, 1001);
            Session["AN_Int"] = 10;
            lblAN_Intentos.Text = "10";
            lblAN_Mensaje.Text = "";
            txtAN_Numero.Text = "";
            txtAN_Numero.Enabled = true;
            btnAN_Adivinar.Enabled = true;
        }

        protected void btnAN_Adivinar_Click(object sender, EventArgs e)
        {
            int num; if (!int.TryParse(txtAN_Numero.Text, out num)) return;
            int sec = (int)Session["AN_Sec"];
            int tries = (int)Session["AN_Int"] - 1;
            Session["AN_Int"] = tries;
            lblAN_Intentos.Text = tries.ToString();

            if (num == sec)
            {
                lblAN_Mensaje.Text = "🎉 ¡CORRECTO!";
                lblAN_Mensaje.CssClass = "block mt-6 font-bold text-2xl text-emerald-400";
                txtAN_Numero.Enabled = false; btnAN_Adivinar.Enabled = false;
            }
            else if (tries <= 0)
            {
                lblAN_Mensaje.Text = "💀 PERDISTE. ERA EL " + sec;
                lblAN_Mensaje.CssClass = "block mt-6 font-bold text-xl text-red-500";
                txtAN_Numero.Enabled = false; btnAN_Adivinar.Enabled = false;
            }
            else
            {
                lblAN_Mensaje.Text = num > sec ? "MÁS BAJO ⬇️" : "MÁS ALTO ⬆️";
                lblAN_Mensaje.CssClass = "block mt-6 font-bold text-xl text-yellow-400";
            }
            txtAN_Numero.Text = "";
        }


        protected void btnAN_Reiniciar_Click(object sender, EventArgs e) { IniciarAdivinar(); }

        // ==========================================
        //  2. LOGICA TRES EN RAYA
        // ==========================================
        private void IniciarTresRaya() { Session["TR_Tab"] = new char[9] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' }; Session["TR_Fin"] = false; lblTurnoTR.Text = "Tu turno ❌"; ActualizarTableroTR(); }
        private void ActualizarTableroTR()
        {
            char[] tab = (char[])Session["TR_Tab"];
            for (int i = 0; i < 9; i++)
            {
                Button b = (Button)pnlTresRaya.FindControl("btnTR" + i);
                b.Text = tab[i] == ' ' ? "" : tab[i].ToString();
                b.CssClass = "ttt-cell " + (tab[i] == 'X' ? "ttt-x" : "ttt-o");
                b.Enabled = (tab[i] == ' ' && !(bool)Session["TR_Fin"]);
            }
        }
        protected void BtnTR_Click(object sender, EventArgs e)
        {
            char[] tab = (char[])Session["TR_Tab"]; int p = int.Parse(((Button)sender).CommandArgument);
            tab[p] = 'X'; int cpu = Array.IndexOf(tab, ' '); if (cpu != -1) tab[cpu] = 'O';

            // Evaluaciones super básicas de final de partida para evitar errores
            if (CheckGanador(tab, 'X')) { Session["TR_Fin"] = true; lblTurnoTR.Text = "🏆 ¡Ganaste!"; }
            else if (CheckGanador(tab, 'O')) { Session["TR_Fin"] = true; lblTurnoTR.Text = "🤖 ¡CPU Gana!"; }
            else if (!tab.Contains(' ')) { Session["TR_Fin"] = true; lblTurnoTR.Text = "🤝 ¡Empate!"; }

            Session["TR_Tab"] = tab; ActualizarTableroTR();
        }
        private bool CheckGanador(char[] t, char j)
        {
            int[][] l = { new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 }, new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 }, new[] { 0, 4, 8 }, new[] { 2, 4, 6 } };
            return l.Any(x => t[x[0]] == j && t[x[1]] == j && t[x[2]] == j);
        }

        protected void btnNuevoTR_Click(object sender, EventArgs e) { IniciarTresRaya(); }

        // ==========================================
        //  3. LOGICA AHORCADO (CORREGIDA)
        // ==========================================
        private void IniciarAhorcado()
        {
            // Creamos una lista de palabras con sus respectivas categorías
            var listaPalabras = new[] {
                new { P = "COMPUTADORA", C = "Tecnología" },
                new { P = "ALGORITMO", C = "Tecnología" },
                new { P = "PROGRAMADOR", C = "Tecnología" },
                new { P = "CHOCOLATE", C = "Comida" },
                new { P = "HAMBURGUESA", C = "Comida" },
                new { P = "ECUADOR", C = "Países" },
                new { P = "ARGENTINA", C = "Países" },
                new { P = "PIKACHU", C = "Videojuegos" }
            };

            var seleccion = listaPalabras[new Random().Next(listaPalabras.Length)];

            Session["AH_Pal"] = seleccion.P;
            Session["AH_Cat"] = seleccion.C; // Guardamos la categoría en la sesión
            Session["AH_Let"] = "";
            Session["AH_Err"] = 0;
            Session["AH_Fin"] = false;

            DibujarAhorcado();
        }

        private void DibujarAhorcado()
        {
            if (Session["AH_Pal"] == null) return;

            string pal = (string)Session["AH_Pal"];
            string lets = (string)Session["AH_Let"];
            int err = (int)Session["AH_Err"];

            // 1. Mostramos la categoría (La Pista)
            lblCategoriaAhorcado.Text = Session["AH_Cat"].ToString();

            // 2. Dibujamos el monigote
            string[] draw = {
                "  +---+\n  |   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n  |   |\n=========",
                "  +---+\n  |   |\n  O   |\n /|   |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n /    |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n / \\  |\n========="
            };
            lblDibujoAhorcado.Text = draw[Math.Min(err, 6)];
            lblErroresAhorcado.Text = err + "/6";

            // 3. Dibujamos los espacios de la palabra
            StringBuilder sb = new StringBuilder();
            foreach (char c in pal)
            {
                sb.Append(lets.Contains(c) ? c.ToString() : "_").Append(" ");
            }
            lblPalabraAhorcado.Text = sb.ToString();

            // 4. Actualizamos el teclado
            rptTeclado.DataSource = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            rptTeclado.DataBind();
        }

        protected bool LetraUsada(string l)
        {
            if (Session["AH_Let"] == null) return false;
            return ((string)Session["AH_Let"]).Contains(l) || (bool)Session["AH_Fin"];
        }

        protected string ClaseLetra(string l)
        {
            string letras = (string)Session["AH_Let"];
            string pal = (string)Session["AH_Pal"];

            if (!letras.Contains(l))
                return "letra-btn bg-slate-700 text-white hover:bg-purple-600 m-0.5 border border-slate-600";

            if (pal.Contains(l))
                return "letra-btn bg-emerald-600 text-white opacity-40 m-0.5";

            return "letra-btn bg-red-600 text-white opacity-40 m-0.5";
        }

        protected void rptTeclado_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if ((bool)Session["AH_Fin"]) return;

            string letra = e.CommandArgument.ToString();
            Session["AH_Let"] += letra;
            string palabra = (string)Session["AH_Pal"];

            if (!palabra.Contains(letra))
            {
                int errores = (int)Session["AH_Err"] + 1;
                Session["AH_Err"] = errores;
                if (errores >= 6)
                {
                    Session["AH_Fin"] = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "al", $"Swal.fire('💀 Perdiste', 'La palabra era {palabra}', 'error');", true);
                }
            }
            else
            {
                if (palabra.All(c => ((string)Session["AH_Let"]).Contains(c)))
                {
                    Session["AH_Fin"] = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "aw", "Swal.fire('🎉 ¡Ganaste!', '¡Lo lograste!', 'success');", true);
                }
            }
            DibujarAhorcado();
        }

        protected void btnNuevoAhorcado_Click(object sender, EventArgs e)
        {
            IniciarAhorcado();

        }
    }
}

    