using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class CLICRepository : ICLICRepository
    {
        private readonly IDbConnection _dbConnection;

        public CLICRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<CLIC_PeriodoCapturaDTO?> PeriodoActivo_Leer(int? iCveUnica)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<CLIC_PeriodoCapturaDTO>(
                "dbo.CLIC_PeriodoActivo_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<List<CLIC_PeriodoCapturaDTO>> PeriodosHistorico_Listar()
        {
            var result = await _dbConnection.QueryAsync<CLIC_PeriodoCapturaDTO>(
                "dbo.CLIC_PeriodosHistorico_Listar", commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<CLIC_CuestionarioVersionDTO?> CuestionarioEstructura_Leer(int iCvePeriodo)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_CuestionarioEstructura_Leer", parameters, commandType: CommandType.StoredProcedure);

            var version = await multi.ReadFirstOrDefaultAsync<CLIC_CuestionarioVersionDTO>();
            if (version == null) return null;

            var bloques = (await multi.ReadAsync<CLIC_BloqueDTO>()).ToList();
            var apics = (await multi.ReadAsync<CLIC_APICDTO>()).ToList();
            var items = (await multi.ReadAsync<CLIC_ItemDTO>()).ToList();
            var niveles = (await multi.ReadAsync<CLIC_NivelMadurezDTO>()).ToList();

            // Ensamblado jerárquico in-memory
            var nivelesPorItem = niveles.GroupBy(x => x.iCveItem).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var it in items)
            {
                if (nivelesPorItem.TryGetValue(it.iCveItem, out var nivList))
                    it.Niveles = nivList;
            }

            var itemsPorApic = items.GroupBy(x => x.iCveAPIC).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var ap in apics)
            {
                if (itemsPorApic.TryGetValue(ap.iCveAPIC, out var itList))
                    ap.Items = itList;
            }

            var apicsPorBloque = apics.GroupBy(x => x.iCveBloque).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var bl in bloques)
            {
                if (apicsPorBloque.TryGetValue(bl.iCveBloque, out var apList))
                    bl.APICs = apList;
            }

            version.Bloques = bloques;
            return version;
        }

        public async Task<CLIC_GuarderiaPlantillaEstatusDTO> GuarderiaPlantilla_Leer(int iCvePeriodo, int iCveUnica)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_GuarderiaPlantilla_Leer", parameters, commandType: CommandType.StoredProcedure);

            var encabezado = await multi.ReadFirstOrDefaultAsync<dynamic>();
            var colaboradores = (await multi.ReadAsync<CLIC_ValidacionPlantillaDetalleDTO>()).ToList();

            var respuesta = new CLIC_GuarderiaPlantillaEstatusDTO
            {
                iCvePeriodo = iCvePeriodo,
                iCveUnica = iCveUnica,
                bPlantillaConfirmada = encabezado?.bPlantillaConfirmada ?? false,
                dFechaConfirmacion = encabezado?.dFechaValidacion,
                iTotalPersonalConfirmado = encabezado?.iTotalPersonalConfirmado ?? 0,
                Colaboradores = colaboradores
            };

            return respuesta;
        }

        public async Task<bool> GuarderiaPlantilla_Confirmar(int iCvePeriodo, int iCveUnica, int iCveUsuario, string? cComentarios)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cComentarios", cComentarios, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_GuarderiaPlantilla_Confirmar", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible confirmar la plantilla."));
            return true;
        }

        public async Task<bool> GuarderiaPlantilla_AnexarPersonal(int iCvePeriodo, int iCveUnica, int iCveRegistroPersonalUnidad, string cMotivoAnexo, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveRegistroPersonalUnidad", iCveRegistroPersonalUnidad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cMotivoAnexo", cMotivoAnexo, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_GuarderiaPlantilla_AnexarPersonal", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible anexar al personal."));
            return true;
        }

        public async Task<bool> GuarderiaPlantilla_RegistrarBaja(int iCveValidacionDetalle, string cMotivoBaja, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveValidacionDetalle", iCveValidacionDetalle, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cMotivoBaja", cMotivoBaja, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_GuarderiaPlantilla_RegistrarBaja", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible registrar la baja posterior."));
            return true;
        }

        public async Task<CLIC_EvaluacionDTO?> Evaluacion_ObtenerPorPersona(int iCvePeriodo, int iCveValidacionDetalle)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveValidacionDetalle", iCveValidacionDetalle, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_Evaluacion_ObtenerPorPersona", parameters, commandType: CommandType.StoredProcedure);

            var eval = await multi.ReadFirstOrDefaultAsync<CLIC_EvaluacionDTO>();
            if (eval == null) return null;

            var resp = (await multi.ReadAsync<CLIC_RespuestaItemDTO>()).ToList();
            eval.Respuestas = resp;

            return eval;
        }

        public async Task<int> Evaluacion_GuardarBorrador(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario)
        {
            return await GuardarEvaluacionInterno(dto, iCveUsuario, bFinalizar: false);
        }

        public async Task<int> Evaluacion_Finalizar(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario)
        {
            return await GuardarEvaluacionInterno(dto, iCveUsuario, bFinalizar: true);

        }

        private async Task<int> GuardarEvaluacionInterno(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario, bool bFinalizar)
        {
            var jsonRespuestas = JsonSerializer.Serialize(dto.Respuestas ?? new List<CLIC_RespuestaItemDTO>());

            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", dto.iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUnica", dto.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveValidacionDetalle", dto.iCveValidacionDetalle, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cNombreEvaluador", dto.cNombreEvaluador, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cRolEvaluador", dto.cRolEvaluador, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dFechaEvaluacion", dto.dFechaEvaluacion, DbType.Date, ParameterDirection.Input);
            parameters.Add("@p_cObservacionesGenerales", dto.cObservacionesGenerales, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bFinalizar", bFinalizar, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cRespuestasJson", jsonRespuestas, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_Evaluacion_Guardar", parameters, commandType: CommandType.StoredProcedure);

            return result?.iCveEvaluacion ?? 0;
        }

        public async Task<CLIC_CedulaImpresionDTO?> Evaluacion_CedulaImpresion(int iCveEvaluacion)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveEvaluacion", iCveEvaluacion, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_Evaluacion_CedulaImpresion", parameters, commandType: CommandType.StoredProcedure);

            var cedula = await multi.ReadFirstOrDefaultAsync<CLIC_CedulaImpresionDTO>();
            if (cedula == null) return null;

            var items = (await multi.ReadAsync<CLIC_CedulaItemDetalleDTO>()).ToList();
            cedula.DetalleItems = items;
            cedula.iTotalItems = items.Count;
            cedula.iTotalIniciales = items.Count(x => x.cNivelAlcanzado == "Inicial");
            cedula.iTotalIntermedios = items.Count(x => x.cNivelAlcanzado == "Intermedio");
            cedula.iTotalLogrados = items.Count(x => x.cNivelAlcanzado == "Logrado");

            return cedula;
        }

        public async Task<CLIC_OOADResumenCumplimientoDTO> OOAD_MonitoreoCumplimiento(int iCvePeriodo, string cCveDelegacion)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", cCveDelegacion, DbType.String, ParameterDirection.Input);

            var filas = (await _dbConnection.QueryAsync<CLIC_OOADGuarderiaFilaDTO>(
                "dbo.CLIC_OOAD_MonitoreoCumplimiento", parameters, commandType: CommandType.StoredProcedure)).ToList();

            foreach (var f in filas)
            {
                if (f.iPersonalActivoCensoVivo > 0 && f.iPersonalCensoVivo == 0)
                    f.iPersonalCensoVivo = f.iPersonalActivoCensoVivo;
                else if (f.iPersonalCensoVivo > 0 && f.iPersonalActivoCensoVivo == 0)
                    f.iPersonalActivoCensoVivo = f.iPersonalCensoVivo;
            }

            var totalG = filas.Count;
            var confirmadas = filas.Count(x => x.bPlantillaConfirmada);
            var totalPersonalConfirmado = filas.Sum(x => x.iPersonalConfirmado);
            var totalPersonalCenso = filas.Sum(x => x.iPersonalActivoCensoVivo > 0 ? x.iPersonalActivoCensoVivo : x.iPersonalConfirmado);
            var totalPersonalProgramado = totalPersonalCenso > 0 ? totalPersonalCenso : totalPersonalConfirmado;
            var clicsCompletados = filas.Sum(x => x.iCLICsFinalizados);

            var nombreDelegacion = filas.FirstOrDefault(f => !string.IsNullOrWhiteSpace(f.cDelegacion))?.cDelegacion;
            if (string.IsNullOrWhiteSpace(nombreDelegacion))
            {
                var delRow = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                    "SELECT TOP 1 cDelegacion FROM dbo.CatDelegaciones WHERE cCveDelegacion = @cCveDelegacion",
                    new { cCveDelegacion });
                nombreDelegacion = delRow ?? ("Delegación " + cCveDelegacion);
            }

            var periodo = await _dbConnection.QueryFirstOrDefaultAsync<CLIC_PeriodoCapturaDTO>(
                @"SELECT TOP 1 iCvePeriodo, cCodigoPeriodo, cNombrePeriodo, dFechaInicio, dFechaLimiteValidacionPlantilla, dFechaFinCaptura, iCveEstatusPeriodo 
                  FROM dbo.CLIC_PeriodoCaptura WHERE iCvePeriodo = @iCvePeriodo",
                new { iCvePeriodo });

            int diasPlantilla = 0;
            int diasCaptura = 0;
            string nombrePeriodo = "Periodo " + iCvePeriodo;

            if (periodo != null)
            {
                nombrePeriodo = periodo.cNombrePeriodo ?? ("Periodo " + iCvePeriodo);
                var hoy = DateTime.Today;

                if (periodo.dFechaLimiteValidacionPlantilla != default)
                    diasPlantilla = Math.Max(0, (int)(periodo.dFechaLimiteValidacionPlantilla.Date - hoy).TotalDays);

                if (periodo.dFechaFinCaptura != default)
                    diasCaptura = Math.Max(0, (int)(periodo.dFechaFinCaptura.Date - hoy).TotalDays);
            }

            return new CLIC_OOADResumenCumplimientoDTO
            {
                cCveDelegacion = cCveDelegacion,
                cDelegacion = nombreDelegacion,
                iCvePeriodo = iCvePeriodo,
                cNombrePeriodo = nombrePeriodo,
                iTotalGuarderias = totalG,
                iGuarderiasPlantillaConfirmada = confirmadas,
                iGuarderiasPlantillaPendiente = totalG - confirmadas,
                nPorcentajePlantillasConfirmadas = totalG > 0 ? System.Math.Round((confirmadas / (double)totalG) * 100, 2) : 0,
                iTotalPersonalProgramado = totalPersonalProgramado,
                iTotalPersonalConfirmado = totalPersonalConfirmado,
                iTotalPersonalCenso = totalPersonalCenso,
                iTotalCLICsFinalizados = clicsCompletados,
                nPorcentajeAvanceCaptura = totalPersonalProgramado > 0 ? System.Math.Round((clicsCompletados / (double)totalPersonalProgramado) * 100, 2) : 0,
                iDiasRestantesPlantilla = diasPlantilla,
                iDiasRestantesCaptura = diasCaptura,
                Guarderias = filas
            };
        }

        public async Task<CLIC_NCTableroNacionalDTO> NC_TableroNacional(int iCvePeriodo)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_NC_TableroNacional", parameters, commandType: CommandType.StoredProcedure);

            var delRows = (await multi.ReadAsync<dynamic>()).ToList();
            var totalManuales = await multi.ReadFirstOrDefaultAsync<int?>() ?? 0;

            var lista = new List<CLIC_NCOmparativoDelegacionDTO>();
            int totG = 0, totPlant = 0, totPers = 0, totCLIC = 0;

            foreach (var d in delRows)
            {
                int g = (int)d.iTotalGuarderias;
                int pl = (int)d.iPlantillasConfirmadas;
                int pers = (int)d.iPersonalCenso;
                int clic = (int)d.iCLICsFinalizados;

                totG += g;
                totPlant += pl;
                totPers += pers;
                totCLIC += clic;

                double pctPlant = g > 0 ? System.Math.Round((pl / (double)g) * 100, 2) : 0;
                double pctAvance = pers > 0 ? System.Math.Round((clic / (double)pers) * 100, 2) : 0;

                string sem = "VERDE_CUMPLIDO";
                if (pctPlant < 90) sem = "ROJO_REZAGO_PLANTILLA";
                else if (pctAvance < 80) sem = "AMBAR_EN_PROCESO";

                lista.Add(new CLIC_NCOmparativoDelegacionDTO
                {
                    cCveDelegacion = (string)d.cCveDelegacion,
                    cDelegacion = (string)d.cDelegacion,
                    iTotalGuarderias = g,
                    iPlantillasConfirmadas = pl,
                    nPorcentajePlantilla = pctPlant,
                    iPersonalCenso = pers,
                    iCLICsFinalizados = clic,
                    nPorcentajeAvance = pctAvance,
                    cSemaforoDelegacion = sem
                });
            }

            return new CLIC_NCTableroNacionalDTO
            {
                iCvePeriodo = iCvePeriodo,
                cCodigoPeriodo = "PERIODO-" + iCvePeriodo,
                cNombrePeriodo = "Periodo Nacional",
                iTotalGuarderiasPais = totG,
                iTotalPlantillasConfirmadasPais = totPlant,
                nPorcentajePlantillasPais = totG > 0 ? System.Math.Round((totPlant / (double)totG) * 100, 2) : 0,
                iTotalPersonalCensoPais = totPers,
                iTotalCLICsFinalizadosPais = totCLIC,
                nPorcentajeCLICsPais = totPers > 0 ? System.Math.Round((totCLIC / (double)totPers) * 100, 2) : 0,
                iTotalCapturasManualesNCPais = totalManuales,
                Delegaciones = lista
            };
        }

        public async Task<bool> NC_DesbloquearEvaluacion(int iCveEvaluacion, int iCveUsuarioNC, string cMotivo, string? cOficio)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveEvaluacion", iCveEvaluacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuarioNC", iCveUsuarioNC, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cMotivoDesbloqueo", cMotivo, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cOficioSoporte", cOficio, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_DesbloquearEvaluacion", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible desbloquear la evaluación."));
            return true;
        }

        public async Task<bool> NC_CapturaManual(CLIC_CapturaManualNC_DTO dto, int iCveUsuarioNC)
        {
            var idEval = await GuardarEvaluacionInterno(dto.Evaluacion, iCveUsuarioNC, bFinalizar: true);
            if (idEval <= 0)
                throw new InvalidOperationException("No fue posible guardar la evaluación para la captura manual.");

            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveEvaluacion", idEval, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuarioNC", iCveUsuarioNC, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cMotivoCapturaManual", dto.cMotivoCapturaManual + " (Oficio: " + (dto.cOficioRespaldo ?? "S/N") + ")", DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_CapturaManual", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible registrar la captura manual."));
            return true;
        }

        public async Task<int> NC_CrearVersion(CLIC_CuestionarioVersionDTO dto, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveVersionOrigen", dto.iCveCuestionarioVersion > 0 ? dto.iCveCuestionarioVersion : 1, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cVersion", dto.cVersion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cNombre", dto.cNombre, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cDescripcion", dto.cDescripcion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ClonarVersion", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible crear la versión."));
            return result?.iCveCuestionarioVersion ?? 0;
        }

        public async Task<int> NC_ProgramarPeriodo(CLIC_ProgramarPeriodo_DTO dto, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCodigoPeriodo", dto.cCodigoPeriodo, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cNombrePeriodo", dto.cNombrePeriodo, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveCuestionarioVersion", dto.iCveCuestionarioVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_bAplicaTodasGuarderias", dto.bAplicaTodasGuarderias, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicio", dto.dFechaInicio, DbType.DateTime2, ParameterDirection.Input);
            parameters.Add("@p_dFechaLimiteValidacionPlantilla", dto.dFechaLimiteValidacionPlantilla, DbType.DateTime2, ParameterDirection.Input);
            parameters.Add("@p_dFechaFinCaptura", dto.dFechaFinCaptura, DbType.DateTime2, ParameterDirection.Input);
            parameters.Add("@p_cObservaciones", dto.cObservaciones, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ProgramarPeriodo", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible programar el periodo."));
            return result?.iCvePeriodo ?? 0;
        }

        public async Task<bool> NC_ProrrogaPeriodo(CLIC_ProrrogaPeriodo_DTO dto, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", dto.iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cTipoProrroga", dto.cTipoProrroga, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dNuevaFechaLimite", dto.dNuevaFechaLimite, DbType.DateTime2, ParameterDirection.Input);
            parameters.Add("@p_cMotivoJustificacion", dto.cMotivoJustificacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ProrrogaPeriodo", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible autorizar la prórroga del periodo."));
            return true;
        }

        public async Task<List<CLIC_CuestionarioVersionDTO>> CuestionarioVersion_Listar()
        {
            return (await _dbConnection.QueryAsync<CLIC_CuestionarioVersionDTO>(
                "dbo.CLIC_CuestionarioVersion_Listar", commandType: CommandType.StoredProcedure)).ToList();
        }

        public async Task<CLIC_CuestionarioVersionDTO?> CuestionarioEstructuraPorVersion_Leer(int iCveVersion)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveVersion", iCveVersion, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_CuestionarioEstructuraPorVersion_Leer", parameters, commandType: CommandType.StoredProcedure);

            var version = await multi.ReadFirstOrDefaultAsync<CLIC_CuestionarioVersionDTO>();
            if (version == null) return null;

            var bloques = (await multi.ReadAsync<CLIC_BloqueDTO>()).ToList();
            var apics = (await multi.ReadAsync<CLIC_APICDTO>()).ToList();
            var items = (await multi.ReadAsync<CLIC_ItemDTO>()).ToList();
            var niveles = (await multi.ReadAsync<CLIC_NivelMadurezDTO>()).ToList();

            var nivelesPorItem = niveles.GroupBy(x => x.iCveItem).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var it in items)
            {
                if (nivelesPorItem.TryGetValue(it.iCveItem, out var nivList))
                    it.Niveles = nivList;
            }

            var itemsPorApic = items.GroupBy(x => x.iCveAPIC).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var ap in apics)
            {
                if (itemsPorApic.TryGetValue(ap.iCveAPIC, out var itList))
                    ap.Items = itList;
            }

            var apicsPorBloque = apics.GroupBy(x => x.iCveBloque).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var bl in bloques)
            {
                if (apicsPorBloque.TryGetValue(bl.iCveBloque, out var apList))
                    bl.APICs = apList;
            }

            version.Bloques = bloques;
            return version;
        }

        public async Task<int> NC_ClonarVersion(CLIC_ClonarVersion_DTO dto, int iCveUsuario)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveVersionOrigen", dto.iCveVersionOrigen, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cVersion", dto.cVersion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cNombre", dto.cNombre, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cDescripcion", dto.cDescripcion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ClonarVersion", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible clonar la versión."));
            return (int)(result?.iCveCuestionarioVersion ?? 0);
        }

        public async Task<bool> NC_ActualizarEscalaGlobal(CLIC_ActualizarEscalaGlobal_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveVersion", dto.iCveVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_nPuntajeInicial", dto.nPuntajeInicial, DbType.Decimal, ParameterDirection.Input);
            parameters.Add("@p_nPuntajeIntermedio", dto.nPuntajeIntermedio, DbType.Decimal, ParameterDirection.Input);
            parameters.Add("@p_nPuntajeLogrado", dto.nPuntajeLogrado, DbType.Decimal, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ActualizarEscalaGlobal", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible actualizar la escala global."));
            return true;
        }

        public async Task<bool> NC_ActualizarPautaItem(CLIC_ActualizarPautaItem_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveNivelMadurez", dto.iCveNivelMadurez, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cPautaObservacion", dto.cPautaObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_nPuntaje", dto.nPuntaje, DbType.Decimal, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ActualizarPautaItem", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible actualizar la pauta del reactivo."));
            return true;
        }

        public async Task<bool> NC_EstablecerVersionVigente(int iCveVersion)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveVersion", iCveVersion, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_EstablecerVersionVigente", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible establecer la versión como vigente."));
            return true;
        }

        public async Task<List<CLIC_NC_PersonalEvaluacion_Item_DTO>> NC_PersonalEvaluaciones_Consultar(CLIC_NC_PersonalEvaluaciones_Filtro_DTO filtro)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", filtro.iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cTextoBusqueda", filtro.cTextoBusqueda, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", filtro.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatusEvaluacion", filtro.iCveEstatusEvaluacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iTop", filtro.iTop > 0 ? filtro.iTop : 500, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryAsync<CLIC_NC_PersonalEvaluacion_Item_DTO>(
                "dbo.CLIC_NC_PersonalEvaluaciones_Consultar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> NC_GuardarObservacion(CLIC_NC_Observacion_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveEvaluacion", dto.iCveEvaluacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuarioNC", dto.iCveUsuarioNC, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cObservacionesNC", dto.cObservacionesNC, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_GuardarObservacion", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible guardar la observación supervisora."));
            return true;
        }

        public async Task<bool> NC_EliminarEvaluacion(CLIC_NC_EliminarEvaluacion_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveEvaluacion", dto.iCveEvaluacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuarioNC", dto.iCveUsuarioNC, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cMotivoEliminacion", dto.cMotivoEliminacion, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_EliminarEvaluacion", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible eliminar la evaluación."));
            return true;
        }

        public async Task<bool> NC_ActualizarItem(CLIC_NC_ActualizarItem_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveItem", dto.iCveItem, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cDescripcionItem", dto.cDescripcionItem, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ActualizarItem", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible actualizar el reactivo."));
            return true;
        }

        public async Task<bool> NC_ActualizarAPIC(CLIC_NC_ActualizarAPIC_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveAPIC", dto.iCveAPIC, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cNombreAPIC", dto.cNombreAPIC, DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_ActualizarAPIC", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible actualizar el APIC."));
            return true;
        }

        public async Task<int> NC_CrearItem(CLIC_NC_CrearItem_DTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveAPIC", dto.iCveAPIC, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cDescripcionItem", dto.cDescripcionItem, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cPautaInicial", dto.cPautaInicial ?? "Pauta de nivel inicial...", DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cPautaIntermedio", dto.cPautaIntermedio ?? "Pauta de nivel intermedio...", DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cPautaLogrado", dto.cPautaLogrado ?? "Pauta de nivel logrado...", DbType.String, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_NC_CrearItem", parameters, commandType: CommandType.StoredProcedure);
            if (result?.bExito != 1)
                throw new InvalidOperationException((string)(result?.cMensaje ?? "No fue posible crear el reactivo."));
            return (int)(result?.iCveItem ?? 0);
        }

        public async Task<List<CLIC_SabanaInformacion_Item_DTO>> Reporte_SabanaInformacion(int iCvePeriodo, string? cCveDelegacion, int? iCveUnica)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCvePeriodo", iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);

            var list = await _dbConnection.QueryAsync<CLIC_SabanaInformacion_Item_DTO>(
                "dbo.CLIC_Reporte_SabanaInformacion",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return list.ToList();
        }

        public async Task<List<CLIC_FichaSeguimientoDTO>> FichaSeguimiento_ListarPorEvaluacion(int iCveEvaluacion)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveEvaluacion", iCveEvaluacion, DbType.Int32, ParameterDirection.Input);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.CLIC_FichaSeguimiento_ListarPorEvaluacion",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var fichas = (await multi.ReadAsync<CLIC_FichaSeguimientoDTO>()).ToList();
            var detalles = (await multi.ReadAsync<CLIC_FichaSeguimientoDetalleDTO>()).ToList();

            foreach (var f in fichas)
            {
                f.Detalles = detalles.Where(d => d.iCveFichaSeguimiento == f.iCveFichaSeguimiento).ToList();
            }

            return fichas;
        }

        public async Task<int> FichaSeguimiento_Guardar(CLIC_FichaSeguimientoGuardar_DTO dto, int iCveUsuario)
        {
            var jsonDetalles = JsonSerializer.Serialize(dto.Detalles ?? new List<CLIC_FichaSeguimientoDetalleDTO>());

            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveFichaSeguimiento", dto.iCveFichaSeguimiento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveEvaluacion", dto.iCveEvaluacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iNumeroCiclo", dto.iNumeroCiclo > 0 ? dto.iNumeroCiclo : 1, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_dFechaSeguimiento", dto.dFechaSeguimiento ?? DateTime.UtcNow, DbType.DateTime2, ParameterDirection.Input);
            parameters.Add("@p_cNombreMentora", dto.cNombreMentora, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cObservacionesGenerales", dto.cObservacionesGenerales, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_jsonDetalles", jsonDetalles, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);

            var res = await _dbConnection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.CLIC_FichaSeguimiento_Guardar",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return (int)(res?.iCveFichaSeguimiento ?? 0);
        }

        public async Task<List<CLIC_PersonaHistorialEvaluacionDTO>> Evaluacion_HistorialPorPersona(string cCURP)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCURP", cCURP, DbType.String, ParameterDirection.Input);

            var list = await _dbConnection.QueryAsync<CLIC_PersonaHistorialEvaluacionDTO>(
                "dbo.CLIC_Evaluacion_HistorialPorPersona",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return list.ToList();
        }
    }
}
