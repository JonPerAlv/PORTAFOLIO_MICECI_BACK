using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface ISOPRepository
    {
        Task<SOP_CatalogosResponseDTO> Catalogos_Leer(int? iCveUsuarioLogueado, bool incluirInactivos);
        Task<List<SOP_GuarderiaResumenDTO>> BuscarGuarderias(string? busqueda, string? cCveDelegacion, bool soloConCasosAbiertos, bool soloGuarderiasActivas = false, bool soloEsquemaActivo = false, string? cCveEsquema = null);
        Task<SOP_ExpedienteGuarderiaResponseDTO> ExpedienteGuarderia_Leer(int iCveUnica);
        Task<SOP_TicketGuardarResponseDTO> Ticket_Guardar(SOP_TicketGuardarRequestDTO item);
        Task<List<SOP_TicketDTO>> Tickets_Consultar(SOP_TicketsFiltroDTO filtro);
        Task<SOP_DashboardResponseDTO> Dashboard_Resumen(SOP_TicketsFiltroDTO filtro);
        Task<SOP_CatalogoGuardarResponseDTO> Catalogo_Guardar(SOP_CatalogoGuardarRequestDTO item);
        Task<SOP_ImportacionResponseDTO> ImportarDesdeOtraPlataforma(SOP_ImportacionRequestDTO item);
        Task<List<SOP_BitacoraImportacionDTO>> BitacoraImportacion_Leer();
    }
}
