using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace Capa_Negocio
{
    public class CN_WhatsApp
    {
        // ⚠️ Reemplaza estos valores con los de tu cuenta UltraMsg
        private static readonly string instanceId = "instance175470"; // ej: "instance12345"
        private static readonly string token = "3cd7do5b3vex5nfu";        // ej: "xxxxxxxxxxxxxxxx"

        public static bool EnviarMensaje(string numeroCelular, string mensaje)
        {
            try
            {
                // Normalizar número: quitar el 0 inicial y agregar código Ecuador (593)
                string numero = numeroCelular.Trim();
                if (numero.StartsWith("0"))
                    numero = "593" + numero.Substring(1);
                numero = numero.Replace("+", "").Replace(" ", "");

                string url = $"https://api.ultramsg.com/{instanceId}/messages/chat";

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);

                    var contenido = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("token",  token),
                        new KeyValuePair<string, string>("to",     numero),
                        new KeyValuePair<string, string>("body",   mensaje)
                    });

                    var respuesta = client.PostAsync(url, contenido).Result;
                    return respuesta.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ERROR WhatsApp: " + ex.Message);
                return false;
            }
        }
    }
}
