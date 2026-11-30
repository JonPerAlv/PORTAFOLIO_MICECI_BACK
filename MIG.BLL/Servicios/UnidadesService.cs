using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutoMapper;
using Dapper;
using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Model;
using MIG.Utility;

namespace MIG.BLL.Servicios
{
    public class UnidadesService : IUnidadesService
    {
        private readonly IMapper _mapper;
        private readonly IGenericRepository<CatSalas> _repoCatSalas;
        private readonly IDbConnection _dbConnection;
        private readonly ICacheService _cache;

        public UnidadesService(IMapper mapper,
            IGenericRepository<CatSalas> repoCatSalas,
            IDbConnection dbConnection,
            ICacheService cache)
        {
            _mapper = mapper;
            _repoCatSalas = repoCatSalas;
            _dbConnection = dbConnection;
            _cache = cache;
        }

        public async Task<List<CatSalasDTO>> Unidades_LeerSalas()
        {
            try
            {
                var result = await _dbConnection.QueryAsync<CatSalasDTO>(
                    "CatSalas_Listar",
                    commandType: CommandType.StoredProcedure);
                return result.AsList();
            }
            catch { throw; }
        }

        public async Task<List<CatSalasDTO>> Unidades_LeerSalasOperacion()
        {
            try
            {
                var result = await _dbConnection.QueryAsync<CatSalasDTO>(
                    "CatSalas_ListarActivas",
                    commandType: CommandType.StoredProcedure);
                return result.AsList();
            }
            catch { throw; }
        }

        public async Task<GuarderiaDomicilioTelefonoDTO> LeerDatosGuarderiaDomicilioTelefono(int iCveUnica)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);

