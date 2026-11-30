using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IRUNRepository
    {
        Task<bool> RUN_CapacidadUnidad_EliminarTodo(RUN_CapacidadUnidad_EliminarTodo_DTO item);
        Task<List<RUN_Capacidad_LeerPorDelegacion_Response_DTO>> RUN_Capacidad_LeerPorDelegacion(RUN_Capacidad_LeerPorDelegacion_DTO item);
        Task<bool> RUN_PreparaInformacion();
        Task<List<RUN_CapacidadxSala_Actualizar_Response_DTO>> RUN_CapacidadxSala_Actualizar(RUN_CapacidadxSala_Actualizar_DTO item);
        Task<List<RUN_CapacidadSala_Eliminar_Response_DTO>> RUN_CapacidadSala_Eliminar(RUN_CapacidadSala_Eliminar_DTO item);
        Task<List<RUN_CapacidadSala_Crear_Response_DTO>> RUN_CapacidadSala_Crear(RUN_CapacidadSala_Crear_DTO item);
        Task<List<RUN_Capacidad_LeerPorUnidad_Response_DTO>> RUN_Capacidad_LeerPorUnidad(RUN_Capacidad_LeerPorUnidad_DTO item);
        Task<List<RUN_Capacidad_LeerLista_Response_DTO>> RUN_Capacidad_LeerLista();
        Task<List<RUN_CapacidadxSala_Eliminar_Response_DTO>> RUN_CapacidadxSala_Eliminar(RUN_CapacidadxSala_Eliminar_DTO item);
        Task<List<RUN_RptListaGuarderiasCercanas_Response_DTO>> RUN_RptListaGuarderiasCercanas(RUN_RptListaGuarderiasCercanas_DTO item);
        Task<List<RUN_CapacidadxSala_Leer_Response_DTO>> RUN_CapacidadxSala_Leer(RUN_CapacidadxSala_Leer_DTO item);
        Task<List<RUN_CapacidadSala_Leer_Response_DTO>> RUN_CapacidadSala_Leer(RUN_CapacidadSala_Leer_DTO item);
        Task<List<RUN_RptListaGuarderiasCercanas_Response_DTO>> RUN_RptListaGuarderiasCercanasUbicacionFija(RUN_RptListaGuarderiasCercanasUbicacionFija_DTO item);
        Task<List<RUN_CapacidadxSala_Crear_Response_DTO>> RUN_CapacidadxSala_Crear(RUN_CapacidadxSala_Crear_DTO item);
        Task<List<RUN_CapacidadSala_Actualizar_Response_DTO>> RUN_CapacidadSala_Actualizar(RUN_CapacidadSala_Actualizar_DTO item);
        Task<bool> RUN_MigraCapacidad_Cargar(List<RUN_MigraCapacidadDTO> lista);
        Task<List<RUN_RptListaReubicarMenores_Response_DTO>> RUN_RptListaReubicarMenores(RUN_RptListaReubicarMenores_DTO item);
        Task<List<RUN_RptListaReubicarMenores_Response_DTO>> RUN_RptListaReubicarMenores_LatLon(RUN_RptListaReubicarMenores_LatLon_DTO item);
    }
}
