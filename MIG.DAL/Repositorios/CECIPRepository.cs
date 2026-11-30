using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class CECIPRepository : ICECIPRepository
    {
        private readonly IDbConnection _dbConnection;

        public CECIPRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<CECIP_Observacion_Eliminar_Response_DTO>> CECIP_Observacion_Eliminar(CECIP_Observacion_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveObservaciones", item.iCveObservaciones, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Observacion_Eliminar_Response_DTO>("CECIP_Observacion_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_EstatusHistorial_Crear_Response_DTO>> CECIP_EstatusHistorial_Crear(CECIP_EstatusHistorial_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveHistorial", item.iCveHistorial, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatusAnterior", item.iCveEstatusAnterior, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatusNuevo", item.iCveEstatusNuevo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cMotivo", item.cMotivo, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_EstatusHistorial_Crear_Response_DTO>("CECIP_EstatusHistorial_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Fase_Editar_Response_DTO>> CECIP_Fase_Editar(CECIP_Fase_Editar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveFase", item.iCveFase, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescripcion", item.cDescripcion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cColor", item.cColor, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Fase_Editar_Response_DTO>("CECIP_Fase_Editar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_ProyectoAvance_LeerResumen_Response_DTO>> CECIP_ProyectoAvance_LeerResumen(CECIP_ProyectoAvance_LeerResumen_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_ProyectoAvance_LeerResumen_Response_DTO>("CECIP_ProyectoAvance_LeerResumen", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_INEGI_Localidad_Leer_Response_DTO>> CECIP_INEGI_Localidad_Leer(CECIP_INEGI_Localidad_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMUN_KEY", item.cMUN_KEY, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_INEGI_Localidad_Leer_Response_DTO>("CECIP_INEGI_Localidad_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_PreguntaTipoDonante_Leer_Response_DTO>> CECIP_PreguntaTipoDonante_Leer(CECIP_PreguntaTipoDonante_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCvePregunta", item.iCvePregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoDonante", item.iCveTipoDonante, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_PreguntaTipoDonante_Leer_Response_DTO>("CECIP_PreguntaTipoDonante_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_SeguimientoMetasConsolidado_2_Response_DTO>> CECIP_SeguimientoMetasConsolidado_2(CECIP_SeguimientoMetasConsolidado_2_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@sBusqueda", item.sBusqueda, DbType.String, ParameterDirection.Input);
            using var multi = await _dbConnection.QueryMultipleAsync("CECIP_SeguimientoMetasConsolidado_2", parameters, commandType: CommandType.StoredProcedure);
            var consolidado = (await multi.ReadAsync<CECIP_SeguimientoMetasConsolidado_2_Response_DTO>()).ToList();
            if (!multi.IsConsumed)
            {
                var proyectos = (await multi.ReadAsync<CECIP_ProyectoDetalladoDTO>()).ToList();
                foreach (var entidad in consolidado)
                {
                    entidad.proyectos = proyectos.Where(p => p.cEFE_KEY == entidad.cEFE_KEY).ToList();
                }
            }
            return consolidado;
        }

        public async Task<List<CECIP_Avance_Leer_Response_DTO>> CECIP_Avance_Leer(CECIP_Avance_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Avance_Leer_Response_DTO>("CECIP_Avance_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_EstatusHistorial_Leer_Response_DTO>> CECIP_EstatusHistorial_Leer(CECIP_EstatusHistorial_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveHistorial", item.iCveHistorial, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_EstatusHistorial_Leer_Response_DTO>("CECIP_EstatusHistorial_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Observacion_Editar_Response_DTO>> CECIP_Observacion_Editar(CECIP_Observacion_Editar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveObservaciones", item.iCveObservaciones, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cObservacionGeneral", item.cObservacionGeneral, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatusObservacion", item.iCveEstatusObservacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bPrincipal", item.bPrincipal, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Observacion_Editar_Response_DTO>("CECIP_Observacion_Editar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Dashboard_Leer_Response_DTO>> CECIP_Dashboard_Leer()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_Dashboard_Leer_Response_DTO>("CECIP_Dashboard_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_MetaSeguimiento_LeerConsolidado(CECIP_MetaSeguimiento_LeerConsolidado_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@sBusqueda", item.sBusqueda, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_MetaSeguimiento_LeerConsolidado", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CECIP_ProyectoRespuesta_Leer(CECIP_ProyectoRespuesta_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSeccion", item.iCveSeccion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_ProyectoRespuesta_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_ProyectoEstatus_ValidarMasivo_Response_DTO>> CECIP_ProyectoEstatus_ValidarMasivo()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_ProyectoEstatus_ValidarMasivo_Response_DTO>("CECIP_ProyectoEstatus_ValidarMasivo", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Fase_Eliminar_Response_DTO>> CECIP_Fase_Eliminar(CECIP_Fase_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveFase", item.iCveFase, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Fase_Eliminar_Response_DTO>("CECIP_Fase_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Pregunta_Auditoria_Response_DTO>> CECIP_Pregunta_Auditoria()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_Pregunta_Auditoria_Response_DTO>("CECIP_Pregunta_Auditoria", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Modelo_Leer(CECIP_Modelo_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Modelo_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_Imagen_Eliminar_Response_DTO>> CECIP_Imagen_Eliminar(CECIP_Imagen_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveImagen", item.iCveImagen, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Imagen_Eliminar_Response_DTO>("CECIP_Imagen_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Descarte_LeerPorProyecto_Response_DTO>> CECIP_Descarte_LeerPorProyecto(CECIP_Descarte_LeerPorProyecto_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Descarte_LeerPorProyecto_Response_DTO>("CECIP_Descarte_LeerPorProyecto", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Proyecto_Actualizar(CECIP_Proyecto_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cUnidad", item.cUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMP", item.cMP, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCapacidad", item.iCapacidad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fSuperficie", item.fSuperficie, DbType.Double, ParameterDirection.Input);
            parameters.Add("@cDireccion", item.cDireccion, DbType.String, ParameterDirection.Input);
            parameters.Add("@fLatitud", item.fLatitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@fLongitud", item.fLongitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@iCveEstatusProyecto", item.iCveEstatusProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cAccionesARealizar", item.cAccionesARealizar, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveTipoPropiedad", item.iCveTipoPropiedad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoCECI", item.iCveTipoCECI, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMUN_KEY", item.cMUN_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@cLOC_KEY", item.cLOC_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@fSuperficieConstruccion", item.fSuperficieConstruccion, DbType.Double, ParameterDirection.Input);
            parameters.Add("@bRequiereSubdivision", item.bRequiereSubdivision, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveTipoDonante", item.iCveTipoDonante, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cRFI", item.cRFI, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreUnidadReserva", item.cNombreUnidadReserva, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCvePrioridad", item.iCvePrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaInicioProyecto", item.dFechaInicioProyecto, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioProbableObra", item.dFechaInicioProbableObra, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCvePredio", item.iCvePredio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cMedioIngreso", item.cMedioIngreso, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaIngreso", item.dFechaIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cMotivoCancelacion", item.cMotivoCancelacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaCancelacion", item.dFechaCancelacion, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Proyecto_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_Imagen_Leer_Response_DTO>> CECIP_Imagen_Leer(CECIP_Imagen_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bSoloPrincipal", item.bSoloPrincipal, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bIncluirInactivas", item.bIncluirInactivas, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Imagen_Leer_Response_DTO>("CECIP_Imagen_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Reporte_LeerRespuestas_Response_DTO>> CECIP_Reporte_LeerRespuestas(CECIP_Reporte_LeerRespuestas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Reporte_LeerRespuestas_Response_DTO>("CECIP_Reporte_LeerRespuestas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Meta_UpsertPorEntidad(CECIP_Meta_UpsertPorEntidad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@iTotal", item.iTotal, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Meta_UpsertPorEntidad", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_PreguntaReserva_LeerPorSeccion3_Response_DTO>> CECIP_PreguntaReserva_LeerPorSeccion3()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_PreguntaReserva_LeerPorSeccion3_Response_DTO>("CECIP_PreguntaReserva_LeerPorSeccion3", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Imagen_Reactivar_Response_DTO>> CECIP_Imagen_Reactivar(CECIP_Imagen_Reactivar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveImagen", item.iCveImagen, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Imagen_Reactivar_Response_DTO>("CECIP_Imagen_Reactivar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Reporte_LeerAvance(CECIP_Reporte_LeerAvance_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Reporte_LeerAvance", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_AvanceSeccion_Leer_Response_DTO>> CECIP_AvanceSeccion_Leer(CECIP_AvanceSeccion_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_AvanceSeccion_Leer_Response_DTO>("CECIP_AvanceSeccion_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_ProyectoSeccionAvance_Leer(CECIP_ProyectoSeccionAvance_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSeccion", item.iCveSeccion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_ProyectoSeccionAvance_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CECIP_ProyectoSeccionAvance_Actualizar(CECIP_ProyectoSeccionAvance_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSeccion", item.iCveSeccion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fPorcentaje", item.fPorcentaje, DbType.Decimal, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_ProyectoSeccionAvance_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CECIP_Proyecto_Eliminar(CECIP_Proyecto_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Proyecto_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CECIP_Fase_Crear(CECIP_Fase_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cDescripcion", item.cDescripcion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cColor", item.cColor, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Fase_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_INEGI_EntidadFederativa_Leer_Response_DTO>> CECIP_INEGI_EntidadFederativa_Leer()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_INEGI_EntidadFederativa_Leer_Response_DTO>("CECIP_INEGI_EntidadFederativa_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Reactivo_Leer_Response_DTO>> CECIP_Reactivo_Leer(CECIP_Reactivo_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Reactivo_Leer_Response_DTO>("CECIP_Reactivo_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Estatus_CalcularDinamico(CECIP_Estatus_CalcularDinamico_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Estatus_CalcularDinamico", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_Fase_Leer_Response_DTO>> CECIP_Fase_Leer(CECIP_Fase_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bSoloActivas", item.bSoloActivas, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Fase_Leer_Response_DTO>("CECIP_Fase_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Meta_Leer_Response_DTO>> CECIP_Meta_Leer()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_Meta_Leer_Response_DTO>("CECIP_Meta_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_ProyectoFase_Leer_Response_DTO>> CECIP_ProyectoFase_Leer(CECIP_ProyectoFase_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_ProyectoFase_Leer_Response_DTO>("CECIP_ProyectoFase_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Proyecto_Crear_Response_DTO>> CECIP_Proyecto_Crear(CECIP_Proyecto_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cUnidad", item.cUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMP", item.cMP, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCapacidad", item.iCapacidad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fSuperficie", item.fSuperficie, DbType.Double, ParameterDirection.Input);
            parameters.Add("@cDireccion", item.cDireccion, DbType.String, ParameterDirection.Input);
            parameters.Add("@fLatitud", item.fLatitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@fLongitud", item.fLongitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@iCveEstatusProyecto", item.iCveEstatusProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cAccionesARealizar", item.cAccionesARealizar, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveTipoPropiedad", item.iCveTipoPropiedad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoCECI", item.iCveTipoCECI, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMUN_KEY", item.cMUN_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@cLOC_KEY", item.cLOC_KEY, DbType.String, ParameterDirection.Input);
            parameters.Add("@fSuperficieConstruccion", item.fSuperficieConstruccion, DbType.Double, ParameterDirection.Input);
            parameters.Add("@bRequiereSubdivision", item.bRequiereSubdivision, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveTipoDonante", item.iCveTipoDonante, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cRFI", item.cRFI, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreUnidadReserva", item.cNombreUnidadReserva, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCvePrioridad", item.iCvePrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaInicioProyecto", item.dFechaInicioProyecto, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioProbableObra", item.dFechaInicioProbableObra, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCvePredio", item.iCvePredio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cMedioIngreso", item.cMedioIngreso, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Proyecto_Crear_Response_DTO>("CECIP_Proyecto_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Respuesta_Leer_Response_DTO>> CECIP_Respuesta_Leer(CECIP_Respuesta_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Respuesta_Leer_Response_DTO>("CECIP_Respuesta_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Observacion_Leer_Response_DTO>> CECIP_Observacion_Leer(CECIP_Observacion_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bSoloPrincipal", item.bSoloPrincipal, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bIncluirInactivas", item.bIncluirInactivas, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Observacion_Leer_Response_DTO>("CECIP_Observacion_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Reporte_LeerCompleto_Response_DTO>> CECIP_Reporte_LeerCompleto(CECIP_Reporte_LeerCompleto_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Reporte_LeerCompleto_Response_DTO>("CECIP_Reporte_LeerCompleto", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Imagen_Crear(CECIP_Imagen_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cRutaImagen", item.cRutaImagen, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bPrincipal", item.bPrincipal, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Imagen_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_Proyecto_LeerParaMapa_Response_DTO>> CECIP_Proyecto_LeerParaMapa(CECIP_Proyecto_LeerParaMapa_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Proyecto_LeerParaMapa_Response_DTO>("CECIP_Proyecto_LeerParaMapa", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_INEGI_Municipio_Leer_Response_DTO>> CECIP_INEGI_Municipio_Leer(CECIP_INEGI_Municipio_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cEFE_KEY", item.cEFE_KEY, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_INEGI_Municipio_Leer_Response_DTO>("CECIP_INEGI_Municipio_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_ProyectoRespuesta_Actualizar(CECIP_ProyectoRespuesta_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSeccion", item.iCveSeccion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePregunta", item.iCvePregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveOpcionRespuesta", item.iCveOpcionRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cRespuestaTexto", item.cRespuestaTexto, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaCompromiso", item.dFechaCompromiso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cObservacion", item.cObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaConcluido", item.dFechaConcluido, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_ProyectoRespuesta_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_Descarte_Insertar_Response_DTO>> CECIP_Descarte_Insertar(CECIP_Descarte_Insertar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePregunta", item.iCvePregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cMotivoDescarte", item.cMotivoDescarte, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Descarte_Insertar_Response_DTO>("CECIP_Descarte_Insertar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_PreguntaDonante_LeerPorSeccion3_Response_DTO>> CECIP_PreguntaDonante_LeerPorSeccion3()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CECIP_PreguntaDonante_LeerPorSeccion3_Response_DTO>("CECIP_PreguntaDonante_LeerPorSeccion3", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CECIP_Proyecto_Leer(CECIP_Proyecto_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatusProyecto", item.iCveEstatusProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cUnidad", item.cUnidad, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CECIP_Proyecto_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CECIP_EstatusFaseRel_Leer_Response_DTO>> CECIP_EstatusFaseRel_Leer(CECIP_EstatusFaseRel_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveFase", item.iCveFase, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_EstatusFaseRel_Leer_Response_DTO>("CECIP_EstatusFaseRel_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CECIP_Observacion_Crear_Response_DTO>> CECIP_Observacion_Crear(CECIP_Observacion_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProyecto", item.iCveProyecto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cObservacion", item.cObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bPrincipal", item.bPrincipal, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CECIP_Observacion_Crear_Response_DTO>("CECIP_Observacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

    }
}