                var result = await _dbConnection.QueryFirstOrDefaultAsync<GuarderiaDomicilioTelefonoDTO>(
                    "SIMS_LeerDatosGuarderiaDomicilioTelefono",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new GuarderiaDomicilioTelefonoDTO();
            }
            catch { throw; }
        }

        public async Task<List<object>> ListaDelegaciones()
        {
            return await _cache.GetOrCreateAsync("CatDelegaciones_LeerActivas", async () =>
            {
                var result = await _dbConnection.QueryAsync(
                    "CatDelegaciones_LeerActivas",
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }, TimeSpan.FromHours(4));
        }

        public async Task<List<object>> ListaLocalidades(string cCveDelegacion)
        {
            string cacheKey = $"CatLocalidades_{cCveDelegacion ?? "ALL"}";
            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveDelegacion", cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                var result = await _dbConnection.QueryAsync(
                    "CatLocalidades_LeerPorDelegacion",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }, TimeSpan.FromHours(4));
        }

        public async Task<List<object>> ListaEsquemas()
        {
            return await _cache.GetOrCreateAsync("CatEsquema_LeerActivos", async () =>
            {
                var result = await _dbConnection.QueryAsync(
                    "CatEsquema_LeerActivos",
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }, TimeSpan.FromHours(4));
        }

        public async Task<List<object>> LeerUnidadesDomicilio(string? cCveDelegacion, bool incluirInactivas = false)
        {
            string cacheKey = $"Unidades_Domicilio_{cCveDelegacion ?? "ALL"}_{(incluirInactivas ? "ALLEST" : "ACT")}";
            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveDelegacion", string.IsNullOrEmpty(cCveDelegacion) ? null : cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@bIncluirInactivas", incluirInactivas, DbType.Boolean, ParameterDirection.Input);
                var result = await _dbConnection.QueryAsync(
                    "VW_Unidades_LeerUnidadesDomicilio",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }, TimeSpan.FromMinutes(30));
        }

        public async Task<List<Unidades_Admin_Listar_Filtrado_Response_DTO>> Unidades_Admin_Listar_Filtrado(Unidades_Admin_Listar_Filtrado_DTO item)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.AnsiString, ParameterDirection.Input, 1);
                parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.AnsiString, ParameterDirection.Input, 10);
                parameters.Add("@cTextoBusqueda", item.cTextoBusqueda, DbType.AnsiString, ParameterDirection.Input, 200);

                var result = await _dbConnection.QueryAsync<Unidades_Admin_Listar_Filtrado_Response_DTO>(
                    "Unidades_Admin_Listar_Filtrado",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result.ToList();
            }
            catch { throw; }
        }

        public async Task<int> Unidades_Admin_Crear(Unidades_Admin_Crear_DTO item)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveLocalidad", item.cCveLocalidad ?? "01", DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveEsquema", item.cCveEsquema ?? "1", DbType.AnsiString, ParameterDirection.Input, 1);
                parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.AnsiString, ParameterDirection.Input, 4);
                parameters.Add("@cCveTurno", item.cCveTurno ?? "1", DbType.AnsiString, ParameterDirection.Input, 1);
                parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.AnsiString, ParameterDirection.Input, 500);
                parameters.Add("@cRazonSocial", item.cRazonSocial, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@iCveEstatusUnidad", item.iCveEstatusUnidad, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cCalle", item.cCalle, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@cNumeroExterior", item.cNumeroExterior, DbType.AnsiString, ParameterDirection.Input, 100);
                parameters.Add("@cColonia", item.cColonia, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@cCodigoPostal", item.cCodigoPostal, DbType.AnsiString, ParameterDirection.Input, 5);
                parameters.Add("@cNumeroTelefonico", item.cNumeroTelefonico, DbType.AnsiString, ParameterDirection.Input, 15);
                parameters.Add("@fLatitud", item.fLatitud, DbType.Double, ParameterDirection.Input);
                parameters.Add("@fLongitud", item.fLongitud, DbType.Double, ParameterDirection.Input);
                parameters.Add("@cPREI", item.cPREI, DbType.String, ParameterDirection.Input, 12);

                var newId = await _dbConnection.QueryFirstOrDefaultAsync<int>(
                    "Unidades_Admin_Crear",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                _cache.RemoveByPrefix("Unidades_Domicilio_");
                return newId;
            }
            catch { throw; }
        }

        public async Task<bool> Unidades_Admin_Actualizar(Unidades_Admin_Actualizar_DTO item)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.AnsiString, ParameterDirection.Input, 1);
                parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.AnsiString, ParameterDirection.Input, 4);
                parameters.Add("@cCveTurno", item.cCveTurno, DbType.AnsiString, ParameterDirection.Input, 1);
                parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.AnsiString, ParameterDirection.Input, 500);
                parameters.Add("@cRazonSocial", item.cRazonSocial, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@iCveEstatusUnidad", item.iCveEstatusUnidad, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cCalle", item.cCalle, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@cNumeroExterior", item.cNumeroExterior, DbType.AnsiString, ParameterDirection.Input, 100);
                parameters.Add("@cColonia", item.cColonia, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@cCodigoPostal", item.cCodigoPostal, DbType.AnsiString, ParameterDirection.Input, 5);
                parameters.Add("@cNumeroTelefonico", item.cNumeroTelefonico, DbType.AnsiString, ParameterDirection.Input, 15);
                parameters.Add("@fLatitud", item.fLatitud, DbType.Double, ParameterDirection.Input);
                parameters.Add("@fLongitud", item.fLongitud, DbType.Double, ParameterDirection.Input);
                parameters.Add("@cPREI", item.cPREI, DbType.String, ParameterDirection.Input, 12);

                await _dbConnection.ExecuteAsync(
                    "Unidades_Admin_Actualizar",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                _cache.RemoveByPrefix("Unidades_Domicilio_");
                return true;
            }
            catch { throw; }
        }

        public async Task<bool> CatDelegaciones_Admin_Guardar(CatDelegaciones_Admin_Guardar_DTO item)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cDescDelegacion", item.cDescDelegacion, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
                parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa, DbType.Int32, ParameterDirection.Input);

                await _dbConnection.ExecuteAsync(
                    "CatDelegaciones_Admin_Guardar",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                _cache.Remove("CatDelegaciones_LeerActivas");
                return true;
            }
            catch { throw; }
        }

        public async Task<bool> CatLocalidades_Admin_Guardar(CatLocalidades_Admin_Guardar_DTO item)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.AnsiString, ParameterDirection.Input, 2);
                parameters.Add("@cDescLocalidad", item.cDescLocalidad, DbType.AnsiString, ParameterDirection.Input, 200);
                parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);

                await _dbConnection.ExecuteAsync(
                    "CatLocalidades_Admin_Guardar",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                _cache.RemoveByPrefix("CatLocalidades_");
                return true;
            }
            catch { throw; }
        }

        public async Task<bool> CatEsquema_Admin_Guardar(CatEsquema_Admin_Guardar_DTO item)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.AnsiString, ParameterDirection.Input, 1);
                parameters.Add("@cEsquema", item.cEsquema, DbType.AnsiString, ParameterDirection.Input, 250);
                parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);

                await _dbConnection.ExecuteAsync(
                    "CatEsquema_Admin_Guardar",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                _cache.Remove("CatEsquema_LeerActivos");
                return true;
            }
            catch { throw; }
        }

        public async Task<UnidadConciliacionRespuestaDTO> ValidarCargaMasiva(List<UnidadExcelItemDTO> items)
        {
            var respuesta = new UnidadConciliacionRespuestaDTO
            {
                TotalLeidos = items?.Count ?? 0
            };

            if (items == null || items.Count == 0)
                return respuesta;

            if (_dbConnection.State != ConnectionState.Open)
                _dbConnection.Open();

            // 1. Cargar catálogos de referencia
            var delList = (await _dbConnection.QueryAsync<string>("SELECT RTRIM(cCveDelegacion) FROM CatDelegaciones")).Select(x => x.Trim().PadLeft(2, '0')).ToHashSet(StringComparer.OrdinalIgnoreCase);
            
            var locRaw = await _dbConnection.QueryAsync<(string cCveDelegacion, string cCveLocalidad)>("SELECT RTRIM(cCveDelegacion), RTRIM(cCveLocalidad) FROM CatLocalidades");
            var locSet = locRaw.Select(x => $"{x.cCveDelegacion.Trim().PadLeft(2, '0')}_{x.cCveLocalidad.Trim().PadLeft(2, '0')}").ToHashSet(StringComparer.OrdinalIgnoreCase);

            var esqList = (await _dbConnection.QueryAsync<string>("SELECT RTRIM(cCveEsquema) FROM CatEsquema")).Select(x => x.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var entidadesSet = (await _dbConnection.QueryAsync<int>("SELECT iCveEntidadFederativa FROM CatEntidadFederativa")).ToHashSet();

            var estatusDict = (await _dbConnection.QueryAsync<(int iCveEstatusUnidad, string cDescEstatusUnidad)>("SELECT iCveEstatusUnidad, cDescEstatusUnidad FROM CatEstatusUnidad"))
                .ToDictionary(x => x.iCveEstatusUnidad, x => x.cDescEstatusUnidad);

            var usuariosExistentes = (await _dbConnection.QueryAsync<(string cUsuario, bool bActivo)>("SELECT RTRIM(cUsuario) AS cUsuario, bActivo FROM MIG_Usuarios"))
                .GroupBy(x => x.cUsuario.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().bActivo, StringComparer.OrdinalIgnoreCase);

            int rolGuarderia = await _dbConnection.QueryFirstOrDefaultAsync<int>(
                "SELECT TOP 1 iCveRol FROM MIG_CatRol WHERE bActivo = 1 AND (cDescRol LIKE '%Guarder%' OR cDescRol LIKE '%Directora%') ORDER BY iCveRol ASC");
            if (rolGuarderia <= 0) rolGuarderia = 1;

            // 2. Cargar todas las unidades actuales con su domicilio activo
            string sqlUnidades = @"
                SELECT 
                    u.iCveUnica,
                    RTRIM(u.cCveDelegacion) AS cCveDelegacion,
                    RTRIM(u.cCveLocalidad) AS cCveLocalidad,
                    RTRIM(u.cCveEsquema) AS cCveEsquema,
                    RTRIM(u.cCveNumeroUnidad) AS cCveNumeroUnidad,
                    RTRIM(u.cCveTurno) AS cCveTurno,
                    u.cNombreGuarderia,
                    u.cRazonSocial,
                    RTRIM(u.cPREI) AS cPREI,
                    u.iCveEstatusUnidad,
                    u.dFechaInicioOperacion,
                    u.dFechaFinOperacion,
                    d.iCveRegistro,
                    d.cCalle,
                    d.cNumeroExterior,
                    d.cColonia,
                    d.cCodigoPostal,
                    d.cEntreCalle,
                    d.cYCalle,
                    d.cEsquina,
                    d.iCveEntidadFederativa,
                    d.iCveMunicipio,
                    d.fLatitud,
                    d.fLongitud,
                    d.cNumeroTelefonico
                FROM Unidades u
                LEFT JOIN UnidadDomicilio d ON u.iCveUnica = d.iCveUnica AND d.bActivo = 1";

            var unidadesExistentes = (await _dbConnection.QueryAsync(sqlUnidades)).ToList();

            var dictPorId = new Dictionary<int, dynamic>();
            var dictPorPREI = new Dictionary<string, dynamic>(StringComparer.OrdinalIgnoreCase);
            var dictPorClaveNatural = new Dictionary<string, dynamic>(StringComparer.OrdinalIgnoreCase);

            foreach (var u in unidadesExistentes)
            {
                int idUnica = (int)u.iCveUnica;
                dictPorId[idUnica] = u;

                string prei = (string)(u.cPREI ?? string.Empty);
                if (!string.IsNullOrWhiteSpace(prei) && !dictPorPREI.ContainsKey(prei))
                {
                    dictPorPREI[prei] = u;
                }

                string del = ((string)(u.cCveDelegacion ?? string.Empty)).Trim().PadLeft(2, '0');
                string loc = ((string)(u.cCveLocalidad ?? string.Empty)).Trim().PadLeft(2, '0');
                string esq = ((string)(u.cCveEsquema ?? string.Empty)).Trim();
                string num = ((string)(u.cCveNumeroUnidad ?? string.Empty)).Trim().PadLeft(4, '0');
                string claveNat = $"{del}_{loc}_{esq}_{num}";

                if (!dictPorClaveNatural.ContainsKey(claveNat))
                {
                    dictPorClaveNatural[claveNat] = u;
                }
            }

            static bool EsVacio(object? val)
            {
                if (val == null || val == DBNull.Value) return true;
                string s = val.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(s)) return true;
                if (s.Equals("SIN DATO", StringComparison.OrdinalIgnoreCase)) return true;
                if (s.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return true;
                if (s.Equals("0", StringComparison.OrdinalIgnoreCase)) return true;
                if (s.Equals("00000", StringComparison.OrdinalIgnoreCase)) return true;
                if (s.StartsWith("1900-01-01")) return true;
                return false;
            }

            static string Normalizar(string? s, int maxLen = 0)
            {
                if (string.IsNullOrWhiteSpace(s)) return string.Empty;
                string t = s.Trim();
                if (t.Equals("SIN DATO", StringComparison.OrdinalIgnoreCase) || t.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    return string.Empty;
                if (maxLen > 0 && t.Length > maxLen)
                    return t.Substring(0, maxLen).Trim();
                return t;
            }

            static string NormalizarTelefono(string? tel, string? lada)
            {
                if (string.IsNullOrWhiteSpace(tel)) return string.Empty;
                string clean = tel.Replace("SIN DATO", "", StringComparison.OrdinalIgnoreCase).Trim();
                clean = Regex.Replace(clean, @"[^\d]", "");
                if (string.IsNullOrEmpty(clean)) return string.Empty;
                if (!string.IsNullOrWhiteSpace(lada))
                {
                    string cleanLada = Regex.Replace(lada, @"[^\d]", "");
                    if (!clean.StartsWith(cleanLada) && (cleanLada + clean).Length <= 15)
                    {
                        clean = cleanLada + clean;
                    }
                }
                return clean.Length > 15 ? clean.Substring(clean.Length - 10) : clean;
            }

            static DateTime? ObtenerFechaValida(params string?[] candidates)
            {
                foreach (var c in candidates)
                {
                    if (!string.IsNullOrWhiteSpace(c) && DateTime.TryParse(c, out var dt))
                    {
                        if (dt.Year > 1900)
                            return dt;
                    }
                }
                return null; // NUNCA fecha actual
            }

            int usuariosNuevosDetectados = 0;

            foreach (var item in items)
            {
                string ooad = Normalizar(item.CveOOAD, 2).PadLeft(2, '0');
                string loc = Normalizar(item.CveLocalidad, 2).PadLeft(2, '0');
                string esq = Normalizar(item.CveEsquema, 1).ToUpper();
                string num = Normalizar(item.CveNumeroGuarderia, 4).PadLeft(4, '0');
                string prei = Normalizar(item.CvePREI, 12).ToUpper();
                string nombre = Normalizar(item.NombreGuarderia, 500);
                string razon = Normalizar(item.RazonSocial, 250);

                string usrSiag = Normalizar(item.UsuarioSIAG, 200);
                string pwdSiag = Normalizar(item.ContraseniaSIAG, 200);
                string nomDir = Normalizar(item.NombreDirectora, 60);
                string ap1Dir = Normalizar(item.PrimerApDirectora, 60);
                string ap2Dir = Normalizar(item.SegundoApDirectora, 60);
                string nomCompDir = Normalizar($"{nomDir} {ap1Dir} {ap2Dir}", 200);
                string emailDir = Normalizar(item.CorreoElectronicoDirectora, 200);
                if (string.IsNullOrWhiteSpace(emailDir)) emailDir = Normalizar(item.CorreoElectronico, 200);

                // 1. Validaciones de Catálogos (Resilientes)
                if (string.IsNullOrWhiteSpace(ooad) || ooad == "00")
                {
                    respuesta.ErroresCatalogos.Add(new UnidadErrorCatalogoDTO
                    {
                        Fila = item.Fila,
                        CveUnica = item.CveUnica?.ToString(),
                        CvePREI = item.CvePREI,
                        cCveDelegacion = item.CveOOAD,
                        cCveLocalidad = item.CveLocalidad,
                        cCveEsquema = item.CveEsquema,
                        cCveNumeroUnidad = item.CveNumeroGuarderia,
                        cNombreGuarderia = item.NombreGuarderia,
                        CatalogoFaltante = "CatDelegaciones",
                        MotivoError = "Clave de Delegación (OOAD) obligatoria vacía en el archivo."
                    });
                    continue;
                }

                if (!delList.Contains(ooad))
                {
                    respuesta.ErroresCatalogos.Add(new UnidadErrorCatalogoDTO
                    {
                        Fila = item.Fila,
                        CveUnica = item.CveUnica?.ToString(),
                        CvePREI = item.CvePREI,
                        cCveDelegacion = ooad,
                        cCveLocalidad = loc,
                        cCveEsquema = esq,
                        cCveNumeroUnidad = num,
                        cNombreGuarderia = item.NombreGuarderia,
                        CatalogoFaltante = "CatDelegaciones",
                        MotivoError = $"La Delegación (OOAD) '{ooad}' no existe en el catálogo CatDelegaciones de MIG."
                    });
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(loc) && !locSet.Contains($"{ooad}_{loc}"))
                {
                    respuesta.ErroresCatalogos.Add(new UnidadErrorCatalogoDTO
                    {
                        Fila = item.Fila,
                        CveUnica = item.CveUnica?.ToString(),
                        CvePREI = item.CvePREI,
                        cCveDelegacion = ooad,
                        cCveLocalidad = loc,
                        cCveEsquema = esq,
                        cCveNumeroUnidad = num,
                        cNombreGuarderia = item.NombreGuarderia,
                        CatalogoFaltante = "CatLocalidades",
                        MotivoError = $"La Localidad '{loc}' para la Delegación '{ooad}' no existe en el catálogo CatLocalidades de MIG."
                    });
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(esq) && !esqList.Contains(esq))
                {
                    respuesta.ErroresCatalogos.Add(new UnidadErrorCatalogoDTO
                    {
                        Fila = item.Fila,
                        CveUnica = item.CveUnica?.ToString(),
                        CvePREI = item.CvePREI,
                        cCveDelegacion = ooad,
                        cCveLocalidad = loc,
                        cCveEsquema = esq,
                        cCveNumeroUnidad = num,
                        cNombreGuarderia = item.NombreGuarderia,
                        CatalogoFaltante = "CatEsquema",
                        MotivoError = $"El Esquema '{esq}' no existe en el catálogo CatEsquema de MIG."
                    });
                    continue;
                }

                // Buscar coincidencia en MIG
                dynamic? coincidencia = null;

                if (item.CveUnica.HasValue && item.CveUnica.Value > 0 && dictPorId.TryGetValue(item.CveUnica.Value, out var matchId))
                {
                    coincidencia = matchId;
                }
                else if (!string.IsNullOrWhiteSpace(prei) && dictPorPREI.TryGetValue(prei, out var matchPrei))
                {
                    coincidencia = matchPrei;
                }
                else
                {
                    string claveNat = $"{ooad}_{loc}_{esq}_{num}";
                    if (dictPorClaveNatural.TryGetValue(claveNat, out var matchNat))
                    {
                        coincidencia = matchNat;
                    }
                }

                if (coincidencia == null)
                {
                    // === NUEVA ALTA ===
                    // iCveUnica NO es automático: debe venir en el Excel de CveUnica
                    if (!item.CveUnica.HasValue || item.CveUnica.Value <= 0)
                    {
                        respuesta.ErroresCatalogos.Add(new UnidadErrorCatalogoDTO
                        {
                            Fila = item.Fila,
                            CveUnica = item.CveUnica?.ToString(),
                            CvePREI = item.CvePREI,
                            cCveDelegacion = ooad,
                            cCveLocalidad = loc,
                            cCveEsquema = esq,
                            cCveNumeroUnidad = num,
                            cNombreGuarderia = item.NombreGuarderia,
                            CatalogoFaltante = "CveUnica Obligatoria",
                            MotivoError = "La Clave Única (CveUnica) es obligatoria para dar de alta y no viene especificada en el archivo."
                        });
                        continue;
                    }

                    // Validar campo obligatorio cNombreGuarderia para no dejar registro sin nombre
                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        respuesta.ErroresCatalogos.Add(new UnidadErrorCatalogoDTO
                        {
                            Fila = item.Fila,
                            CveUnica = item.CveUnica?.ToString(),
                            CvePREI = item.CvePREI,
                            cCveDelegacion = ooad,
                            cCveLocalidad = loc,
                            cCveEsquema = esq,
                            cCveNumeroUnidad = num,
                            cNombreGuarderia = "(Vacío)",
                            CatalogoFaltante = "Campo Obligatorio",
                            MotivoError = "El Nombre de la Guardería es obligatorio para registrar un alta y viene vacío en el archivo."
                        });
                        continue;
                    }

                    // NUNCA poner fecha actual: si no viene fecha válida, dejar NULL
                    DateTime? dtInicio = ObtenerFechaValida(item.InicioOperacion, item.FecMovOperaAPartirDe, item.FechaAlta);
                    DateTime? dtFin = ObtenerFechaValida(item.FechaBaja);

                    int? idEntidadValida = null;
                    if (item.CveEntidadFed.HasValue && entidadesSet.Contains(item.CveEntidadFed.Value))
                    {
                        idEntidadValida = item.CveEntidadFed.Value;
                    }

                    double? fLatValida = (item.Latitud.HasValue && item.Latitud.Value >= 14.0 && item.Latitud.Value <= 33.0) ? item.Latitud.Value : null;
                    double? fLngValida = (item.Longitud.HasValue && item.Longitud.Value >= -118.5 && item.Longitud.Value <= -86.0) ? item.Longitud.Value : null;

                    string telValido = NormalizarTelefono(item.Telefono, item.LADA);

                    int estatusAlta = item.CveEstatusGuarderia.HasValue && item.CveEstatusGuarderia.Value > 0 ? item.CveEstatusGuarderia.Value : 1;
                    UnidadUsuarioDTO? dtoUsuario = null;
                    if (!string.IsNullOrWhiteSpace(usrSiag))
                    {
                        bool existeEnBD = usuariosExistentes.TryGetValue(usrSiag, out bool bActivo);
                        bool estaActivo = existeEnBD && bActivo;
                        bool debeCrear = (estatusAlta == 1) && !estaActivo;

                        dtoUsuario = new UnidadUsuarioDTO
                        {
                            cUsuario = usrSiag,
                            cPassword = !string.IsNullOrWhiteSpace(pwdSiag) ? pwdSiag : usrSiag,
                            cNombrePersona = !string.IsNullOrWhiteSpace(nomCompDir) ? nomCompDir : $"DIRECTORA {nombre}",
                            cEmail = emailDir,
                            cCveDelegacion = ooad,
                            iCveRol = rolGuarderia,
                            Existe = existeEnBD,
                            Crear = debeCrear
                        };

                        if (debeCrear)
                        {
                            usuariosNuevosDetectados++;
                        }
                    }

                    respuesta.Altas.Add(new UnidadAltaDTO
                    {
                        Fila = item.Fila,
                        iCveUnica = item.CveUnica.Value,
                        CvePREI = prei,
                        cCveDelegacion = ooad,
                        cCveLocalidad = string.IsNullOrWhiteSpace(loc) ? "01" : loc,
                        cCveEsquema = string.IsNullOrWhiteSpace(esq) ? "1" : esq,
                        cCveNumeroUnidad = string.IsNullOrWhiteSpace(num) ? "0001" : num,
                        cCveTurno = string.IsNullOrWhiteSpace(item.CveTurno) ? "1" : Normalizar(item.CveTurno, 1),
                        cNombreGuarderia = nombre,
                        cRazonSocial = string.IsNullOrWhiteSpace(razon) ? nombre : razon,
                        iCveEstatusUnidad = estatusAlta,
                        dFechaInicioOperacion = dtInicio,
                        dFechaFinOperacion = dtFin,
                        cCalle = Normalizar(item.Calle, 250),
                        cNumeroExterior = Normalizar(item.NumeroExt, 100),
                        cColonia = Normalizar(item.Colonia, 250),
                        cCodigoPostal = Normalizar(item.CP, 5),
                        cEntreCalle = Normalizar(item.EntreCalle, 250),
                        cYCalle = Normalizar(item.YLaCalle, 250),
                        cEsquina = Normalizar(item.Esquina, 250),
                        iCveEntidadFederativa = idEntidadValida,
                        iCveMunicipio = item.CveMunicipio.HasValue && item.CveMunicipio.Value > 0 ? item.CveMunicipio.Value : null,
                        cNumeroTelefonico = telValido,
                        fLatitud = fLatValida,
                        fLongitud = fLngValida,
                        Usuario = dtoUsuario,
                        Aprobado = true
                    });
                }
                else
                {
                    // === COINCIDENCIA: EVALUACIÓN DE DIFERENCIAS ===
                    int idUnica = (int)coincidencia.iCveUnica;
                    var campos = new List<CampoDiferenciaDTO>();

                    void EvaluarCampo(string nombreCampo, string desc, object? valMIG, string? valExcel, int maxLen = 0)
                    {
                        string sExcel = Normalizar(valExcel, maxLen);
                        if (EsVacio(valMIG) && !string.IsNullOrWhiteSpace(sExcel))
                        {
                            campos.Add(new CampoDiferenciaDTO
                            {
                                Campo = nombreCampo,
                                Descripcion = desc,
                                ValorMIG = valMIG?.ToString() ?? "(Vacío)",
                                ValorExcel = sExcel,
                                SeActualiza = true
                            });
                        }
                    }

                    // Campos de Unidades (no sobreescribir si ya tienen dato)
                    EvaluarCampo("cNombreGuarderia", "Nombre de la Guardería", coincidencia.cNombreGuarderia, nombre, 500);
                    EvaluarCampo("cRazonSocial", "Razón Social", coincidencia.cRazonSocial, razon, 250);
                    EvaluarCampo("cPREI", "Clave PREI", coincidencia.cPREI, prei, 12);
                    EvaluarCampo("cCveTurno", "Turno", coincidencia.cCveTurno, item.CveTurno, 1);

                    // dFechaInicioOperacion: solo complementar si en MIG está vacía y en Excel viene fecha válida (NUNCA fecha actual)
                    if (EsVacio(coincidencia.dFechaInicioOperacion))
                    {
                        DateTime? dtExcel = ObtenerFechaValida(item.InicioOperacion, item.FecMovOperaAPartirDe, item.FechaAlta);
                        if (dtExcel.HasValue)
                        {
                            campos.Add(new CampoDiferenciaDTO
                            {
                                Campo = "dFechaInicioOperacion",
                                Descripcion = "Fecha Inicio Operación",
                                ValorMIG = "(Vacío)",
                                ValorExcel = dtExcel.Value.ToString("yyyy-MM-dd"),
                                SeActualiza = true
                            });
                        }
                    }

                    // Campos de Domicilio (no sobreescribir si ya tienen dato)
                    EvaluarCampo("cCalle", "Calle", coincidencia.cCalle, item.Calle, 250);
                    EvaluarCampo("cNumeroExterior", "Número Exterior", coincidencia.cNumeroExterior, item.NumeroExt, 100);
                    EvaluarCampo("cColonia", "Colonia", coincidencia.cColonia, item.Colonia, 250);
                    EvaluarCampo("cCodigoPostal", "Código Postal", coincidencia.cCodigoPostal, item.CP, 5);
                    EvaluarCampo("cEntreCalle", "Entre Calle", coincidencia.cEntreCalle, item.EntreCalle, 250);
                    EvaluarCampo("cYCalle", "Y la Calle", coincidencia.cYCalle, item.YLaCalle, 250);
                    EvaluarCampo("cEsquina", "Esquina", coincidencia.cEsquina, item.Esquina, 250);

                    string telNormalizado = NormalizarTelefono(item.Telefono, item.LADA);
                    if (EsVacio(coincidencia.cNumeroTelefonico) && !string.IsNullOrWhiteSpace(telNormalizado))
                    {
                        campos.Add(new CampoDiferenciaDTO
                        {
                            Campo = "cNumeroTelefonico",
                            Descripcion = "Teléfono",
                            ValorMIG = coincidencia.cNumeroTelefonico?.ToString() ?? "(Vacío)",
                            ValorExcel = telNormalizado,
                            SeActualiza = true
                        });
                    }

                    if (EsVacio(coincidencia.fLatitud) && item.Latitud.HasValue && item.Latitud.Value >= 14.0 && item.Latitud.Value <= 33.0)
                    {
                        campos.Add(new CampoDiferenciaDTO
                        {
                            Campo = "fLatitud",
                            Descripcion = "Latitud",
                            ValorMIG = coincidencia.fLatitud?.ToString() ?? "(Vacío)",
                            ValorExcel = item.Latitud.Value.ToString("F6"),
                            SeActualiza = true
                        });
                    }

                    if (EsVacio(coincidencia.fLongitud) && item.Longitud.HasValue && item.Longitud.Value >= -118.5 && item.Longitud.Value <= -86.0)
                    {
                        campos.Add(new CampoDiferenciaDTO
                        {
                            Campo = "fLongitud",
                            Descripcion = "Longitud",
                            ValorMIG = coincidencia.fLongitud?.ToString() ?? "(Vacío)",
                            ValorExcel = item.Longitud.Value.ToString("F6"),
                            SeActualiza = true
                        });
                    }

                    if (EsVacio(coincidencia.iCveEntidadFederativa) && item.CveEntidadFed.HasValue && entidadesSet.Contains(item.CveEntidadFed.Value))
                    {
                        campos.Add(new CampoDiferenciaDTO
                        {
                            Campo = "iCveEntidadFederativa",
                            Descripcion = "Entidad Federativa",
                            ValorMIG = coincidencia.iCveEntidadFederativa?.ToString() ?? "(Vacío)",
                            ValorExcel = item.CveEntidadFed.Value.ToString(),
                            SeActualiza = true
                        });
                    }

                    if (EsVacio(coincidencia.iCveMunicipio) && item.CveMunicipio.HasValue && item.CveMunicipio.Value > 0)
                    {
                        campos.Add(new CampoDiferenciaDTO
                        {
                            Campo = "iCveMunicipio",
                            Descripcion = "Municipio",
                            ValorMIG = coincidencia.iCveMunicipio?.ToString() ?? "(Vacío)",
                            ValorExcel = item.CveMunicipio.Value.ToString(),
                            SeActualiza = true
                        });
                    }

                    // Estatus de la Guardería
                    int estatusActual = coincidencia.iCveEstatusUnidad != null ? (int)coincidencia.iCveEstatusUnidad : 1;
                    int? estatusExcel = item.CveEstatusGuarderia.HasValue && item.CveEstatusGuarderia.Value > 0 ? item.CveEstatusGuarderia.Value : null;
                    int estatusFinal = estatusExcel ?? estatusActual;
                    int? estatusAntLog = null;
                    int? estatusNueLog = null;

                    if (estatusExcel.HasValue && estatusExcel.Value != estatusActual)
                    {
                        string descActual = estatusDict.TryGetValue(estatusActual, out var da) ? da : estatusActual.ToString();
                        string descNuevo = estatusDict.TryGetValue(estatusExcel.Value, out var dn) ? dn : estatusExcel.Value.ToString();
                        campos.Add(new CampoDiferenciaDTO
                        {
                            Campo = "iCveEstatusUnidad",
                            Descripcion = "Estatus de la Guardería",
                            ValorMIG = $"{estatusActual} - {descActual}",
                            ValorExcel = $"{estatusExcel.Value} - {descNuevo}",
                            SeActualiza = true
                        });
                        estatusAntLog = estatusActual;
                        estatusNueLog = estatusExcel.Value;
                    }

                    // Evaluación de usuario SIAG condicionada al estatus de la guardería
                    UnidadUsuarioDTO? dtoUsuario = null;
                    if (!string.IsNullOrWhiteSpace(usrSiag))
                    {
                        bool existeEnBD = usuariosExistentes.TryGetValue(usrSiag, out bool bActivo);
                        bool estaActivo = existeEnBD && bActivo;

                        // REGLA INSTITUCIONAL: Solo se activa/reactiva el usuario si el estatus final de la guardería es 1 (Activa)
                        bool debeActivar = (estatusFinal == 1) && !estaActivo;

                        dtoUsuario = new UnidadUsuarioDTO
                        {
                            cUsuario = usrSiag,
                            cPassword = !string.IsNullOrWhiteSpace(pwdSiag) ? pwdSiag : usrSiag,
                            cNombrePersona = !string.IsNullOrWhiteSpace(nomCompDir) ? nomCompDir : $"DIRECTORA {nombre}",
                            cEmail = emailDir,
                            cCveDelegacion = ooad,
                            iCveRol = rolGuarderia,
                            Existe = existeEnBD,
                            Crear = debeActivar
                        };

                        if (debeActivar)
                        {
                            usuariosNuevosDetectados++;
                        }
                    }

                    if (campos.Count > 0 || (dtoUsuario != null && dtoUsuario.Crear))
                    {
                        respuesta.Actualizaciones.Add(new UnidadActualizacionDTO
                        {
                            Fila = item.Fila,
                            iCveUnica = idUnica,
                            cNombreGuarderia = (string)(coincidencia.cNombreGuarderia ?? nombre),
                            cPREI = (string)(coincidencia.cPREI ?? prei),
                            cCveDelegacion = ooad,
                            cCveLocalidad = loc,
                            cCveEsquema = esq,
                            cCveNumeroUnidad = num,
                            iCveEstatusUnidadAnterior = estatusAntLog,
                            iCveEstatusUnidadNuevo = estatusNueLog,
                            Campos = campos,
                            Usuario = dtoUsuario,
                            Aprobado = true
                        });
                    }
                    else
                    {
                        respuesta.SinCambios.Add(new UnidadSinCambioDTO
                        {
                            Fila = item.Fila,
                            iCveUnica = idUnica,
                            cNombreGuarderia = (string)(coincidencia.cNombreGuarderia ?? nombre),
                            cPREI = (string)(coincidencia.cPREI ?? prei),
                            cCveDelegacion = ooad,
                            cCveLocalidad = loc,
                            cCveEsquema = esq,
                            cCveNumeroUnidad = num,
                            Usuario = dtoUsuario
                        });
                    }
                }
            }

            respuesta.TotalValidos = respuesta.Altas.Count + respuesta.Actualizaciones.Count;
            respuesta.TotalConErrores = respuesta.ErroresCatalogos.Count;
            respuesta.TotalAltas = respuesta.Altas.Count;
            respuesta.TotalActualizaciones = respuesta.Actualizaciones.Count;
            respuesta.TotalSinCambios = respuesta.SinCambios.Count;
            respuesta.TotalUsuariosNuevos = usuariosNuevosDetectados;

            return respuesta;
        }

        public async Task<UnidadesAplicarResultadoDTO> AplicarConciliacionMasiva(UnidadesAplicarConciliacionDTO request, int iCveUsuario)
        {
            var resultado = new UnidadesAplicarResultadoDTO();

            if (request == null)
            {
                resultado.Mensaje = "No se recibieron datos para procesar.";
                return resultado;
            }

            if (_dbConnection.State != ConnectionState.Open)
                _dbConnection.Open();

            using var transaction = _dbConnection.BeginTransaction();

            try
            {
                var estatusDict = (await _dbConnection.QueryAsync<(int iCveEstatusUnidad, string cDescEstatusUnidad)>(
                    "SELECT iCveEstatusUnidad, cDescEstatusUnidad FROM CatEstatusUnidad", transaction: transaction))
                    .ToDictionary(x => x.iCveEstatusUnidad, x => x.cDescEstatusUnidad);

                // Verificar si la tabla Unidades tiene columna IDENTITY
                bool tablaTieneIdentity = await _dbConnection.QueryFirstOrDefaultAsync<int>(
                    "SELECT ISNULL(OBJECTPROPERTY(OBJECT_ID('Unidades'), 'TableHasIdentity'), 0)",
                    transaction: transaction) == 1;

                // 1. Procesar Altas aprobadas con iCveUnica explícito desde Excel
                var altasAprobadas = request.Altas?.Where(a => a.Aprobado && a.iCveUnica > 0 && !string.IsNullOrWhiteSpace(a.cNombreGuarderia) && !string.IsNullOrWhiteSpace(a.cCveDelegacion)).ToList() ?? new List<UnidadAltaDTO>();
                foreach (var alta in altasAprobadas)
                {
                    var paramUnidad = new DynamicParameters();
                    paramUnidad.Add("@iCveUnica", alta.iCveUnica, DbType.Int32, ParameterDirection.Input);
                    paramUnidad.Add("@cCveDelegacion", alta.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
                    paramUnidad.Add("@cCveLocalidad", alta.cCveLocalidad ?? "01", DbType.AnsiString, ParameterDirection.Input, 2);
                    paramUnidad.Add("@cCveEsquema", alta.cCveEsquema ?? "1", DbType.AnsiString, ParameterDirection.Input, 1);
                    paramUnidad.Add("@cCveNumeroUnidad", alta.cCveNumeroUnidad, DbType.AnsiString, ParameterDirection.Input, 4);
                    paramUnidad.Add("@cCveTurno", alta.cCveTurno ?? "1", DbType.AnsiString, ParameterDirection.Input, 1);
                    paramUnidad.Add("@cNombreGuarderia", alta.cNombreGuarderia, DbType.AnsiString, ParameterDirection.Input, 500);
                    paramUnidad.Add("@cRazonSocial", alta.cRazonSocial, DbType.AnsiString, ParameterDirection.Input, 250);
                    paramUnidad.Add("@iCveEstatusUnidad", alta.iCveEstatusUnidad > 0 ? alta.iCveEstatusUnidad : 1, DbType.Int32, ParameterDirection.Input);
                    paramUnidad.Add("@cPREI", alta.CvePREI, DbType.String, ParameterDirection.Input, 12);
                    paramUnidad.Add("@dFechaInicioOperacion", alta.dFechaInicioOperacion, DbType.DateTime, ParameterDirection.Input);
                    paramUnidad.Add("@dFechaFinOperacion", alta.dFechaFinOperacion, DbType.DateTime, ParameterDirection.Input);

                    string insertUnidadSql;
                    if (tablaTieneIdentity)
                    {
                        insertUnidadSql = @"
                            SET IDENTITY_INSERT Unidades ON;
                            INSERT INTO Unidades (
                                iCveUnica, cCveDelegacion, cCveLocalidad, cCveEsquema, cCveNumeroUnidad, cCveTurno, 
                                cNombreGuarderia, cRazonSocial, iCveEstatusUnidad, dFechaInicioOperacion, dFechaFinOperacion, cPREI
                            ) VALUES (
                                @iCveUnica, @cCveDelegacion, @cCveLocalidad, @cCveEsquema, @cCveNumeroUnidad, @cCveTurno, 
                                @cNombreGuarderia, @cRazonSocial, @iCveEstatusUnidad, @dFechaInicioOperacion, @dFechaFinOperacion, @cPREI
                            );
                            SET IDENTITY_INSERT Unidades OFF;";
                    }
                    else
                    {
                        insertUnidadSql = @"
                            INSERT INTO Unidades (
                                iCveUnica, cCveDelegacion, cCveLocalidad, cCveEsquema, cCveNumeroUnidad, cCveTurno, 
                                cNombreGuarderia, cRazonSocial, iCveEstatusUnidad, dFechaInicioOperacion, dFechaFinOperacion, cPREI
                            ) VALUES (
                                @iCveUnica, @cCveDelegacion, @cCveLocalidad, @cCveEsquema, @cCveNumeroUnidad, @cCveTurno, 
                                @cNombreGuarderia, @cRazonSocial, @iCveEstatusUnidad, @dFechaInicioOperacion, @dFechaFinOperacion, @cPREI
                            );";
                    }

                    await _dbConnection.ExecuteAsync(insertUnidadSql, paramUnidad, transaction);

                    var paramDom = new DynamicParameters();
                    paramDom.Add("@iCveUnica", alta.iCveUnica, DbType.Int32, ParameterDirection.Input);
                    paramDom.Add("@cCalle", alta.cCalle, DbType.AnsiString, ParameterDirection.Input, 250);
                    paramDom.Add("@cNumeroExterior", alta.cNumeroExterior, DbType.AnsiString, ParameterDirection.Input, 100);
                    paramDom.Add("@cColonia", alta.cColonia, DbType.AnsiString, ParameterDirection.Input, 250);
                    paramDom.Add("@cCodigoPostal", alta.cCodigoPostal, DbType.AnsiString, ParameterDirection.Input, 5);
                    paramDom.Add("@cEntreCalle", alta.cEntreCalle, DbType.AnsiString, ParameterDirection.Input, 250);
                    paramDom.Add("@cYCalle", alta.cYCalle, DbType.AnsiString, ParameterDirection.Input, 250);
                    paramDom.Add("@cEsquina", alta.cEsquina, DbType.AnsiString, ParameterDirection.Input, 250);
                    paramDom.Add("@iCveEntidadFederativa", alta.iCveEntidadFederativa, DbType.Int32, ParameterDirection.Input);
                    paramDom.Add("@iCveMunicipio", alta.iCveMunicipio, DbType.Int32, ParameterDirection.Input);
                    paramDom.Add("@cNumeroTelefonico", alta.cNumeroTelefonico, DbType.AnsiString, ParameterDirection.Input, 15);
                    paramDom.Add("@fLatitud", alta.fLatitud, DbType.Double, ParameterDirection.Input);
                    paramDom.Add("@fLongitud", alta.fLongitud, DbType.Double, ParameterDirection.Input);
                    paramDom.Add("@iCveUsuarioRegistro", iCveUsuario > 0 ? iCveUsuario : 1, DbType.Int32, ParameterDirection.Input);

                    string insertDomSql = @"
                        INSERT INTO UnidadDomicilio (
                            iCveUnica, bActivo, cCalle, cNumeroExterior, cColonia, cCodigoPostal, 
                            cEntreCalle, cYCalle, cEsquina, iCveEntidadFederativa, iCveMunicipio,
                            cNumeroTelefonico, fLatitud, fLongitud, dFechaRegistro, iCveUsuarioRegistro
                        ) VALUES (
                            @iCveUnica, 1, @cCalle, @cNumeroExterior, @cColonia, @cCodigoPostal, 
                            @cEntreCalle, @cYCalle, @cEsquina, @iCveEntidadFederativa, @iCveMunicipio,
                            @cNumeroTelefonico, @fLatitud, @fLongitud, GETDATE(), @iCveUsuarioRegistro
                        );";

                    await _dbConnection.ExecuteAsync(insertDomSql, paramDom, transaction);
                    resultado.TotalAltasProcesadas++;

                    // Crear usuario de guardería si hace falta y está marcado
                    if (alta.Usuario != null && alta.Usuario.Crear && !string.IsNullOrWhiteSpace(alta.Usuario.cUsuario))
                    {
                        var paramUsr = new DynamicParameters();
                        paramUsr.Add("@iCveUnica", alta.iCveUnica, DbType.Int32);
                        paramUsr.Add("@iCveRol", alta.Usuario.iCveRol ?? 1, DbType.Int32);
                        paramUsr.Add("@iCveEstatus", 1, DbType.Int32);
                        paramUsr.Add("@cUsuario", alta.Usuario.cUsuario, DbType.AnsiString);
                        paramUsr.Add("@cPassword", alta.Usuario.cPassword ?? alta.Usuario.cUsuario, DbType.AnsiString);
                        paramUsr.Add("@cEmail", alta.Usuario.cEmail, DbType.AnsiString);
                        paramUsr.Add("@cNombrePersona", alta.Usuario.cNombrePersona, DbType.AnsiString);
                        paramUsr.Add("@cCveDelegacion", alta.cCveDelegacion, DbType.AnsiString);

                        string insertUsrSql = @"
                            IF EXISTS (SELECT 1 FROM MIG_Usuarios WHERE cUsuario = @cUsuario)
                            BEGIN
                                UPDATE MIG_Usuarios
                                SET bActivo = 1,
                                    iCveEstatus = 1,
                                    iCveUnica = ISNULL(@iCveUnica, iCveUnica),
                                    cCveDelegacion = ISNULL(@cCveDelegacion, cCveDelegacion),
                                    cNombrePersona = CASE WHEN (cNombrePersona IS NULL OR cNombrePersona = '') THEN @cNombrePersona ELSE cNombrePersona END,
                                    cEmail = CASE WHEN (cEmail IS NULL OR cEmail = '') THEN @cEmail ELSE cEmail END,
                                    dFechaUltimaActualizacion = GETDATE()
                                WHERE cUsuario = @cUsuario;
                            END
                            ELSE
                            BEGIN
                                INSERT INTO MIG_Usuarios (
                                    iCveUnica, iCveRol, iCveEstatus, cUsuario, cPassword, 
                                    cEmail, cNombrePersona, cCveDelegacion, bActivo, dFechaRegistro
                                ) VALUES (
                                    @iCveUnica, @iCveRol, @iCveEstatus, @cUsuario, @cPassword, 
                                    @cEmail, @cNombrePersona, @cCveDelegacion, 1, GETDATE()
                                );
                            END";

                        await _dbConnection.ExecuteAsync(insertUsrSql, paramUsr, transaction);
                        resultado.TotalUsuariosCreados++;
                    }
                }

                // 2. Procesar Actualizaciones aprobadas (complementar campos vacíos)
                var actAprobadas = request.Actualizaciones?.Where(u => u.Aprobado).ToList() ?? new List<UnidadActualizacionDTO>();

                foreach (var act in actAprobadas)
                {
                    var camposUnidad = act.Campos?.Where(c => c.SeActualiza && (c.Campo == "cNombreGuarderia" || c.Campo == "cRazonSocial" || c.Campo == "cPREI" || c.Campo == "cCveTurno" || c.Campo == "dFechaInicioOperacion" || c.Campo == "iCveEstatusUnidad")).ToList() ?? new List<CampoDiferenciaDTO>();
                    var camposDom = act.Campos?.Where(c => c.SeActualiza && c.Campo != "cNombreGuarderia" && c.Campo != "cRazonSocial" && c.Campo != "cPREI" && c.Campo != "cCveTurno" && c.Campo != "dFechaInicioOperacion" && c.Campo != "iCveEstatusUnidad").ToList() ?? new List<CampoDiferenciaDTO>();

                    if (camposUnidad.Count > 0)
                    {
                        var setClauses = new List<string>();
                        var p = new DynamicParameters();
                        p.Add("@iCveUnica", act.iCveUnica, DbType.Int32);

                        foreach (var c in camposUnidad)
                        {
                            setClauses.Add($"{c.Campo} = @{c.Campo}");
                            if (c.Campo == "dFechaInicioOperacion")
                            {
                                if (DateTime.TryParse(c.ValorExcel, out var parsedInicio))
                                    p.Add($"@{c.Campo}", parsedInicio, DbType.DateTime);
                                else
                                    p.Add($"@{c.Campo}", null, DbType.DateTime);
                            }
                            else if (c.Campo == "iCveEstatusUnidad")
                            {
                                if (act.iCveEstatusUnidadNuevo.HasValue)
                                    p.Add($"@{c.Campo}", act.iCveEstatusUnidadNuevo.Value, DbType.Int32);
                                else
                                    p.Add($"@{c.Campo}", int.TryParse(c.ValorExcel?.Split(' ')[0], out int estVal) ? estVal : 1, DbType.Int32);
                            }
                            else
                            {
                                p.Add($"@{c.Campo}", c.ValorExcel);
                            }
                        }

                        string updateUnidadSql = $"UPDATE Unidades SET {string.Join(", ", setClauses)} WHERE iCveUnica = @iCveUnica";
                        await _dbConnection.ExecuteAsync(updateUnidadSql, p, transaction);

                        // Registrar en bitácora ligera si hubo cambio de estatus de la guardería
                        if (act.iCveEstatusUnidadAnterior.HasValue && act.iCveEstatusUnidadNuevo.HasValue && act.iCveEstatusUnidadAnterior != act.iCveEstatusUnidadNuevo)
                        {
                            string descAnt = estatusDict.TryGetValue(act.iCveEstatusUnidadAnterior.Value, out var da) ? da : act.iCveEstatusUnidadAnterior.Value.ToString();
                            string descNue = estatusDict.TryGetValue(act.iCveEstatusUnidadNuevo.Value, out var dn) ? dn : act.iCveEstatusUnidadNuevo.Value.ToString();
                            bool usuarioActivado = act.Usuario != null && act.Usuario.Crear && (act.iCveEstatusUnidadNuevo.Value == 1);

                            string insertBitacoraSql = @"
                                INSERT INTO MIG_BitacoraCambioEstatusUnidad (
                                    iCveUnica, cPREI, iCveEstatusAnterior, iCveEstatusNuevo, 
                                    cDescEstatusAnterior, cDescEstatusNuevo, cUsuarioSIAG, 
                                    bUsuarioActivado, cNombreArchivo, cObservaciones, dFechaRegistro, iCveUsuarioRegistro
                                ) VALUES (
                                    @iCveUnica, @cPREI, @iCveEstatusAnterior, @iCveEstatusNuevo,
                                    @cDescEstatusAnterior, @cDescEstatusNuevo, @cUsuarioSIAG,
                                    @bUsuarioActivado, @cNombreArchivo, @cObservaciones, GETDATE(), @iCveUsuarioRegistro
                                );";

                            await _dbConnection.ExecuteAsync(insertBitacoraSql, new
                            {
                                act.iCveUnica,
                                cPREI = act.cPREI,
                                iCveEstatusAnterior = act.iCveEstatusUnidadAnterior.Value,
                                iCveEstatusNuevo = act.iCveEstatusUnidadNuevo.Value,
                                cDescEstatusAnterior = descAnt,
                                cDescEstatusNuevo = descNue,
                                cUsuarioSIAG = act.Usuario?.cUsuario,
                                bUsuarioActivado = usuarioActivado,
                                cNombreArchivo = request.NombreArchivo,
                                cObservaciones = "Cambio de estatus aplicado mediante conciliación masiva desde archivo Excel.",
                                iCveUsuarioRegistro = iCveUsuario > 0 ? iCveUsuario : 1
                            }, transaction);

                            resultado.TotalCambiosEstatus++;
                        }
                    }

                    if (camposDom.Count > 0)
                    {
                        bool domExiste = await _dbConnection.QueryFirstOrDefaultAsync<int>(
                            "SELECT COUNT(1) FROM UnidadDomicilio WHERE iCveUnica = @iCveUnica AND bActivo = 1",
                            new { act.iCveUnica },
                            transaction) > 0;

                        if (domExiste)
                        {
                            var setClauses = new List<string> { "dFechaUltimaActualizacion = GETDATE()" };
                            var p = new DynamicParameters();
                            p.Add("@iCveUnica", act.iCveUnica, DbType.Int32);
                            p.Add("@iCveUsuarioUltimaActualizacion", iCveUsuario > 0 ? iCveUsuario : 1, DbType.Int32);
                            setClauses.Add("iCveUsuarioUltimaActualizacion = @iCveUsuarioUltimaActualizacion");

                            foreach (var c in camposDom)
                            {
                                setClauses.Add($"{c.Campo} = @{c.Campo}");
                                if (c.Campo == "fLatitud" || c.Campo == "fLongitud")
                                {
                                    if (double.TryParse(c.ValorExcel, out double valDouble))
                                        p.Add($"@{c.Campo}", valDouble, DbType.Double);
                                    else
                                        p.Add($"@{c.Campo}", null, DbType.Double);
                                }
                                else if (c.Campo == "iCveEntidadFederativa" || c.Campo == "iCveMunicipio")
                                {
                                    if (int.TryParse(c.ValorExcel, out int valInt))
                                        p.Add($"@{c.Campo}", valInt, DbType.Int32);
                                    else
                                        p.Add($"@{c.Campo}", null, DbType.Int32);
                                }
                                else
                                {
                                    p.Add($"@{c.Campo}", c.ValorExcel, DbType.AnsiString);
                                }
                            }

                            string updateDomSql = $"UPDATE UnidadDomicilio SET {string.Join(", ", setClauses)} WHERE iCveUnica = @iCveUnica AND bActivo = 1";
                            await _dbConnection.ExecuteAsync(updateDomSql, p, transaction);
                        }
                        else
                        {
                            var p = new DynamicParameters();
                            p.Add("@iCveUnica", act.iCveUnica, DbType.Int32);
                            p.Add("@cCalle", camposDom.FirstOrDefault(c => c.Campo == "cCalle")?.ValorExcel);
                            p.Add("@cNumeroExterior", camposDom.FirstOrDefault(c => c.Campo == "cNumeroExterior")?.ValorExcel);
                            p.Add("@cColonia", camposDom.FirstOrDefault(c => c.Campo == "cColonia")?.ValorExcel);
                            p.Add("@cCodigoPostal", camposDom.FirstOrDefault(c => c.Campo == "cCodigoPostal")?.ValorExcel);
                            p.Add("@cEntreCalle", camposDom.FirstOrDefault(c => c.Campo == "cEntreCalle")?.ValorExcel);
                            p.Add("@cYCalle", camposDom.FirstOrDefault(c => c.Campo == "cYCalle")?.ValorExcel);
                            p.Add("@cEsquina", camposDom.FirstOrDefault(c => c.Campo == "cEsquina")?.ValorExcel);
                            p.Add("@cNumeroTelefonico", camposDom.FirstOrDefault(c => c.Campo == "cNumeroTelefonico")?.ValorExcel);

                            string? sLat = camposDom.FirstOrDefault(c => c.Campo == "fLatitud")?.ValorExcel;
                            string? sLng = camposDom.FirstOrDefault(c => c.Campo == "fLongitud")?.ValorExcel;
                            p.Add("@fLatitud", double.TryParse(sLat, out double lat) ? lat : null, DbType.Double);
                            p.Add("@fLongitud", double.TryParse(sLng, out double lng) ? lng : null, DbType.Double);

                            string? sEnt = camposDom.FirstOrDefault(c => c.Campo == "iCveEntidadFederativa")?.ValorExcel;
                            string? sMun = camposDom.FirstOrDefault(c => c.Campo == "iCveMunicipio")?.ValorExcel;
                            p.Add("@iCveEntidadFederativa", int.TryParse(sEnt, out int ent) ? ent : null, DbType.Int32);
                            p.Add("@iCveMunicipio", int.TryParse(sMun, out int mun) ? mun : null, DbType.Int32);
                            p.Add("@iCveUsuarioRegistro", iCveUsuario > 0 ? iCveUsuario : 1, DbType.Int32);

                            string insertDomSql = @"
                                INSERT INTO UnidadDomicilio (
                                    iCveUnica, bActivo, cCalle, cNumeroExterior, cColonia, cCodigoPostal, 
                                    cEntreCalle, cYCalle, cEsquina, iCveEntidadFederativa, iCveMunicipio,
                                    cNumeroTelefonico, fLatitud, fLongitud, dFechaRegistro, iCveUsuarioRegistro
                                ) VALUES (
                                    @iCveUnica, 1, @cCalle, @cNumeroExterior, @cColonia, @cCodigoPostal, 
                                    @cEntreCalle, @cYCalle, @cEsquina, @iCveEntidadFederativa, @iCveMunicipio,
                                    @cNumeroTelefonico, @fLatitud, @fLongitud, GETDATE(), @iCveUsuarioRegistro
                                );";

                            await _dbConnection.ExecuteAsync(insertDomSql, p, transaction);
                        }
                    }

                    // Gestión de usuario SIAG según el estatus de la guardería
                    if (act.Usuario != null && !string.IsNullOrWhiteSpace(act.Usuario.cUsuario))
                    {
                        int estatusGuarderia = act.iCveEstatusUnidadNuevo ?? (await _dbConnection.QueryFirstOrDefaultAsync<int>("SELECT iCveEstatusUnidad FROM Unidades WHERE iCveUnica = @iCveUnica", new { act.iCveUnica }, transaction));
                        if (estatusGuarderia <= 0) estatusGuarderia = 1;

                        if (estatusGuarderia == 1 && act.Usuario.Crear)
                        {
                            // Guardería Activa: Activar o Crear usuario SIAG
                            var paramUsr = new DynamicParameters();
                            paramUsr.Add("@iCveUnica", act.iCveUnica, DbType.Int32);
                            paramUsr.Add("@iCveRol", act.Usuario.iCveRol ?? 1, DbType.Int32);
                            paramUsr.Add("@iCveEstatus", 1, DbType.Int32);
                            paramUsr.Add("@cUsuario", act.Usuario.cUsuario, DbType.AnsiString);
                            paramUsr.Add("@cPassword", act.Usuario.cPassword ?? act.Usuario.cUsuario, DbType.AnsiString);
                            paramUsr.Add("@cEmail", act.Usuario.cEmail, DbType.AnsiString);
                            paramUsr.Add("@cNombrePersona", act.Usuario.cNombrePersona, DbType.AnsiString);
                            paramUsr.Add("@cCveDelegacion", act.cCveDelegacion, DbType.AnsiString);

                            string insertUsrSql = @"
                                IF EXISTS (SELECT 1 FROM MIG_Usuarios WHERE cUsuario = @cUsuario)
                                BEGIN
                                    UPDATE MIG_Usuarios
                                    SET bActivo = 1,
                                        iCveEstatus = 1,
                                        iCveUnica = ISNULL(@iCveUnica, iCveUnica),
                                        cCveDelegacion = ISNULL(@cCveDelegacion, cCveDelegacion),
                                        cNombrePersona = CASE WHEN (cNombrePersona IS NULL OR cNombrePersona = '') THEN @cNombrePersona ELSE cNombrePersona END,
                                        cEmail = CASE WHEN (cEmail IS NULL OR cEmail = '') THEN @cEmail ELSE cEmail END,
                                        dFechaUltimaActualizacion = GETDATE()
                                    WHERE cUsuario = @cUsuario;
                                END
                                ELSE
                                BEGIN
                                    INSERT INTO MIG_Usuarios (
                                        iCveUnica, iCveRol, iCveEstatus, cUsuario, cPassword, 
                                        cEmail, cNombrePersona, cCveDelegacion, bActivo, dFechaRegistro
                                    ) VALUES (
                                        @iCveUnica, @iCveRol, @iCveEstatus, @cUsuario, @cPassword, 
                                        @cEmail, @cNombrePersona, @cCveDelegacion, 1, GETDATE()
                                    );
                                END";

                            await _dbConnection.ExecuteAsync(insertUsrSql, paramUsr, transaction);
                            resultado.TotalUsuariosCreados++;
                        }
                        else if (estatusGuarderia != 1)
                        {
                            // Guardería Inactiva / Baja / Suspensión: Desactivar usuario SIAG si existe activo
                            string deactivateUsrSql = @"
                                IF EXISTS (SELECT 1 FROM MIG_Usuarios WHERE cUsuario = @cUsuario AND bActivo = 1)
                                BEGIN
                                    UPDATE MIG_Usuarios
                                    SET bActivo = 0,
                                        iCveEstatus = 2,
                                        dFechaUltimaActualizacion = GETDATE()
                                    WHERE cUsuario = @cUsuario;
                                END";

                            await _dbConnection.ExecuteAsync(deactivateUsrSql, new { act.Usuario.cUsuario }, transaction);
                        }
                    }

                    if (camposUnidad.Count > 0 || camposDom.Count > 0 || (act.Usuario != null && act.Usuario.Crear))
                    {
                        resultado.TotalActualizacionesProcesadas++;
                    }
                }

                transaction.Commit();
                resultado.Mensaje = $"Proceso completado exitosamente: {resultado.TotalAltasProcesadas} altas, {resultado.TotalActualizacionesProcesadas} actualizaciones ({resultado.TotalCambiosEstatus} cambios de estatus registrados en bitácora) y {resultado.TotalUsuariosCreados} usuarios activados/creados.";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new ApplicationException($"Error al aplicar conciliación masiva: {ex.Message}", ex);
            }

            return resultado;
        }
    }
}
