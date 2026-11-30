using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class SOPRepository : ISOPRepository
    {
        private readonly IDbConnection _dbConnection;

        public SOPRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<SOP_CatalogosResponseDTO> Catalogos_Leer(int? iCveUsuarioLogueado, bool incluirInactivos)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUsuarioLogueado", iCveUsuarioLogueado, DbType.Int32);
            parameters.Add("@p_IncluirInactivos", incluirInactivos, DbType.Boolean);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.USP_SOP_Catalogos_Leer", parameters, commandType: CommandType.StoredProcedure);

            var response = new SOP_CatalogosResponseDTO
            {
                Conceptos = (await multi.ReadAsync<SOP_ConceptoDTO>()).ToList(),
                ViasContacto = (await multi.ReadAsync<SOP_ViaContactoDTO>()).ToList(),
                Usuarios = (await multi.ReadAsync<SOP_UsuarioSoporteDTO>()).ToList(),
                BaseConocimiento = (await multi.ReadAsync<SOP_BaseConocimientoDTO>()).ToList(),
                PerfilActual = await multi.ReadFirstOrDefaultAsync<SOP_PerfilActualDTO>()
            };

            return response;
        }

        public async Task<List<SOP_GuarderiaResumenDTO>> BuscarGuarderias(string? busqueda, string? cCveDelegacion, bool soloConCasosAbiertos, bool soloGuarderiasActivas = false, bool soloEsquemaActivo = false, string? cCveEsquema = null)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_Busqueda", busqueda, DbType.String);
            parameters.Add("@p_cCveDelegacion", cCveDelegacion, DbType.String);
            parameters.Add("@p_SoloConCasosAbiertos", soloConCasosAbiertos, DbType.Boolean);
            parameters.Add("@p_cCveEsquema", cCveEsquema, DbType.String);
            parameters.Add("@p_SoloGuarderiasActivas", soloGuarderiasActivas, DbType.Boolean);
            parameters.Add("@p_SoloEsquemaActivo", soloEsquemaActivo, DbType.Boolean);

            var result = await _dbConnection.QueryAsync<SOP_GuarderiaResumenDTO>(
                "dbo.USP_SOP_BuscarGuarderias", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<SOP_ExpedienteGuarderiaResponseDTO> ExpedienteGuarderia_Leer(int iCveUnica)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", iCveUnica, DbType.Int32);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.USP_SOP_ExpedienteGuarderia_Leer", parameters, commandType: CommandType.StoredProcedure);

            return new SOP_ExpedienteGuarderiaResponseDTO
            {
                Guarderia = await multi.ReadFirstOrDefaultAsync<SOP_GuarderiaResumenDTO>(),
                Eventos = (await multi.ReadAsync<SOP_TicketDTO>()).ToList()
            };
        }

        public async Task<SOP_TicketGuardarResponseDTO> Ticket_Guardar(SOP_TicketGuardarRequestDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_IdTicket", item.IdTicket, DbType.Int64);
            parameters.Add("@p_iCveUnica", item.iCveUnica, DbType.Int32);
            parameters.Add("@p_IdTicketPadre", item.IdTicketPadre, DbType.Int64);
            parameters.Add("@p_Ambito", item.Ambito, DbType.String);
            parameters.Add("@p_ModuloMIG", item.ModuloMIG, DbType.String);
            parameters.Add("@p_FechaSoporte", item.FechaSoporte, DbType.Date);
            parameters.Add("@p_IdConcepto", item.IdConcepto, DbType.Int32);
            parameters.Add("@p_IdUsuarioSoporte", item.IdUsuarioSoporte, DbType.Int32);
            parameters.Add("@p_iCveUsuarioAtendio", item.iCveUsuarioAtendio, DbType.Int32);
            parameters.Add("@p_PersonaAtendida", item.PersonaAtendida, DbType.String);
            parameters.Add("@p_Observacion", item.Observacion, DbType.String);
            parameters.Add("@p_IdViaContacto", item.IdViaContacto, DbType.Int32);
            parameters.Add("@p_HoraInicio", item.HoraInicio, DbType.String);
            parameters.Add("@p_HoraFin", item.HoraFin, DbType.String);
            parameters.Add("@p_Solucionado", item.Solucionado, DbType.Boolean);
            parameters.Add("@p_Extension", item.Extension, DbType.String);
            parameters.Add("@p_Remedy", item.Remedy, DbType.String);
            parameters.Add("@p_IdSolucionKB", item.IdSolucionKB, DbType.Int32);
            parameters.Add("@p_ProponerSolucionKB", item.ProponerSolucionKB, DbType.Boolean);
            parameters.Add("@p_TituloNuevaSolucionKB", item.TituloNuevaSolucionKB, DbType.String);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<SOP_TicketGuardarResponseDTO>(
                "dbo.USP_SOP_Ticket_Guardar", parameters, commandType: CommandType.StoredProcedure);
            return result ?? new SOP_TicketGuardarResponseDTO();
        }

        public async Task<List<SOP_TicketDTO>> Tickets_Consultar(SOP_TicketsFiltroDTO filtro)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_FechaInicio", filtro.FechaInicio, DbType.Date);
            parameters.Add("@p_FechaFin", filtro.FechaFin, DbType.Date);
            parameters.Add("@p_cCveDelegacion", filtro.cCveDelegacion, DbType.String);
            parameters.Add("@p_iCveUnica", filtro.iCveUnica, DbType.Int32);
            parameters.Add("@p_IdConcepto", filtro.IdConcepto, DbType.Int32);
            parameters.Add("@p_IdUsuarioSoporte", filtro.IdUsuarioSoporte, DbType.Int32);
            parameters.Add("@p_Ambito", filtro.Ambito, DbType.String);
            parameters.Add("@p_EstatusCaso", filtro.EstatusCaso, DbType.String);
            parameters.Add("@p_SoloRemedy", filtro.SoloRemedy, DbType.Boolean);
            parameters.Add("@p_SoloCasosRaiz", filtro.SoloCasosRaiz, DbType.Boolean);
            parameters.Add("@p_Busqueda", filtro.Busqueda, DbType.String);

            var result = await _dbConnection.QueryAsync<SOP_TicketDTO>(
                "dbo.USP_SOP_Tickets_Consultar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<SOP_DashboardResponseDTO> Dashboard_Resumen(SOP_TicketsFiltroDTO filtro)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_FechaInicio", filtro.FechaInicio, DbType.Date);
            parameters.Add("@p_FechaFin", filtro.FechaFin, DbType.Date);
            parameters.Add("@p_cCveDelegacion", filtro.cCveDelegacion, DbType.String);

            using var multi = await _dbConnection.QueryMultipleAsync(
                "dbo.USP_SOP_Dashboard_Resumen", parameters, commandType: CommandType.StoredProcedure);

            return new SOP_DashboardResponseDTO
            {
                Kpis = await multi.ReadFirstOrDefaultAsync<SOP_KpiResumenDTO>(),
                ProductividadAgentes = (await multi.ReadAsync<SOP_AgenteProductividadDTO>()).ToList(),
                TopConceptos = (await multi.ReadAsync<SOP_TopConceptoDTO>()).ToList(),
                TopGuarderias = (await multi.ReadAsync<SOP_TopGuarderiaDTO>()).ToList()
            };
        }

        public async Task<SOP_CatalogoGuardarResponseDTO> Catalogo_Guardar(SOP_CatalogoGuardarRequestDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_TipoCatalogo", item.TipoCatalogo, DbType.String);
            parameters.Add("@p_Id", item.Id, DbType.Int32);
            parameters.Add("@p_Corta", item.Corta, DbType.String);
            parameters.Add("@p_Media", item.Media, DbType.String);
            parameters.Add("@p_Larga", item.Larga, DbType.String);
            parameters.Add("@p_Ambito", item.Ambito, DbType.String);
            parameters.Add("@p_ModuloMIG", item.ModuloMIG, DbType.String);
            parameters.Add("@p_bActivo", item.bActivo, DbType.Boolean);
            parameters.Add("@p_Perfil", item.Perfil, DbType.Int32);
            parameters.Add("@p_ApellidoPaterno", item.ApellidoPaterno, DbType.String);
            parameters.Add("@p_ApellidoMaterno", item.ApellidoMaterno, DbType.String);
            parameters.Add("@p_Extension", item.Extension, DbType.String);
            parameters.Add("@p_Titulo", item.Titulo, DbType.String);
            parameters.Add("@p_Iniciales", item.Iniciales, DbType.String);
            parameters.Add("@p_UsuarioLogin", item.UsuarioLogin, DbType.String);
            parameters.Add("@p_Contrasena", item.Contrasena, DbType.String);
            parameters.Add("@p_IdConceptoKB", item.IdConceptoKB, DbType.Int32);
            parameters.Add("@p_PalabrasClave", item.PalabrasClave, DbType.String);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<SOP_CatalogoGuardarResponseDTO>(
                "dbo.USP_SOP_Catalogo_Guardar", parameters, commandType: CommandType.StoredProcedure);
            return result ?? new SOP_CatalogoGuardarResponseDTO();
        }

        public async Task<SOP_ImportacionResponseDTO> ImportarDesdeOtraPlataforma(SOP_ImportacionRequestDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_TipoImportacion", item.TipoImportacion, DbType.String);
            parameters.Add("@p_NombreArchivo", item.NombreArchivo, DbType.String);
            parameters.Add("@p_JsonPayload", item.JsonPayload, DbType.String);
            parameters.Add("@p_iCveUsuario", item.iCveUsuario, DbType.Int32);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<SOP_ImportacionResponseDTO>(
                "dbo.USP_SOP_ImportarDesdeOtraPlataforma", parameters, commandType: CommandType.StoredProcedure);
            return result ?? new SOP_ImportacionResponseDTO();
        }

        public async Task<List<SOP_BitacoraImportacionDTO>> BitacoraImportacion_Leer()
        {
            var result = await _dbConnection.QueryAsync<SOP_BitacoraImportacionDTO>(
                "dbo.USP_SOP_BitacoraImportacion_Leer", commandType: CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
