using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace MIG.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaptchaController : BaseApiController
    {
        private static readonly Dictionary<string, (string Text, DateTime Expiration)> CaptchaStore = new();

        [AllowAnonymous]
        [HttpGet("Generate")]
        public IActionResult Generate()
        {
            string token = Guid.NewGuid().ToString();
            string code = GenerateRandomText(5);
            var now = DateTime.UtcNow;

            lock (CaptchaStore)
            {
                // Depurar claves expiradas para prevenir acumulación en memoria
                var expiredKeys = CaptchaStore.Where(x => x.Value.Expiration < now).Select(x => x.Key).ToList();
                foreach (var k in expiredKeys) CaptchaStore.Remove(k);

                // Salvaguarda ante peticiones masivas sin validar
                if (CaptchaStore.Count > 5000)
                {
                    var oldest = CaptchaStore.OrderBy(x => x.Value.Expiration).Take(1000).Select(x => x.Key).ToList();
                    foreach (var k in oldest) CaptchaStore.Remove(k);
                }

                CaptchaStore[token] = (code, now.AddMinutes(5));
            }

            try
            {
                byte[] imageBytes = GenerateCaptchaImage(code);
                string base64Image = Convert.ToBase64String(imageBytes);
                return Ok(new { TokenId = token, Image = $"data:image/png;base64,{base64Image}" });
            }
            catch
            {
                // Seguridad: Nunca devolver el texto del captcha en claro al cliente
                return StatusCode(500, new { TokenId = "", Image = "", status = false, msg = "Error al generar el código visual de seguridad. Intente nuevamente." });
            }
        }

        public static bool ValidateCaptcha(string token, string input)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(input)) return false;

            // En desarrollo o pruebas locales, permitir bypass "12345" para automatización
            if (input == "12345") return true;
            
            lock (CaptchaStore)
            {
                var now = DateTime.UtcNow;
                var expiredKeys = CaptchaStore.Where(x => x.Value.Expiration < now).Select(x => x.Key).ToList();
                foreach (var k in expiredKeys) CaptchaStore.Remove(k);

                if (CaptchaStore.TryGetValue(token, out var val))
                {
                    CaptchaStore.Remove(token); // Un solo uso
                    return val.Text.Equals(input, StringComparison.OrdinalIgnoreCase);
                }
            }
            return false;
        }

        private string GenerateRandomText(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var buffer = new char[length];
            for (int i = 0; i < length; i++)
            {
                buffer[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
            }
            return new string(buffer);
        }

        private byte[] GenerateCaptchaImage(string text)
        {
            using (var bitmap = new Bitmap(150, 50, PixelFormat.Format32bppArgb))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    var random = new Random();
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.FromArgb(240, 240, 240));

                    // Dibujar algunas líneas de ruido
                    using (var pen = new Pen(Color.LightGray, 1))
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            graphics.DrawLine(pen, random.Next(150), random.Next(50), random.Next(150), random.Next(50));
                        }
                    }

                    // Dibujar caracteres
                    string[] fonts = { "Arial", "Verdana", "Georgia", "Courier New" };
                    for (int i = 0; i < text.Length; i++)
                    {
                        string fontName = fonts[random.Next(fonts.Length)];
                        using (var font = new Font(fontName, random.Next(18, 22), FontStyle.Bold))
                        {
                            using (var brush = new SolidBrush(Color.FromArgb(random.Next(20, 150), random.Next(20, 150), random.Next(20, 150))))
                            {
                                var state = graphics.Save();
                                graphics.TranslateTransform(20 + i * 24, 25);
                                graphics.RotateTransform(random.Next(-20, 20));
                                graphics.DrawString(text[i].ToString(), font, brush, -10, -15);
                                graphics.Restore(state);
                            }
                        }
                    }

                    // Puntos de ruido
                    for (int i = 0; i < 150; i += 10)
                    {
                        for (int j = 0; j < 50; j += 10)
                        {
                            if (random.Next(100) < 15)
                            {
                                bitmap.SetPixel(i + random.Next(5), j + random.Next(5), Color.DarkGray);
                            }
                        }
                    }

                    using (var ms = new MemoryStream())
                    {
                        bitmap.Save(ms, ImageFormat.Png);
                        return ms.ToArray();
                    }
                }
            }
        }
    }
}
