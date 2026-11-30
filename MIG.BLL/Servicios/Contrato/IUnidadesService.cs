using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface IUnidadesService
    {
        Task<List<CatSalasDTO>> Unidades_LeerSalas();
        Task<List<CatSalasDTO>> Unidades_LeerSalasOperacion();
        Task<GuarderiaDomicilioTelefonoDTO> LeerDatosGuarderiaDomicilioTelefono(int iCveUnica);
        Task<List<object>> ListaDelegaciones();
        Task<List<object>> ListaLocalidades(string cCveDelegacion);
        Task<List<object>> ListaEsquemas();
        Task<List<object>> LeerUnidadesDomicilio(string? cCveDelegacion, bool incluirInactivas = false);
        Task<List<Unidades_Admin_Listar_Filtrado_Response_DTO>> Unidades_Admin_Listar_Filtrado(Unidades_Admin_Listar_Filtrado_DTO item);
        Task<int> Unidades_Admin_Crear(Unidades_Admin_Crear_DTO item);
        Task<bool> Unidades_Admin_Actualizar(Unidades_Admin_Actualizar_DTO item);
        Task<bool> CatDelegaciones_Admin_Guardar(CatDelegaciones_Admin_Guardar_DTO item);
        Task<bool> CatLocalidades_Admin_Guardar(CatLocalidades_Admin_Guardar_DTO item);
        Task<bool> CatEsquema_Admin_Guardar(CatEsquema_Admin_Guardar_DTO item);
        Task<UnidadConciliacionRespuestaDTO> ValidarCargaMasiva(List<UnidadExcelItemDTO> items);
        Task<UnidadesAplicarResultadoDTO> AplicarConciliacionMasiva(UnidadesAplicarConciliacionDTO request, int iCveUsuario);
    }
}
