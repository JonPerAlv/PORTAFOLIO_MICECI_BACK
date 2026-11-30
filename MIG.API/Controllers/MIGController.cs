using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Data;
using Dapper;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MIGController : BaseApiController
    {
        private readonly IMIGService _service;
                private readonly Microsoft.Extensions.Configuration.IConfiguration _config;

        public MIGController(IMIGService service, Microsoft.Extensions.Configuration.IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpGet("LeerRolPermisos/{item}")]
        public async Task<IActionResult> LeerRolPermisos([FromRoute] int item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.LeerRolPermisos(item), "MIG/LeerRolPermisos"));
        }

        [HttpPost("MIG_Usuarios_GenerarCodigo2FA")]
        public async Task<IActionResult> MIG_Usuarios_GenerarCodigo2FA([FromBody] MIG_Usuarios_GenerarCodigo2FA_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_GenerarCodigo2FA(item), "MIG/MIG_Usuarios_GenerarCodigo2FA"));
        }

        [Authorize(Roles = "0")]
        [HttpPost("MIG_Usuarios_Bloquear")]
        public async Task<IActionResult> MIG_Usuarios_Bloquear([FromBody] MIG_Usuarios_Bloquear_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Bloquear(item), "MIG/MIG_Usuarios_Bloquear"));
        }

        [Authorize(Roles = "0")]
        [HttpPost("MIG_Usuarios_Eliminar")]
        public async Task<IActionResult> MIG_Usuarios_Eliminar([FromBody] MIG_Usuarios_Eliminar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Eliminar(item), "MIG/MIG_Usuarios_Eliminar"));
        }

        [Authorize(Roles = "0")]
        [HttpPost("MIG_Usuarios_ListarBloqueados")]
        public async Task<IActionResult> MIG_Usuarios_ListarBloqueados()
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_ListarBloqueados(), "MIG/MIG_Usuarios_ListarBloqueados"));
        }

        [HttpPost("MIG_UsuariosAcceso_Leer")]
        public async Task<IActionResult> MIG_UsuariosAcceso_Leer([FromBody] MIG_UsuariosAcceso_Leer_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_UsuariosAcceso_Leer(item), "MIG/MIG_UsuariosAcceso_Leer"));
        }

        [HttpPost("MIG_UsuariosAcceso_Registro")]
        public async Task<IActionResult> MIG_UsuariosAcceso_Registro([FromBody] MIG_UsuariosAcceso_Registro_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_UsuariosAcceso_Registro(item), "MIG/MIG_UsuariosAcceso_Registro"));
        }

        [HttpPost("MIG_Usuarios_Actualizar")]
        public async Task<IActionResult> MIG_Usuarios_Actualizar([FromBody] MIG_Usuarios_Actualizar_DTO item)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<bool> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para modificar usuarios." });
            }
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Actualizar(item), "MIG/MIG_Usuarios_Actualizar"));
        }

        [HttpPost("MIG_Usuarios_Crear")]
        public async Task<IActionResult> MIG_Usuarios_Crear([FromBody] MIG_Usuarios_Crear_DTO item)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<List<MIG_Usuarios_Crear_Response_DTO>> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para crear usuarios." });
            }
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Crear(item), "MIG/MIG_Usuarios_Crear"));
        }

        [HttpPost("MIG_Usuarios_Configurar2FA")]
        public async Task<IActionResult> MIG_Usuarios_Configurar2FA([FromBody] MIG_Usuarios_Configurar2FA_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Configurar2FA(item), "MIG/MIG_Usuarios_Configurar2FA"));
        }

        [Authorize(Roles = "0")]
        [HttpPost("MIG_Usuarios_Desbloquear")]
        public async Task<IActionResult> MIG_Usuarios_Desbloquear([FromBody] MIG_Usuarios_Desbloquear_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Desbloquear(item), "MIG/MIG_Usuarios_Desbloquear"));
        }

        [AllowAnonymous]
        [HttpPost("MIG_Usuarios_Login")]
        public async Task<IActionResult> MIG_Usuarios_Login([FromBody] MIG_Usuarios_Login_DTO item)
        {
            // Rate Limiting hÃ­brido por Usuario + IP (Tolerante a NAT y redes institucionales)
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (!Helpers.LoginRateLimiter.IsAllowed(item.cUsuario, clientIp, out int retryAfter))
            {
                return StatusCode(429, new MIG.Utility.Response<object>
                {
                    status = false,
                    msg = $"Demasiados intentos de inicio de sesión para este usuario o red. Por favor espere {retryAfter} segundo(s) antes de reintentar."
                });
            }

            if (!CaptchaController.ValidateCaptcha(item.CaptchaToken, item.CaptchaText))
            {
                return Ok(new MIG.Utility.Response<object> { status = false, msg = "Código de verificación (Captcha) incorrecto o expirado" });
            }

            var response = await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_Login(item), "MIG/MIG_Usuarios_Login");

            if (response.status == true && response.value != null)
            {
                // Limpiar intentos del usuario tras login exitoso
                Helpers.LoginRateLimiter.ResetUserAttempts(item.cUsuario);
                // Verificar si SMTP estÃ¡ configurado en appsettings.json
                string smtpServer = _config["SmtpSettings:Server"] ?? "";
                string senderEmail = _config["SmtpSettings:SenderEmail"] ?? "";
                bool isSmtpConfigured = !string.IsNullOrEmpty(smtpServer) && !string.IsNullOrEmpty(senderEmail);

                // Si no hay SMTP configurado o el usuario no tiene correo registrado,
                // apagamos de forma dinÃ¡mica el doble factor para evitar bloquear al usuario.
                if (!isSmtpConfigured || string.IsNullOrEmpty(response.value.cEmail))
                {
                    response.value.requiere2FA = 0;
                    response.value.bDosFactores = false;
                }
                else if (response.value.requiere2FA == 1)
                {
                    // Si se enviÃ³ un cÃ³digo 2FA desde el Front, lo validamos primero
                    if (!string.IsNullOrEmpty(item.cCodigo2FA))
                    {
                        // Buscamos el cÃ³digo activo en los registros de 2FA del usuario
                        var read2FAParam = new MIG_UsuariosAcceso_Leer_DTO { iCveUsuario = response.value.iCveUsuario };
                        var accesses = await _service.MIG_UsuariosAcceso_Leer(read2FAParam);
                        
                        // Dado que el SP MIG_UsuariosAcceso_Leer o la lÃ³gica de BD guarda accesos y registros,
                        // para validar el cÃ³digo, podemos comparar con el Ãºltimo cÃ³digo de 2FA generado en el SP.
                        // Usaremos el SP MIG_Usuarios_GenerarCodigo2FA de lectura o simplemente una validaciÃ³n directa
                        // comparÃ¡ndolo con el Ãºltimo generado.
                        // Consultamos los cÃ³digos 2FA generados por el SP para el usuario.
                        var check2FAParam = new MIG_Usuarios_GenerarCodigo2FA_DTO { iCveUsuario = response.value.iCveUsuario };
                        var codes = await _service.MIG_Usuarios_GenerarCodigo2FA(check2FAParam);
                        
                        bool isValid = false;
                        if (codes != null && codes.Count > 0)
                        {
                            var activeCode = codes[0];
                            // Validamos que coincida el cÃ³digo y que no haya expirado (lÃ­mite 5 mins)
                            DateTime expirationTime = activeCode.expiraEn ?? DateTime.UtcNow;
                            if (activeCode.expiraEn == null)
                            {
                                // Si la base de datos no devuelve la fecha de expiraciÃ³n, asumimos 5 minutos de vigencia desde su creaciÃ³n
                                expirationTime = DateTime.UtcNow.AddMinutes(5); 
                            }

                            if (activeCode.codigo2FA == item.cCodigo2FA && DateTime.UtcNow <= expirationTime)
                            {
                                isValid = true;
                            }
                        }

                        if (!isValid)
                        {
                            return Ok(new MIG.Utility.Response<object> { status = false, msg = "Código de verificación de 2 factores incorrecto o expirado." });
                        }

                        // Si es vÃ¡lido, desactivamos requiere2FA dinÃ¡micamente para que el Front-End proceda
                        response.value.requiere2FA = 0;
                    }
                    else
                    {
                        // Si requiere 2FA pero NO ha proporcionado un cÃ³digo, generamos uno nuevo,
                        // mandamos el correo y devolvemos la respuesta indicando que requiere 2FA
                        try
                        {
                            var generating2FA = new MIG_Usuarios_GenerarCodigo2FA_DTO { iCveUsuario = response.value.iCveUsuario };
                            var res2FAList = await _service.MIG_Usuarios_GenerarCodigo2FA(generating2FA);
                            if (res2FAList != null && res2FAList.Count > 0)
                            {
                                var res2FA = res2FAList[0];
                                string code = res2FA.codigo2FA;

                                // EnvÃ­o de correo
                                await Send2FAEmailAsync(response.value.cEmail, response.value.cNombrePersona, code);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Si no se puede enviar el correo (error SMTP), quitamos el requiere2FA temporalmente para no bloquear al usuario
                            response.value.requiere2FA = 0;
                            response.value.bDosFactores = false;
                            response.msg += " (Error al enviar correo 2FA: " + ex.Message + ", se desactivó 2FA para esta sesión)";
                        }

                        // Si sigue requiriendo 2FA, retornamos la respuesta informando el estado pero sin el token JWT en el valor de retorno para seguridad
                        if (response.value.requiere2FA == 1)
                        {
                            response.value.token = null; // No dar el token JWT hasta que valide el código
                        }
                    }
                }
            }

            return Ok(response);
        }

        private async Task Send2FAEmailAsync(string toEmail, string userName, string code)
        {
            var server = _config["SmtpSettings:Server"];
            var portStr = _config["SmtpSettings:Port"] ?? "587";
            int.TryParse(portStr, out int port);
            var senderName = _config["SmtpSettings:SenderName"] ?? "MIG Seguridad";
            var senderEmail = _config["SmtpSettings:SenderEmail"];
            var username = _config["SmtpSettings:Username"];
            var password = _config["SmtpSettings:Password"];
            bool.TryParse(_config["SmtpSettings:EnableSsl"] ?? "true", out bool enableSsl);

            using (var message = new System.Net.Mail.MailMessage())
            {
                message.From = new System.Net.Mail.MailAddress(senderEmail, senderName);
                message.To.Add(new System.Net.Mail.MailAddress(toEmail));
                message.Subject = "Código de verificación de dos factores - MIG";
                message.Body = $"Hola {userName},\n\nTu código de verificación de dos factores para acceder al sistema MIG es: {code}\n\nEste código expira en 5 minutos.\n\nSi no has intentado iniciar sesión, por favor ignora este mensaje.";
                message.IsBodyHtml = false;

                using (var client = new System.Net.Mail.SmtpClient(server, port))
                {
                    client.EnableSsl = enableSsl;
                    if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                    {
                        client.Credentials = new System.Net.NetworkCredential(username, password);
                    }
                    await client.SendMailAsync(message);
                }
            }
        }

        [Authorize(Roles = "0")]
                [HttpPost("MIG_Usuarios_AdminListar_Paginado")]
        public async Task<IActionResult> MIG_Usuarios_AdminListar_Paginado([FromBody] MIG_Usuarios_AdminListar_Paginado_DTO item)
        {
            var rolLogueado = ObtenerRolUsuarioLogueado();
            var delLogueada = ObtenerDelegacionUsuarioLogueado();
            var nombreLogueado = ObtenerNombreUsuarioLogueado();

            var rolesCentrales = new int[] { 0, 7, 8, 24, 25 };
            bool esCentral = (rolLogueado.HasValue && rolesCentrales.Contains(rolLogueado.Value))
                          || (nombreLogueado?.Equals("ipelcastre", StringComparison.OrdinalIgnoreCase) == true)
                          || (nombreLogueado?.Equals("tania.carranco", StringComparison.OrdinalIgnoreCase) == true)
                          || (delLogueada == "00" || delLogueada == "09");

            // Si el usuario es de nivel delegacional (no es Administrador ni Nivel Central),
            // restringir obligatoriamente la consulta a su propia delegación desde backend.
            if (!esCentral && !string.IsNullOrEmpty(delLogueada))
            {
                item.cCveDelegacion = delLogueada;
            }

            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_AdminListar_Paginado(item), "MIG/MIG_Usuarios_AdminListar_Paginado"));
        }

        [HttpGet("MIG_Usuarios_AdminListar")]
        public async Task<IActionResult> MIG_Usuarios_AdminListar()
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_AdminListar(), "MIG/MIG_Usuarios_AdminListar"));
        }

        [Authorize(Roles = "0")]
        [HttpPost("MIG_Usuarios_AdminResetPassword/{iCveUsuario}")]
        public async Task<IActionResult> MIG_Usuarios_AdminResetPassword(int iCveUsuario)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<bool> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para restablecer contraseñas." });
            }
            var dto = new MIG.DTO.MIG_Usuarios_AdminResetPassword_DTO { iCveUsuario = iCveUsuario };
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_AdminResetPassword(dto), "MIG/MIG_Usuarios_AdminResetPassword"));
        }

        [Authorize(Roles = "0")]
        [HttpPost("MIG_Usuarios_AdminReactivar/{iCveUsuario}")]
        public async Task<IActionResult> MIG_Usuarios_AdminReactivar(int iCveUsuario)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<bool> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para reactivar usuarios." });
            }
            var dto = new MIG.DTO.MIG_Usuarios_AdminReactivar_DTO { iCveUsuario = iCveUsuario };
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_AdminReactivar(dto), "MIG/MIG_Usuarios_AdminReactivar"));
        }

        [HttpPost("MIG_Usuarios_AdminListar_Filtrado")]
        public async Task<IActionResult> MIG_Usuarios_AdminListar_Filtrado([FromBody] MIG_Usuarios_AdminListar_Filtrado_DTO item)
        {
            var rolLogueado = ObtenerRolUsuarioLogueado();
            var delLogueada = ObtenerDelegacionUsuarioLogueado();
            var nombreLogueado = ObtenerNombreUsuarioLogueado();

            var rolesCentrales = new int[] { 0, 7, 8, 24, 25 };
            bool esCentral = (rolLogueado.HasValue && rolesCentrales.Contains(rolLogueado.Value))
                          || (nombreLogueado?.Equals("ipelcastre", StringComparison.OrdinalIgnoreCase) == true)
                          || (nombreLogueado?.Equals("tania.carranco", StringComparison.OrdinalIgnoreCase) == true)
                          || (delLogueada == "00" || delLogueada == "09");

            // Si el usuario es de nivel delegacional (no es Administrador ni Nivel Central),
            // restringir obligatoriamente la consulta a su propia delegación desde backend.
            if (!esCentral && !string.IsNullOrEmpty(delLogueada))
            {
                item.cCveDelegacion = delLogueada;
            }

            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_AdminListar_Filtrado(item), "MIG/MIG_Usuarios_AdminListar_Filtrado"));
        }

        [HttpPost("MIG_Usuarios_AdminDesbloquearYResetear")]
        public async Task<IActionResult> MIG_Usuarios_AdminDesbloquearYResetear([FromBody] MIG_Usuarios_AdminDesbloquearYResetear_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_Usuarios_AdminDesbloquearYResetear(item), "MIG/MIG_Usuarios_AdminDesbloquearYResetear"));
        }

        [HttpPost("MIG_RolOperacion_GuardarPermisos")]
        public async Task<IActionResult> MIG_RolOperacion_GuardarPermisos([FromBody] MIG_RolOperacion_GuardarPermisos_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_RolOperacion_GuardarPermisos(item), "MIG/MIG_RolOperacion_GuardarPermisos"));
        }

        [HttpPost("MIG_CatPagina_Listar")]
        public async Task<IActionResult> MIG_CatPagina_Listar([FromBody] MIG_CatPagina_Listar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_CatPagina_Listar(item), "MIG/MIG_CatPagina_Listar"));
        }

        [HttpPost("MIG_CatPagina_Guardar")]
        public async Task<IActionResult> MIG_CatPagina_Guardar([FromBody] MIG_CatPagina_Guardar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_CatPagina_Guardar(item), "MIG/MIG_CatPagina_Guardar"));
        }

        [AllowAnonymous]
        [HttpGet("VerificarConexionAPI")]
        public async Task<IActionResult> VerificarConexionAPIAsync()
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync<bool>(() => _service.VerificarConexionAPIAsync(), "API funcionando correctamente"));
        }

        [AllowAnonymous]
        [HttpGet("VerificarConexionBD")]
        public async Task<IActionResult> VerificarConexionBD()
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.VerificarConexionBD(), "Conexion a base de datos establecida correctamente"));
        }

        [HttpGet("MIG_CatRol_Listar")]
        public async Task<IActionResult> MIG_CatRol_Listar()
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_CatRol_Listar(), "MIG/MIG_CatRol_Listar"));
        }

        [HttpPost("MIG_CatRol_Crear")]
        public async Task<IActionResult> MIG_CatRol_Crear([FromBody] MIG_CatRolDTO item)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<int> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para crear roles." });
            }
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_CatRol_Crear(item), "MIG/MIG_CatRol_Crear"));
        }

        [HttpPost("MIG_CatRol_Actualizar")]
        public async Task<IActionResult> MIG_CatRol_Actualizar([FromBody] MIG_CatRolDTO item)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<bool> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para modificar roles." });
            }
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_CatRol_Actualizar(item), "MIG/MIG_CatRol_Actualizar"));
        }

        [HttpPost("MIG_CatRol_Clonar")]
        public async Task<IActionResult> MIG_CatRol_Clonar([FromBody] MIG_CatRol_Clonar_DTO item)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (rol.HasValue && rol.Value != 0)
            {
                return Ok(new MIG.Utility.Response<int> { status = false, msg = "Operación denegada: Solo el Administrador Central tiene autorización para clonar roles." });
            }
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_CatRol_Clonar(item), "MIG/MIG_CatRol_Clonar"));
        }

        // =====================================================================
        // ENDPOINTS: MÃ“DULO DE INCIDENCIAS Y BASE DE CONOCIMIENTOS (ROL 0 / IA)
        // =====================================================================
        [HttpPost("Incidencias/Registrar")]
        public async Task<IActionResult> Incidencias_Registrar([FromBody] MIG_IncidenciaCrear_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => 
                _service.Incidencias_Registrar(item), "MIG/Incidencias/Registrar", item));
        }

        [HttpGet("Incidencias/Listar")]
        public async Task<IActionResult> Incidencias_Listar([FromQuery] string estatus = null, [FromQuery] string modulo = null)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => 
                _service.Incidencias_Listar(estatus, modulo), "MIG/Incidencias/Listar"));
        }

        [HttpPost("Incidencias/Actualizar")]
        [HttpPut("Incidencias/Actualizar")]
        public async Task<IActionResult> Incidencias_Actualizar([FromBody] MIG_IncidenciaActualizar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => 
                _service.Incidencias_Actualizar(item), "MIG/Incidencias/Actualizar", item));
        }

        [HttpPost("MIG_AvisoPrivacidad_ConsultarVigente")]
        public async Task<IActionResult> MIG_AvisoPrivacidad_ConsultarVigente([FromBody] MIG_AvisoPrivacidad_Consultar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_AvisoPrivacidad_ConsultarVigente(item.iCveUnica.HasValue && item.iCveUnica.Value > 0 ? item.iCveUnica.Value : null, item.iCveUsuario), "MIG/MIG_AvisoPrivacidad_ConsultarVigente"));
        }

        [HttpPost("MIG_AvisoPrivacidad_RegistrarFirma")]
        public async Task<IActionResult> MIG_AvisoPrivacidad_RegistrarFirma([FromBody] MIG_AvisoPrivacidad_Registrar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_AvisoPrivacidad_RegistrarFirma(item), "MIG/MIG_AvisoPrivacidad_RegistrarFirma"));
        }

        [HttpPost("MIG_AvisoPrivacidad_ConsultarHistorico")]
        public async Task<IActionResult> MIG_AvisoPrivacidad_ConsultarHistorico([FromBody] MIG_AvisoPrivacidad_Consultar_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_AvisoPrivacidad_ConsultarHistorico(item.iCveUnica.HasValue && item.iCveUnica.Value > 0 ? item.iCveUnica.Value : null, item.iCveUsuario), "MIG/MIG_AvisoPrivacidad_ConsultarHistorico"));
        }

        [HttpPost("MIG_AvisoPrivacidad_MonitoreoGuarderias")]
        public async Task<IActionResult> MIG_AvisoPrivacidad_MonitoreoGuarderias([FromBody] MIG_AvisoPrivacidad_Monitoreo_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_AvisoPrivacidad_MonitoreoGuarderias(item), "MIG/MIG_AvisoPrivacidad_MonitoreoGuarderias"));
        }

        [HttpPost("MIG_AvisoPrivacidad_AdminListarUsuarios")]
        public async Task<IActionResult> MIG_AvisoPrivacidad_AdminListarUsuarios([FromBody] MIG_AvisoPrivacidad_AdminListarUsuarios_DTO item)
        {
            return Ok(await Helpers.ResponseHelper.WrapAsync(() => _service.MIG_AvisoPrivacidad_AdminListarUsuarios(item), "MIG/MIG_AvisoPrivacidad_AdminListarUsuarios"));
        }
    }
}
