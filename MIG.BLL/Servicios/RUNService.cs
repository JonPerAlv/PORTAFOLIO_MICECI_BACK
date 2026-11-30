using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class RUNService : IRUNService
    {
        private readonly IRUNRepository _repo;

        public RUNService(IRUNRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> RUN_CapacidadUnidad_EliminarTodo(RUN_CapacidadUnidad_EliminarTodo_DTO item)
        {
            return await _repo.RUN_CapacidadUnidad_EliminarTodo(item);
        }

        public async Task<List<RUN_Capacidad_LeerPorDelegacion_Response_DTO>> RUN_Capacidad_LeerPorDelegacion(RUN_Capacidad_LeerPorDelegacion_DTO item)
        {
            return await _repo.RUN_Capacidad_LeerPorDelegacion(item);
        }

        public async Task<bool> RUN_PreparaInformacion()
        {
            return await _repo.RUN_PreparaInformacion();
        }

        public async Task<List<RUN_CapacidadxSala_Actualizar_Response_DTO>> RUN_CapacidadxSala_Actualizar(RUN_CapacidadxSala_Actualizar_DTO item)
        {
            return await _repo.RUN_CapacidadxSala_Actualizar(item);
        }

        public async Task<List<RUN_CapacidadSala_Eliminar_Response_DTO>> RUN_CapacidadSala_Eliminar(RUN_CapacidadSala_Eliminar_DTO item)
        {
            return await _repo.RUN_CapacidadSala_Eliminar(item);
        }

        public async Task<List<RUN_CapacidadSala_Crear_Response_DTO>> RUN_CapacidadSala_Crear(RUN_CapacidadSala_Crear_DTO item)
        {
            return await _repo.RUN_CapacidadSala_Crear(item);
        }

        public async Task<List<RUN_Capacidad_LeerPorUnidad_Response_DTO>> RUN_Capacidad_LeerPorUnidad(RUN_Capacidad_LeerPorUnidad_DTO item)
        {
            return await _repo.RUN_Capacidad_LeerPorUnidad(item);
        }

        public async Task<List<RUN_Capacidad_LeerLista_Response_DTO>> RUN_Capacidad_LeerLista()
        {
            return await _repo.RUN_Capacidad_LeerLista();
        }

        public async Task<List<RUN_CapacidadxSala_Eliminar_Response_DTO>> RUN_CapacidadxSala_Eliminar(RUN_CapacidadxSala_Eliminar_DTO item)
        {
            return await _repo.RUN_CapacidadxSala_Eliminar(item);
        }

        public async Task<List<RUN_RptListaGuarderiasCercanas_Response_DTO>> RUN_RptListaGuarderiasCercanas(RUN_RptListaGuarderiasCercanas_DTO item)
        {
            return await _repo.RUN_RptListaGuarderiasCercanas(item);
        }

        public async Task<List<RUN_CapacidadxSala_Leer_Response_DTO>> RUN_CapacidadxSala_Leer(RUN_CapacidadxSala_Leer_DTO item)
        {
            return await _repo.RUN_CapacidadxSala_Leer(item);
        }

        public async Task<List<RUN_CapacidadSala_Leer_Response_DTO>> RUN_CapacidadSala_Leer(RUN_CapacidadSala_Leer_DTO item)
        {
            return await _repo.RUN_CapacidadSala_Leer(item);
        }

        public async Task<List<RUN_RptListaGuarderiasCercanas_Response_DTO>> RUN_RptListaGuarderiasCercanasUbicacionFija(RUN_RptListaGuarderiasCercanasUbicacionFija_DTO item)
        {
            return await _repo.RUN_RptListaGuarderiasCercanasUbicacionFija(item);
        }

        public async Task<List<RUN_CapacidadxSala_Crear_Response_DTO>> RUN_CapacidadxSala_Crear(RUN_CapacidadxSala_Crear_DTO item)
        {
            return await _repo.RUN_CapacidadxSala_Crear(item);
        }

        public async Task<List<RUN_CapacidadSala_Actualizar_Response_DTO>> RUN_CapacidadSala_Actualizar(RUN_CapacidadSala_Actualizar_DTO item)
        {
            return await _repo.RUN_CapacidadSala_Actualizar(item);
        }

        public async Task<bool> RUN_MigraCapacidad_Cargar(List<RUN_MigraCapacidadDTO> lista)
        {
            return await _repo.RUN_MigraCapacidad_Cargar(lista);
        }

        public async Task<List<RUN_RptListaReubicarMenores_Response_DTO>> RUN_RptListaReubicarMenores(RUN_RptListaReubicarMenores_DTO item)
        {
            return await _repo.RUN_RptListaReubicarMenores(item);
        }

        public async Task<List<RUN_RptListaReubicarMenores_Response_DTO>> RUN_RptListaReubicarMenores_LatLon(RUN_RptListaReubicarMenores_LatLon_DTO item)
        {
            return await _repo.RUN_RptListaReubicarMenores_LatLon(item);
        }

    }
}
