using Dapper;
using Microsoft.Data.SqlClient;
using MIG.Utility;
using System.Data;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;

namespace MIG.DAL.Repositorios
{
    public class MPSRepository : IMPSRepository
    {
        public async Task<bool> MPS_DeleteCalendarizacionAnio(int iAnio)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iAnio };
                await connection.ExecuteAsync("dbo.MPS_DeleteCalendarizacionAnio", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_GuardarCalendarizacionLote(MPS_GuardarCalendarizacionLoteDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var json = System.Text.Json.JsonSerializer.Serialize(item.fechas ?? new List<string>());
                var parameters = new DynamicParameters();
                parameters.Add("@iAnio", item.iAnio, DbType.Int32);
                parameters.Add("@fechasJson", json, DbType.String);
                await connection.ExecuteAsync("dbo.MPS_GuardarCalendarizacionLote", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<List<MPS_CalendarizacionDTO>> MPS_LeerListaCalendarizacionAnio(int iAnio)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iAnio };
                var respuesta = await connection.QueryAsync<MPS_CalendarizacionDTO>("dbo.MPS_LeerListaCalendarizacionAnio", parameters, commandType: CommandType.StoredProcedure);
                return respuesta.AsList();
            }
        }

        public async Task<List<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>> MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta(V_MPS_VisitasDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.dFechaProgramacion, item.iCveVisita };
                var respuesta = await connection.QueryAsync<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>("dbo.VPS_MPS_CatPreguntaActivas_TipoRespuesta", parameters, commandType: CommandType.StoredProcedure);
                return respuesta.AsList();
            }
        }

        public async Task<bool> MPS_GestionEstatusCalendarizacion(MPS_EstatusCalendarizacionDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.iAnio, item.bActivo };
                await connection.ExecuteAsync("dbo.MPS_GestionEstatusCalendarizacion", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_RegistroRespuesta(MPS_RespuestasDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.iCveVisita, item.iCveRegistroPregunta, item.iRespuesta };
                await connection.ExecuteAsync("dbo.MPS_RegistroRespuesta", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_DeleteVisitaGuarderia(int iCveVisita)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iCveVisita };
                await connection.ExecuteAsync("dbo.MPS_DeleteVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_RegistroVisitaGuarderia(MPS_VisitaGuarderiaDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.iCveUnica, item.iAnio, item.iCveUsuario, item.dFechaProgramacion };
                await connection.ExecuteAsync("dbo.MPS_RegistroVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<List<VSP_MPS_ReadGuarderiasDTO>> VPS_MPS_ReadGuarderiasAsignadas(VSP_MPS_ReadGuarderiasDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.dFechaProgramacion, item.iAnio, item.cCveDelegacion, item.iMes, item.iCveEstatusVisita };
                var respuesta = await connection.QueryAsync<VSP_MPS_ReadGuarderiasDTO>("dbo.VPS_MPS_ReadGuarderiasAsignadas", parameters, commandType: CommandType.StoredProcedure);
                return respuesta.AsList();
            }
        }

        public async Task<List<VSP_MPS_ReadGuarderiasDTO>> VPS_MPS_ReadGuarderiasPorAsignar(VSP_MPS_ReadGuarderiasDTO item)
        {
            return await ReadGuarderias("dbo.VPS_MPS_ReadGuarderiasporAsignar", item);
        }

        private async Task<List<VSP_MPS_ReadGuarderiasDTO>> ReadGuarderias(string storedProcedure, VSP_MPS_ReadGuarderiasDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.dFechaProgramacion, item.iAnio, item.cCveDelegacion };
                var respuesta = await connection.QueryAsync<VSP_MPS_ReadGuarderiasDTO>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
                return respuesta.AsList();
            }
        }

        public async Task<bool> MPS_CancelarVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.iCveVisita, item.iCveUsuario, item.cMotivo };
                await connection.ExecuteAsync("dbo.MPS_CancelarVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_NoValidadaVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var anio = item.iAnio.HasValue && item.iAnio.Value > 0 ? item.iAnio.Value : DateTime.Now.Year;
                var parameters = new { item.iCveVisita, item.iCveUsuario, item.cMotivo, iAnio = anio };
                await connection.ExecuteAsync("dbo.MPS_NoValidadaVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_ReprogramarVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.iCveVisita, item.iCveUsuario, item.dFechaReprogramacion, item.cMotivo };
                await connection.ExecuteAsync("dbo.MPS_ReprogramarVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<List<VSP_MPS_ReadGuarderiasDTO>> MPS_LeerListaVisitaGuarderia(int iCveUnica)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iCveUnica };
                var respuesta = await connection.QueryAsync<VSP_MPS_ReadGuarderiasDTO>("MPS_LeerListaVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return respuesta.AsList();
            }
        }

        public async Task<bool> MPS_UpdateEstatusVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { item.iCveVisita, item.iCveUsuario, item.iCveEstatusVisitaNuevo };
                await connection.ExecuteAsync("dbo.MPS_UpdateEstatusVisitaGuarderia", parameters, commandType: CommandType.StoredProcedure);
                return true;
            }
        }

        public async Task<bool> MPS_GuardarRespuestas(VSPMPSDatosGuardarDTO item)
        {
            if (item == null || item.Cuestionario == null || item.Respuestas == null)
            {
                throw new ArgumentNullException(nameof(item), "El objeto item o sus propiedades son nulos.");
            }

            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        // 1. Guardar primero las respuestas para que MPS_funcCalificacion en el SP MPS_CuestionarioRealizado las considere al calcular fCalificacion
                        foreach (var respuesta in item.Respuestas)
                        {
                            var respuestaValue = respuesta.iRespuesta ?? -2;

                            var respuestaParams = new
                            {
                                respuesta.iCveVisita,
                                respuesta.iCveRegistroPregunta,
                                iRespuesta = respuestaValue
                            };

                            await connection.ExecuteAsync(
                                "dbo.MPS_RegistroRespuesta",
                                respuestaParams,
                                transaction: transaction,
                                commandType: CommandType.StoredProcedure
                            );
                        }

                        // 2. Ejecutar MPS_CuestionarioRealizado que actualiza estatus, papas/mamas asistentes y calcula fCalificacion
                        var cuestionarioParams = new
                        {
                            item.Cuestionario.iCveUsuario,
                            item.Cuestionario.iCveVisita,
                            item.Cuestionario.iTotalPapasAsistentes,
                            item.Cuestionario.iTotalMamasAsistentes,
                            item.bEnvioManual
                        };

                        await connection.ExecuteAsync(
                            "dbo.MPS_CuestionarioRealizado",
                            cuestionarioParams,
                            transaction: transaction,
                            commandType: CommandType.StoredProcedure
                        );

                        await transaction.CommitAsync();
                        return true;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        public async Task<List<MPS_VisitaRespuestasReporteDTO>?> MPS_LeerRespuestasReporteVisita(int iCveVisita)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new { iCveVisita };
                    var respuesta = await connection.QueryAsync<MPS_VisitaRespuestasReporteDTO>(
                        "MPS_LeerRespuestasReporteVisita",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<MPS_LeerDetalleProgramacionesAnioDTO>?> MPS_LeerDetalleProgramacionesAnio(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<MPS_LeerDetalleProgramacionesAnioDTO>(
                        "MPS_LeerDetalleProgramacionesAnio",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<MPS_LeerDetalleProgramacionesAnioMesDTO>?> MPS_LeerDetalleProgramacionesAnioMes(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<MPS_LeerDetalleProgramacionesAnioMesDTO>(
                        "MPS_LeerDetalleProgramacionesAnioMes",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<MPS_LeerDetalleRespuestasAnioDTO>?> MPS_LeerDetalleRespuestasAnio(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<MPS_LeerDetalleRespuestasAnioDTO>(
                        "MPS_LeerDetalleRespuestasAnio",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<SP_ReporteCumplimientoGuarderiasDTO>?> SP_ReporteCumplimientoGuarderias(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<SP_ReporteCumplimientoGuarderiasDTO>(
                        "SP_ReporteCumplimientoGuarderias",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<SP_ReporteCumplimientoPivoteadoDTO>?> SP_ReporteCumplimientoPivoteado(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<SP_ReporteCumplimientoPivoteadoDTO>(
                        "SP_ReporteCumplimientoPivoteado",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<SP_ReporteCumplimientoVisitasDTO>?> SP_ReporteCumplimientoVisitas(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<SP_ReporteCumplimientoVisitasDTO>(
                        "SP_ReporteCumplimientoVisitas",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<SP_ReporteVisitasConMotivoDTO>?> SP_ReporteVisitasConMotivo(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<SP_ReporteVisitasConMotivoDTO>(
                        "SP_ReporteVisitasConMotivo",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<MPS_LeerDetalleRespuestasAnio_36DTO>?> MPS_LeerDetalleRespuestasAnio_36(MPS_FiltroMesAnioDTO item)
        {
            try
            {
                using (var connection = await ConnectionUtils.ObtenerConexion())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iAnio", item.iAnio.Value);
                    if (item.iMes.HasValue) parameters.Add("@iMes", item.iMes.Value);
                    if (!string.IsNullOrWhiteSpace(item.cCveDelegacion)) parameters.Add("@cCveDelegacion", item.cCveDelegacion);

                    var respuesta = await connection.QueryAsync<MPS_LeerDetalleRespuestasAnio_36DTO>(
                        "MPS_LeerDetalleRespuestasAnio_36",
                        parameters,
                        commandType: CommandType.StoredProcedure);
                    return respuesta?.AsList();
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<MPS_CatPreguntaDTO>> MPS_ObtenerPreguntas()
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var respuesta = await connection.QueryAsync<MPS_CatPreguntaDTO>(
                    "MPS_CatPregunta_LeerActivas",
                    commandType: CommandType.StoredProcedure
                );
                return respuesta.ToList();
            }
        }

        public async Task<List<MPS_RespuestasDTO>?> MPS_LeerRespuestasGuardadas(int iCveVisita)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iCveVisita };
                var respuesta = await connection.QueryAsync<MPS_RespuestasDTO>(
                    "dbo.MPS_Respuestas_LeerPorVisita",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return respuesta?.AsList();
            }
        }

        public async Task<MPS_VisitaGuarderiaDTO?> MPS_LeerDetalleActualVisita(int iCveVisita)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iCveVisita };
                var respuesta = await connection.QueryFirstOrDefaultAsync<MPS_VisitaGuarderiaDTO>(
                    "dbo.MPS_VisitaGuarderia_LeerDetalle",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return respuesta;
            }
        }

        public async Task<List<MPS_EstatusCalendarizacionDTO>?> MPS_LeerListaEstatusCalendarizacion()
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var respuesta = await connection.QueryAsync<MPS_EstatusCalendarizacionDTO>(
                    "dbo.MPS_EstatusCalendarizacion_Listar",
                    commandType: CommandType.StoredProcedure
                );
                return respuesta?.AsList();
            }
        }

        public async Task<List<MPS_TipoRespuestaDTO>?> MPS_LeerListaTiposRespuesta()
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var respuesta = await connection.QueryAsync<MPS_TipoRespuestaDTO>(
                    "dbo.MPS_TipoRespuesta_Listar",
                    commandType: CommandType.StoredProcedure
                );
                return respuesta?.AsList();
            }
        }

        public async Task<List<MPS_RespuestasDTO>?> MPS_LeerListaRespuestasGuardadas(int iCveVisita)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iCveVisita };
                var respuesta = await connection.QueryAsync<MPS_RespuestasDTO>(
                    "dbo.MPS_Respuestas_LeerPorVisita",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return respuesta?.AsList();
            }
        }

        public async Task<List<MPS_VisitaHistorialDTO>?> MPS_LeerListaHistorialVisitaGuarderia(int iCveVisita)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                var parameters = new { iCveVisita };
                var respuesta = await connection.QueryAsync<MPS_VisitaHistorialDTO>(
                    "dbo.MPS_VisitaHistorial_LeerPorVisita",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return respuesta?.AsList();
            }
        }

        public async Task<List<MPS_CuestionarioDTO>> MPS_Cuestionario_Listar()
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                const string sql = @"
                    SELECT 
                        c.iCveCuestionario,
                        c.dFechaInicia,
                        c.dFechaFin,
                        c.bActiva,
                        (SELECT COUNT(1) FROM dbo.MPS_CatPreguntaActivas pa WHERE pa.iCveCuestionario = c.iCveCuestionario) AS iTotalPreguntas
                    FROM dbo.MPS_Cuestionario c
                    ORDER BY c.dFechaInicia DESC, c.iCveCuestionario DESC";

                var respuesta = await connection.QueryAsync<MPS_CuestionarioDTO>(sql);
                return respuesta.AsList();
            }
        }

        public async Task<List<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>> MPS_Cuestionario_PreguntasPorId(int iCveCuestionario)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                const string sql = @"
                    SELECT 
                        pa.iCvePreguntaActiva,
                        pa.iCveCuestionario,
                        p.iCveRegistroPregunta,
                        p.iCveSeccion,
                        s.cSeccionNumeral,
                        s.cSeccionTitulo,
                        p.cPregunta,
                        p.cNota1,
                        p.cNota2,
                        p.iNumeral,
                        p.bActiva,
                        ISNULL(tra.iCveTipoRespuesta, 1) AS iCveTipoRespuesta,
                        ctr.cDescTipoRespuesta
                    FROM dbo.MPS_CatPreguntaActivas pa
                    INNER JOIN dbo.MPS_CatPregunta p ON pa.iCveRegistroPregunta = p.iCveRegistroPregunta
                    INNER JOIN dbo.MPS_CatSeccion s ON p.iCveSeccion = s.iCveSeccion
                    LEFT JOIN dbo.MPS_CatTipoRespuestaActivas tra 
                        ON tra.iCveCuestionario = pa.iCveCuestionario 
                       AND tra.iCveRegistroPregunta = pa.iCveRegistroPregunta
                    LEFT JOIN dbo.MPS_CatTipoRespuesta ctr
                        ON ISNULL(tra.iCveTipoRespuesta, 1) = ctr.iCveCatTipoRespuesta
                    WHERE pa.iCveCuestionario = @iCveCuestionario
                    ORDER BY s.iOrden, TRY_CAST(p.iNumeral AS INT), p.iNumeral";

                var respuesta = await connection.QueryAsync<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>(sql, new { iCveCuestionario });
                return respuesta.AsList();
            }
        }

        public async Task<int> MPS_Cuestionario_Guardar(MPS_CuestionarioDTO cuestionario)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Si se solicita cerrar la vigencia anterior al iniciar la nueva
                        if (cuestionario.iCveCuestionarioOrigen.HasValue && cuestionario.bClonar == true)
                        {
                            const string sqlCerrarPrevio = @"
                                UPDATE dbo.MPS_Cuestionario
                                SET dFechaFin = DATEADD(SECOND, -1, CAST(@dFechaInicia AS DATETIME)),
                                    bActiva = CASE WHEN @bActiva = 1 THEN 0 ELSE bActiva END
                                WHERE iCveCuestionario = @iCveCuestionarioOrigen
                                  AND (dFechaFin IS NULL OR dFechaFin >= @dFechaInicia);";

                            await connection.ExecuteAsync(sqlCerrarPrevio, new
                            {
                                cuestionario.dFechaInicia,
                                cuestionario.iCveCuestionarioOrigen,
                                bActiva = cuestionario.bActiva == true ? 1 : 0
                            }, transaction);
                        }
                        else if (cuestionario.bActiva == true)
                        {
                            const string sqlDesactivarPrevios = @"
                                UPDATE dbo.MPS_Cuestionario
                                SET bActiva = 0,
                                    dFechaFin = ISNULL(dFechaFin, DATEADD(SECOND, -1, CAST(@dFechaInicia AS DATETIME)))
                                WHERE bActiva = 1;";

                            await connection.ExecuteAsync(sqlDesactivarPrevios, new
                            {
                                cuestionario.dFechaInicia
                            }, transaction);
                        }

                        const string sqlInsert = @"
                            INSERT INTO dbo.MPS_Cuestionario (dFechaInicia, dFechaFin, bActiva)
                            VALUES (@dFechaInicia, @dFechaFin, @bActiva);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int nuevoId = await connection.ExecuteScalarAsync<int>(sqlInsert, new
                        {
                            cuestionario.dFechaInicia,
                            cuestionario.dFechaFin,
                            bActiva = cuestionario.bActiva
                        }, transaction);

                        // Si se debe clonar el cuestionario origen
                        if (cuestionario.iCveCuestionarioOrigen.HasValue && cuestionario.bClonar == true)
                        {
                            const string sqlClonarPreguntas = @"
                                INSERT INTO dbo.MPS_CatPreguntaActivas (iCveCuestionario, iCveRegistroPregunta)
                                SELECT @nuevoId, pa.iCveRegistroPregunta
                                FROM dbo.MPS_CatPreguntaActivas pa
                                WHERE pa.iCveCuestionario = @iCveCuestionarioOrigen;

                                INSERT INTO dbo.MPS_CatTipoRespuestaActivas (iCveCuestionario, iCveRegistroPregunta, iCveTipoRespuesta)
                                SELECT @nuevoId, tra.iCveRegistroPregunta, tra.iCveTipoRespuesta
                                FROM dbo.MPS_CatTipoRespuestaActivas tra
                                WHERE tra.iCveCuestionario = @iCveCuestionarioOrigen;";

                            await connection.ExecuteAsync(sqlClonarPreguntas, new
                            {
                                nuevoId,
                                cuestionario.iCveCuestionarioOrigen
                            }, transaction);
                        }

                        transaction.Commit();
                        return nuevoId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<bool> MPS_Cuestionario_Editar(MPS_CuestionarioDTO cuestionario)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                const string sql = @"
                    UPDATE dbo.MPS_Cuestionario
                    SET dFechaInicia = @dFechaInicia,
                        dFechaFin = @dFechaFin,
                        bActiva = @bActiva
                    WHERE iCveCuestionario = @iCveCuestionario;";

                int filas = await connection.ExecuteAsync(sql, new
                {
                    cuestionario.dFechaInicia,
                    cuestionario.dFechaFin,
                    cuestionario.bActiva,
                    cuestionario.iCveCuestionario
                });

                return filas > 0;
            }
        }

        public async Task<bool> MPS_Cuestionario_AsociarPregunta(int iCveCuestionario, int iCveRegistroPregunta, int iCveTipoRespuesta)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                const string sql = @"
                    IF NOT EXISTS (SELECT 1 FROM dbo.MPS_CatPreguntaActivas WHERE iCveCuestionario = @iCveCuestionario AND iCveRegistroPregunta = @iCveRegistroPregunta)
                    BEGIN
                        INSERT INTO dbo.MPS_CatPreguntaActivas (iCveCuestionario, iCveRegistroPregunta)
                        VALUES (@iCveCuestionario, @iCveRegistroPregunta);
                    END

                    IF NOT EXISTS (SELECT 1 FROM dbo.MPS_CatTipoRespuestaActivas WHERE iCveCuestionario = @iCveCuestionario AND iCveRegistroPregunta = @iCveRegistroPregunta)
                    BEGIN
                        INSERT INTO dbo.MPS_CatTipoRespuestaActivas (iCveCuestionario, iCveRegistroPregunta, iCveTipoRespuesta)
                        VALUES (@iCveCuestionario, @iCveRegistroPregunta, @iCveTipoRespuesta);
                    END
                    ELSE
                    BEGIN
                        UPDATE dbo.MPS_CatTipoRespuestaActivas
                        SET iCveTipoRespuesta = @iCveTipoRespuesta
                        WHERE iCveCuestionario = @iCveCuestionario AND iCveRegistroPregunta = @iCveRegistroPregunta;
                    END";

                await connection.ExecuteAsync(sql, new { iCveCuestionario, iCveRegistroPregunta, iCveTipoRespuesta });
                return true;
            }
        }

        public async Task<bool> MPS_Cuestionario_DesasociarPregunta(int iCveCuestionario, int iCveRegistroPregunta)
        {
            using (var connection = await ConnectionUtils.ObtenerConexion())
            {
                const string sql = @"
                    DELETE FROM dbo.MPS_CatTipoRespuestaActivas
                    WHERE iCveCuestionario = @iCveCuestionario AND iCveRegistroPregunta = @iCveRegistroPregunta;

                    DELETE FROM dbo.MPS_CatPreguntaActivas
                    WHERE iCveCuestionario = @iCveCuestionario AND iCveRegistroPregunta = @iCveRegistroPregunta;";

                await connection.ExecuteAsync(sql, new { iCveCuestionario, iCveRegistroPregunta });
                return true;
            }
        }
    }
}