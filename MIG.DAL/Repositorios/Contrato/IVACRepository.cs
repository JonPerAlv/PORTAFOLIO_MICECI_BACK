using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IVACRepository
    {
        Task<bool> VAC_VacunaAplicada_Eliminar(VAC_VacunaAplicada_Eliminar_DTO item);
        Task<List<VAC_VacunaAplicada_Leer_Response_DTO>> VAC_VacunaAplicada_Leer(VAC_VacunaAplicada_Leer_DTO item);
        Task<List<VAC_VacunaAplicada_Crear_Response_DTO>> VAC_VacunaAplicada_Crear(VAC_VacunaAplicada_Crear_DTO item);
        Task<bool> VAC_VacunaAplicada_Actualizar(VAC_VacunaAplicada_Actualizar_DTO item);
        Task<bool> VAC_JustificacionNoVacuna_Eliminar(VAC_JustificacionNoVacuna_Eliminar_DTO item);
        Task<bool> VAC_JustificacionNoVacuna_Actualizar(VAC_JustificacionNoVacuna_Actualizar_DTO item);
        Task<List<VAC_JustificacionNoVacuna_Crear_Response_DTO>> VAC_JustificacionNoVacuna_Crear(VAC_JustificacionNoVacuna_Crear_DTO item);
        Task<List<VAC_JustificacionNoVacuna_Leer_Response_DTO>> VAC_JustificacionNoVacuna_Leer(VAC_JustificacionNoVacuna_Leer_DTO item);

        Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompleto(FiltroCumplimientoDTO item);
        Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompletoOOAD(FiltroCumplimientoDTO item);
        Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompletoOOAD_Guard(FiltroCumplimientoDTO item);
    }
}
