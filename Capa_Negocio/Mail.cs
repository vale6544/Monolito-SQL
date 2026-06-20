using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using QRCoder;

namespace Capa_Negocio
{
    public class Mail
    {
        // ── Credenciales centralizadas ──────────────────────────────────
        private const string CORREO_ORIGEN = "ibararvale@gmail.com";
        private const string APP_PASSWORD = "kcgp zwvd tmyl wtaq";

        // ── Helper: crea y configura el SmtpClient ──────────────────────
        private SmtpClient CrearSmtp()
        {
            return new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(CORREO_ORIGEN, APP_PASSWORD),
                EnableSsl = true,
                // Evita timeout en servidores lentos
                Timeout = 15000
            };
        }

        // ================================================================
        // MÉTODO A — Login 2FA  (envía OTP + imagen QR incrustada)
        // ================================================================
        public bool envia_correo(string correoDestino, string codigoOTP)
        {
            // El MemoryStream NO puede estar dentro de un 'using' aquí,
            // porque SmtpClient.Send() necesita leerlo de forma diferida.
            // Lo liberamos manualmente después del Send.
            MemoryStream ms = null;
            try
            {
                // 1. Generar QR en memoria
                QRCodeGenerator qrGen = new QRCodeGenerator();
                QRCodeData qrData = qrGen.CreateQrCode(codigoOTP, QRCodeGenerator.ECCLevel.Q);
                QRCode qr = new QRCode(qrData);
                Bitmap bmp = qr.GetGraphic(10);

                ms = new MemoryStream();
                bmp.Save(ms, ImageFormat.Png);
                ms.Position = 0;          // ← obligatorio antes de pasarlo al LinkedResource

                // 2. Construir recurso inline
                LinkedResource qrResource = new LinkedResource(ms, "image/png")
                {
                    ContentId = "QrCodeImageId",
                    TransferEncoding = TransferEncoding.Base64
                };

                string html = $@"
                <div style='font-family:sans-serif;text-align:center;
                            border:2px solid #9333ea;padding:20px;border-radius:20px;
                            background:#0f172a;color:#f1f5f9;'>
                    <h2 style='color:#a855f7;'>🔐 Verificación de Seguridad</h2>
                    <p style='font-size:15px;'>Tu código de acceso de un solo uso es:</p>
                    <p style='font-size:28px;font-weight:bold;letter-spacing:6px;
                              background:#1e293b;padding:12px 24px;border-radius:10px;
                              color:#a855f7;display:inline-block;'>{codigoOTP}</p>
                    <br/><br/>
                    <p style='font-size:13px;color:#94a3b8;'>
                        O escanea el QR con la cámara de tu celular:
                    </p>
                    <img src='cid:QrCodeImageId' width='200' style='border-radius:10px;'/>
                    <p style='font-size:11px;color:#64748b;margin-top:16px;'>
                        ⚠️ Este código expira en breve. No lo compartas con nadie.
                    </p>
                </div>";

                AlternateView vistaHtml = AlternateView.CreateAlternateViewFromString(
                    html, null, MediaTypeNames.Text.Html);
                vistaHtml.LinkedResources.Add(qrResource);

                // 3. Armar el mensaje
                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(CORREO_ORIGEN, "Portal Gamer - Seguridad"),
                    Subject = "🎮 Código de Acceso (2FA)",
                    IsBodyHtml = true
                };
                mail.To.Add(correoDestino);
                mail.AlternateViews.Add(vistaHtml);

                // 4. Enviar  — el stream DEBE estar abierto aquí
                using (SmtpClient smtp = CrearSmtp())
                    smtp.Send(mail);

                return true;
            }
            catch (Exception ex)
            {
                // Descomenta la siguiente línea para depurar en Output de VS:
                System.Diagnostics.Debug.WriteLine("ERROR Mail 2FA: " + ex.Message);
                return false;
            }
            finally
            {
                // Liberamos el stream DESPUÉS del Send
                ms?.Dispose();
            }
        }

        // ================================================================
        // MÉTODO B — Recuperación de contraseña  (sin QR)
        // ================================================================
        public bool envia_correo_recuperacion(string correoDestino, string claveTemporal)
        {
            try
            {
                string html = $@"
                <div style='font-family:sans-serif;border:2px dashed #9333ea;
                            padding:25px;border-radius:15px;background:#0f172a;color:#f1f5f9;'>
                    <h2 style='color:#ef4444;'>🆘 Recuperación de Cuenta</h2>
                    <p>Has solicitado recuperar tu acceso al <strong>Portal Gamer</strong>.</p>
                    <p style='background:#1e293b;color:#fff;padding:15px;font-size:26px;
                              text-align:center;letter-spacing:6px;border-radius:10px;'>
                        <strong>{claveTemporal}</strong>
                    </p>
                    <p style='color:#94a3b8;font-size:12px;margin-top:16px;'>
                        ⚠️ <strong>IMPORTANTE:</strong> Clave temporal de un solo uso.<br/>
                        Ingrésala en la pantalla de recuperación para establecer tu nueva contraseña.
                        No la compartas con nadie.
                    </p>
                </div>";

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(CORREO_ORIGEN, "Portal Gamer - Soporte"),
                    Subject = "Tu Clave Temporal de Acceso",
                    IsBodyHtml = true,
                    Body = html
                };
                mail.To.Add(correoDestino);

                using (SmtpClient smtp = CrearSmtp())
                    smtp.Send(mail);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ERROR Mail Recuperacion: " + ex.Message);
                return false;
            }
        }
    }
}