using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class VACService : IVACService
    {
        private readonly IVACRepository _repo;

        public VACService(IVACRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> VAC_VacunaAplicada_Eliminar(VAC_VacunaAplicada_Eliminar_DTO item)
        {
            return await _repo.VAC_VacunaAplicada_Eliminar(item);
        }

        public async Task<List<VAC_VacunaAplicada_Leer_Response_DTO>> VAC_VacunaAplicada_Leer(VAC_VacunaAplicada_Leer_DTO item)
        {
            return await _repo.VAC_VacunaAplicada_Leer(item);
        }

        public async Task<List<VAC_VacunaAplicada_Crear_Response_DTO>> VAC_VacunaAplicada_Crear(VAC_VacunaAplicada_Crear_DTO item)
        {
            return await _repo.VAC_VacunaAplicada_Crear(item);
        }

        public async Task<bool> VAC_VacunaAplicada_Actualizar(VAC_VacunaAplicada_Actualizar_DTO item)
        {
            return await _repo.VAC_VacunaAplicada_Actualizar(item);
        }

        public async Task<bool> VAC_JustificacionNoVacuna_Eliminar(VAC_JustificacionNoVacuna_Eliminar_DTO item)
        {
            return await _repo.VAC_JustificacionNoVacuna_Eliminar(item);
        }

        public async Task<bool> VAC_JustificacionNoVacuna_Actualizar(VAC_JustificacionNoVacuna_Actualizar_DTO item)
        {
            return await _repo.VAC_JustificacionNoVacuna_Actualizar(item);
        }

        public async Task<List<VAC_JustificacionNoVacuna_Crear_Response_DTO>> VAC_JustificacionNoVacuna_Crear(VAC_JustificacionNoVacuna_Crear_DTO item)
        {
            return await _repo.VAC_JustificacionNoVacuna_Crear(item);
        }

        public async Task<List<VAC_JustificacionNoVacuna_Leer_Response_DTO>> VAC_JustificacionNoVacuna_Leer(VAC_JustificacionNoVacuna_Leer_DTO item)
        {
            return await _repo.VAC_JustificacionNoVacuna_Leer(item);
        }

        public async Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompleto(FiltroCumplimientoDTO item)
        {
            return await _repo.VerificarCumplimientoVacunacionCompleto(item);
        }

        public async Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompletoOOAD(FiltroCumplimientoDTO item)
        {
            return await _repo.VerificarCumplimientoVacunacionCompletoOOAD(item);
        }

        public async Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompletoOOAD_Guard(FiltroCumplimientoDTO item)
        {
            return await _repo.VerificarCumplimientoVacunacionCompletoOOAD_Guard(item);
        }
    }
}
