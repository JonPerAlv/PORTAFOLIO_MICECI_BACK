using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Utility;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class SOPService : ISOPService
    {
        private readonly ISOPRepository _repo;

        public SOPService(ISOPRepository repo)
        {
            _repo = repo;
        }

        public Task<SOP_CatalogosResponseDTO> Catalogos_Leer(int? iCveUsuarioLogueado, bool incluirInactivos)
            => _repo.Catalogos_Leer(iCveUsuarioLogueado, incluirInactivos);

        public Task<List<SOP_GuarderiaResumenDTO>> BuscarGuarderias(string? busqueda, string? cCveDelegacion, bool soloConCasosAbiertos, bool soloGuarderiasActivas = false, bool soloEsquemaActivo = false, string? cCveEsquema = null)
            => _repo.BuscarGuarderias(busqueda, cCveDelegacion, soloConCasosAbiertos, soloGuarderiasActivas, soloEsquemaActivo, cCveEsquema);

        public Task<SOP_ExpedienteGuarderiaResponseDTO> ExpedienteGuarderia_Leer(int iCveUnica)
            => _repo.ExpedienteGuarderia_Leer(iCveUnica);

        public Task<SOP_TicketGuardarResponseDTO> Ticket_Guardar(SOP_TicketGuardarRequestDTO item)
            => _repo.Ticket_Guardar(item);

        public Task<List<SOP_TicketDTO>> Tickets_Consultar(SOP_TicketsFiltroDTO filtro)
            => _repo.Tickets_Consultar(filtro);

        public Task<SOP_DashboardResponseDTO> Dashboard_Resumen(SOP_TicketsFiltroDTO filtro)
            => _repo.Dashboard_Resumen(filtro);

        public Task<SOP_CatalogoGuardarResponseDTO> Catalogo_Guardar(SOP_CatalogoGuardarRequestDTO item)
        {
            if (item.TipoCatalogo == "USUARIO" && !string.IsNullOrWhiteSpace(item.Contrasena))
            {
                var raw = item.Contrasena.Trim();
                if (PasswordHasher.IsLegacyPlainText(raw))
                {
                    item.Contrasena = PasswordHasher.HashPassword(raw);
                }
            }
            return _repo.Catalogo_Guardar(item);
        }

        public Task<SOP_ImportacionResponseDTO> ImportarDesdeOtraPlataforma(SOP_ImportacionRequestDTO item)
            => _repo.ImportarDesdeOtraPlataforma(item);

        public Task<List<SOP_BitacoraImportacionDTO>> BitacoraImportacion_Leer()
            => _repo.BitacoraImportacion_Leer();
    }
}
