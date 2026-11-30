using MIG.Utility;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Model;

namespace MIG.BLL.Servicios
{
    public class SIMS_CatalogosService : ISIMS_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;

        private readonly IGenericRepository<SIMS_CatBrigadas> _repoSIMS_CatBrigadas;
        private readonly IGenericRepository<SIMS_CatCalificacionEvaluacionGeneral> _repoSIMS_CatCalificacionEvaluacionGeneral;
        private readonly IGenericRepository<SIMS_CatEquipoUtilizado> _repoSIMS_CatEquipoUtilizado;
        private readonly IGenericRepository<SIMS_CatEvaluacionGeneral> _repoSIMS_CatEvaluacionGeneral;
        private readonly IGenericRepository<SIMS_CatHipotesisPlanteada> _repoSIMS_CatHipotesisPlanteada;
        private readonly IGenericRepository<SIMS_CatInstitucionApoyo> _repoSIMS_CatInstitucionApoyo;
        private readonly IGenericRepository<SIMS_CatMotivoSinSimulacro> _repoSIMS_CatMotivoSinSimulacro;
        private readonly IGenericRepository<SIMS_CatParticipantesAutoridades> _repoSIMS_CatParticipantesAutoridades;
        private readonly IGenericRepository<SIMS_CatPersonalEvacuado> _repoSIMS_CatPersonalEvacuado;
        private readonly IGenericRepository<SIMS_CatSIAlertamiento> _repoSIMS_CatSIAlertamiento;
        private readonly IGenericRepository<SIMS_CatSimulacroGabinete> _repoSIMS_CatSimulacroGabinete;
        private readonly IGenericRepository<SIMS_CatTipoEvacuacion> _repoSIMS_CatTipoEvacuacion;
        private readonly IGenericRepository<SIMS_CatTipoParticipacion> _repoSIMS_CatTipoParticipacion;

        private static readonly TimeSpan DefaultCatalogTtl = TimeSpan.FromMinutes(60);

        public SIMS_CatalogosService(
            IMapper mapper,
            IGenericRepository<SIMS_CatBrigadas> repoSIMS_CatBrigadas,
            IGenericRepository<SIMS_CatCalificacionEvaluacionGeneral> repoSIMS_CatCalificacionEvaluacionGeneral,
            IGenericRepository<SIMS_CatEquipoUtilizado> repoSIMS_CatEquipoUtilizado,
            IGenericRepository<SIMS_CatEvaluacionGeneral> repoSIMS_CatEvaluacionGeneral,
            IGenericRepository<SIMS_CatHipotesisPlanteada> repoSIMS_CatHipotesisPlanteada,
            IGenericRepository<SIMS_CatInstitucionApoyo> repoSIMS_CatInstitucionApoyo,
            IGenericRepository<SIMS_CatMotivoSinSimulacro> repoSIMS_CatMotivoSinSimulacro,
            IGenericRepository<SIMS_CatParticipantesAutoridades> repoSIMS_CatParticipantesAutoridades,
            IGenericRepository<SIMS_CatPersonalEvacuado> repoSIMS_CatPersonalEvacuado,
            IGenericRepository<SIMS_CatSIAlertamiento> repoSIMS_CatSIAlertamiento,
            IGenericRepository<SIMS_CatSimulacroGabinete> repoSIMS_CatSimulacroGabinete,
            IGenericRepository<SIMS_CatTipoEvacuacion> repoSIMS_CatTipoEvacuacion,
            IGenericRepository<SIMS_CatTipoParticipacion> repoSIMS_CatTipoParticipacion,
            ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoSIMS_CatBrigadas = repoSIMS_CatBrigadas;
            _repoSIMS_CatCalificacionEvaluacionGeneral = repoSIMS_CatCalificacionEvaluacionGeneral;
            _repoSIMS_CatEquipoUtilizado = repoSIMS_CatEquipoUtilizado;
            _repoSIMS_CatEvaluacionGeneral = repoSIMS_CatEvaluacionGeneral;
            _repoSIMS_CatHipotesisPlanteada = repoSIMS_CatHipotesisPlanteada;
            _repoSIMS_CatInstitucionApoyo = repoSIMS_CatInstitucionApoyo;
            _repoSIMS_CatMotivoSinSimulacro = repoSIMS_CatMotivoSinSimulacro;
            _repoSIMS_CatParticipantesAutoridades = repoSIMS_CatParticipantesAutoridades;
            _repoSIMS_CatPersonalEvacuado = repoSIMS_CatPersonalEvacuado;
            _repoSIMS_CatSIAlertamiento = repoSIMS_CatSIAlertamiento;
            _repoSIMS_CatSimulacroGabinete = repoSIMS_CatSimulacroGabinete;
            _repoSIMS_CatTipoEvacuacion = repoSIMS_CatTipoEvacuacion;
            _repoSIMS_CatTipoParticipacion = repoSIMS_CatTipoParticipacion;
        }

        // =========================================================================
        // 1. SIMS_CatBrigadas
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatBrigadas(SIMS_CatBrigadasDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatBrigadas.Obtener(c => c.iCveSIMS_CatBrigadas == item.iCveSIMS_CatBrigadas);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatBrigadas.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatBrigadas");
                    _cache?.Remove("Leer_SIMS_CatBrigadas_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatBrigadasDTO>> Leer_SIMS_CatBrigadas()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatBrigadas", async () =>
                    {
                        var qry = await _repoSIMS_CatBrigadas.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatBrigadasDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatBrigadas.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatBrigadasDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatBrigadasDTO>> Leer_SIMS_CatBrigadas_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatBrigadas_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatBrigadas.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatBrigadasDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatBrigadas.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatBrigadasDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatBrigadas(SIMS_CatBrigadasDTO item)
        {
            try
            {
                SIMS_CatBrigadas regIn = new SIMS_CatBrigadas();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatBrigadas.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatBrigadas");
                _cache?.Remove("Leer_SIMS_CatBrigadas_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 2. SIMS_CatCalificacionEvaluacionGeneral
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatCalificacionEvaluacionGeneral(SIMS_CatCalificacionEvaluacionGeneralDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatCalificacionEvaluacionGeneral.Obtener(c => c.iCveSIMS_CalificacionEvaluacionGeneral == item.iCveSIMS_CalificacionEvaluacionGeneral);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatCalificacionEvaluacionGeneral.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatCalificacionEvaluacionGeneral");
                    _cache?.Remove("Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatCalificacionEvaluacionGeneralDTO>> Leer_SIMS_CatCalificacionEvaluacionGeneral()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatCalificacionEvaluacionGeneral", async () =>
                    {
                        var qry = await _repoSIMS_CatCalificacionEvaluacionGeneral.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatCalificacionEvaluacionGeneralDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatCalificacionEvaluacionGeneral.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatCalificacionEvaluacionGeneralDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatCalificacionEvaluacionGeneralDTO>> Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatCalificacionEvaluacionGeneral.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatCalificacionEvaluacionGeneralDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatCalificacionEvaluacionGeneral.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatCalificacionEvaluacionGeneralDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatCalificacionEvaluacionGeneral(SIMS_CatCalificacionEvaluacionGeneralDTO item)
        {
            try
            {
                SIMS_CatCalificacionEvaluacionGeneral regIn = new SIMS_CatCalificacionEvaluacionGeneral();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatCalificacionEvaluacionGeneral.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatCalificacionEvaluacionGeneral");
                _cache?.Remove("Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 3. SIMS_CatEquipoUtilizado
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatEquipoUtilizado(SIMS_CatEquipoUtilizadoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatEquipoUtilizado.Obtener(c => c.iCveSIMS_CatEquipoUtlizado == item.iCveSIMS_CatEquipoUtlizado);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.bInstaladoSenalizado = item.bInstaladoSenalizado;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatEquipoUtilizado.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatEquipoUtilizado");
                    _cache?.Remove("Leer_SIMS_CatEquipoUtilizado_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatEquipoUtilizadoDTO>> Leer_SIMS_CatEquipoUtilizado()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatEquipoUtilizado", async () =>
                    {
                        var qry = await _repoSIMS_CatEquipoUtilizado.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatEquipoUtilizadoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatEquipoUtilizado.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatEquipoUtilizadoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatEquipoUtilizadoDTO>> Leer_SIMS_CatEquipoUtilizado_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatEquipoUtilizado_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatEquipoUtilizado.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatEquipoUtilizadoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatEquipoUtilizado.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatEquipoUtilizadoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatEquipoUtilizado(SIMS_CatEquipoUtilizadoDTO item)
        {
            try
            {
                SIMS_CatEquipoUtilizado regIn = new SIMS_CatEquipoUtilizado();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.bInstaladoSenalizado = item.bInstaladoSenalizado;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatEquipoUtilizado.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatEquipoUtilizado");
                _cache?.Remove("Leer_SIMS_CatEquipoUtilizado_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 4. SIMS_CatEvaluacionGeneral
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatEvaluacionGeneral(SIMS_CatEvaluacionGeneralDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatEvaluacionGeneral.Obtener(c => c.iCveSIMS_CatEvaluacionGeneral == item.iCveSIMS_CatEvaluacionGeneral);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iValor = item.iValor;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatEvaluacionGeneral.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatEvaluacionGeneral");
                    _cache?.Remove("Leer_SIMS_CatEvaluacionGeneral_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatEvaluacionGeneralDTO>> Leer_SIMS_CatEvaluacionGeneral()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatEvaluacionGeneral", async () =>
                    {
                        var qry = await _repoSIMS_CatEvaluacionGeneral.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatEvaluacionGeneralDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatEvaluacionGeneral.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatEvaluacionGeneralDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatEvaluacionGeneralDTO>> Leer_SIMS_CatEvaluacionGeneral_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatEvaluacionGeneral_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatEvaluacionGeneral.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatEvaluacionGeneralDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatEvaluacionGeneral.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatEvaluacionGeneralDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatEvaluacionGeneral(SIMS_CatEvaluacionGeneralDTO item)
        {
            try
            {
                SIMS_CatEvaluacionGeneral regIn = new SIMS_CatEvaluacionGeneral();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.iValor = item.iValor;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatEvaluacionGeneral.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatEvaluacionGeneral");
                _cache?.Remove("Leer_SIMS_CatEvaluacionGeneral_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 5. SIMS_CatHipotesisPlanteada
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatHipotesisPlanteada(SIMS_CatHipotesisPlanteadaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatHipotesisPlanteada.Obtener(c => c.iCveSIMS_CatHipotesisPlanteada == item.iCveSIMS_CatHipotesisPlanteada);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iOrdenLista = item.iOrdenLista;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatHipotesisPlanteada.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatHipotesisPlanteada");
                    _cache?.Remove("Leer_SIMS_CatHipotesisPlanteada_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatHipotesisPlanteadaDTO>> Leer_SIMS_CatHipotesisPlanteada()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatHipotesisPlanteada", async () =>
                    {
                        var qry = await _repoSIMS_CatHipotesisPlanteada.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatHipotesisPlanteadaDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatHipotesisPlanteada.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatHipotesisPlanteadaDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatHipotesisPlanteadaDTO>> Leer_SIMS_CatHipotesisPlanteada_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatHipotesisPlanteada_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatHipotesisPlanteada.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatHipotesisPlanteadaDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatHipotesisPlanteada.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatHipotesisPlanteadaDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatHipotesisPlanteada(SIMS_CatHipotesisPlanteadaDTO item)
        {
            try
            {
                SIMS_CatHipotesisPlanteada regIn = new SIMS_CatHipotesisPlanteada();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.iOrdenLista = item.iOrdenLista;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatHipotesisPlanteada.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatHipotesisPlanteada");
                _cache?.Remove("Leer_SIMS_CatHipotesisPlanteada_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 6. SIMS_CatInstitucionApoyo
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatInstitucionApoyo(SIMS_CatInstitucionApoyoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatInstitucionApoyo.Obtener(c => c.iCveSIMS_CatInstitucionApoyo == item.iCveSIMS_CatInstitucionApoyo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatInstitucionApoyo.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatInstitucionApoyo");
                    _cache?.Remove("Leer_SIMS_CatInstitucionApoyo_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatInstitucionApoyoDTO>> Leer_SIMS_CatInstitucionApoyo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatInstitucionApoyo", async () =>
                    {
                        var qry = await _repoSIMS_CatInstitucionApoyo.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatInstitucionApoyoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatInstitucionApoyo.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatInstitucionApoyoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatInstitucionApoyoDTO>> Leer_SIMS_CatInstitucionApoyo_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatInstitucionApoyo_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatInstitucionApoyo.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatInstitucionApoyoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatInstitucionApoyo.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatInstitucionApoyoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatInstitucionApoyo(SIMS_CatInstitucionApoyoDTO item)
        {
            try
            {
                SIMS_CatInstitucionApoyo regIn = new SIMS_CatInstitucionApoyo();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatInstitucionApoyo.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatInstitucionApoyo");
                _cache?.Remove("Leer_SIMS_CatInstitucionApoyo_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 7. SIMS_CatMotivoSinSimulacro
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatMotivoSinSimulacro(SIMS_CatMotivoSinSimulacroDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatMotivoSinSimulacro.Obtener(c => c.iCveSIMS_CatMotivoSinSimulacro == item.iCveSIMS_CatMotivoSinSimulacro);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatMotivoSinSimulacro.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatMotivoSinSimulacro");
                    _cache?.Remove("Leer_SIMS_CatMotivoSinSimulacro_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatMotivoSinSimulacroDTO>> Leer_SIMS_CatMotivoSinSimulacro()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatMotivoSinSimulacro", async () =>
                    {
                        var qry = await _repoSIMS_CatMotivoSinSimulacro.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatMotivoSinSimulacroDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatMotivoSinSimulacro.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatMotivoSinSimulacroDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatMotivoSinSimulacroDTO>> Leer_SIMS_CatMotivoSinSimulacro_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatMotivoSinSimulacro_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatMotivoSinSimulacro.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatMotivoSinSimulacroDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatMotivoSinSimulacro.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatMotivoSinSimulacroDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatMotivoSinSimulacro(SIMS_CatMotivoSinSimulacroDTO item)
        {
            try
            {
                SIMS_CatMotivoSinSimulacro regIn = new SIMS_CatMotivoSinSimulacro();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatMotivoSinSimulacro.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatMotivoSinSimulacro");
                _cache?.Remove("Leer_SIMS_CatMotivoSinSimulacro_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 8. SIMS_CatParticipantesAutoridades
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatParticipantesAutoridades(SIMS_CatParticipantesAutoridadesDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatParticipantesAutoridades.Obtener(c => c.iCveSIMS_CatParticipantesAutoridades == item.iCveSIMS_CatParticipantesAutoridades);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatParticipantesAutoridades.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatParticipantesAutoridades");
                    _cache?.Remove("Leer_SIMS_CatParticipantesAutoridades_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatParticipantesAutoridadesDTO>> Leer_SIMS_CatParticipantesAutoridades()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatParticipantesAutoridades", async () =>
                    {
                        var qry = await _repoSIMS_CatParticipantesAutoridades.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatParticipantesAutoridadesDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatParticipantesAutoridades.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatParticipantesAutoridadesDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatParticipantesAutoridadesDTO>> Leer_SIMS_CatParticipantesAutoridades_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatParticipantesAutoridades_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatParticipantesAutoridades.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatParticipantesAutoridadesDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatParticipantesAutoridades.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatParticipantesAutoridadesDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatParticipantesAutoridades(SIMS_CatParticipantesAutoridadesDTO item)
        {
            try
            {
                SIMS_CatParticipantesAutoridades regIn = new SIMS_CatParticipantesAutoridades();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatParticipantesAutoridades.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatParticipantesAutoridades");
                _cache?.Remove("Leer_SIMS_CatParticipantesAutoridades_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 9. SIMS_CatPersonalEvacuado
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatPersonalEvacuado(SIMS_CatPersonalEvacuadoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatPersonalEvacuado.Obtener(c => c.iCveSIMS_CatPersonalEvacuado == item.iCveSIMS_CatPersonalEvacuado);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatPersonalEvacuado.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatPersonalEvacuado");
                    _cache?.Remove("Leer_SIMS_CatPersonalEvacuado_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatPersonalEvacuadoDTO>> Leer_SIMS_CatPersonalEvacuado()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatPersonalEvacuado", async () =>
                    {
                        var qry = await _repoSIMS_CatPersonalEvacuado.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatPersonalEvacuadoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatPersonalEvacuado.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatPersonalEvacuadoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatPersonalEvacuadoDTO>> Leer_SIMS_CatPersonalEvacuado_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatPersonalEvacuado_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatPersonalEvacuado.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatPersonalEvacuadoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatPersonalEvacuado.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatPersonalEvacuadoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatPersonalEvacuado(SIMS_CatPersonalEvacuadoDTO item)
        {
            try
            {
                SIMS_CatPersonalEvacuado regIn = new SIMS_CatPersonalEvacuado();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatPersonalEvacuado.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatPersonalEvacuado");
                _cache?.Remove("Leer_SIMS_CatPersonalEvacuado_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 10. SIMS_CatSIAlertamiento
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatSIAlertamiento(SIMS_CatSIAlertamientoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatSIAlertamiento.Obtener(c => c.iCveSIMS_CatSIAlertamiento == item.iCveSIMS_CatSIAlertamiento);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatSIAlertamiento.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatSIAlertamiento");
                    _cache?.Remove("Leer_SIMS_CatSIAlertamiento_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatSIAlertamientoDTO>> Leer_SIMS_CatSIAlertamiento()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatSIAlertamiento", async () =>
                    {
                        var qry = await _repoSIMS_CatSIAlertamiento.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatSIAlertamientoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatSIAlertamiento.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatSIAlertamientoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatSIAlertamientoDTO>> Leer_SIMS_CatSIAlertamiento_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatSIAlertamiento_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatSIAlertamiento.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatSIAlertamientoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatSIAlertamiento.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatSIAlertamientoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatSIAlertamiento(SIMS_CatSIAlertamientoDTO item)
        {
            try
            {
                SIMS_CatSIAlertamiento regIn = new SIMS_CatSIAlertamiento();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatSIAlertamiento.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatSIAlertamiento");
                _cache?.Remove("Leer_SIMS_CatSIAlertamiento_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 11. SIMS_CatSimulacroGabinete
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatSimulacroGabinete(SIMS_CatSimulacroGabineteDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatSimulacroGabinete.Obtener(c => c.iCveSIMS_CatSimulacroGabinete == item.iCveSIMS_CatSimulacroGabinete);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatSimulacroGabinete.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatSimulacroGabinete");
                    _cache?.Remove("Leer_SIMS_CatSimulacroGabinete_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatSimulacroGabineteDTO>> Leer_SIMS_CatSimulacroGabinete()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatSimulacroGabinete", async () =>
                    {
                        var qry = await _repoSIMS_CatSimulacroGabinete.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatSimulacroGabineteDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatSimulacroGabinete.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatSimulacroGabineteDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatSimulacroGabineteDTO>> Leer_SIMS_CatSimulacroGabinete_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatSimulacroGabinete_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatSimulacroGabinete.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatSimulacroGabineteDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatSimulacroGabinete.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatSimulacroGabineteDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatSimulacroGabinete(SIMS_CatSimulacroGabineteDTO item)
        {
            try
            {
                SIMS_CatSimulacroGabinete regIn = new SIMS_CatSimulacroGabinete();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatSimulacroGabinete.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatSimulacroGabinete");
                _cache?.Remove("Leer_SIMS_CatSimulacroGabinete_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 12. SIMS_CatTipoEvacuacion
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatTipoEvacuacion(SIMS_CatTipoEvacuacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatTipoEvacuacion.Obtener(c => c.iCveSIMS_CatTipoEvacuacion == item.iCveSIMS_CatTipoEvacuacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescrpcion = item.cDescrpcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatTipoEvacuacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatTipoEvacuacion");
                    _cache?.Remove("Leer_SIMS_CatTipoEvacuacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatTipoEvacuacionDTO>> Leer_SIMS_CatTipoEvacuacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatTipoEvacuacion", async () =>
                    {
                        var qry = await _repoSIMS_CatTipoEvacuacion.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatTipoEvacuacionDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatTipoEvacuacion.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatTipoEvacuacionDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatTipoEvacuacionDTO>> Leer_SIMS_CatTipoEvacuacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatTipoEvacuacion_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatTipoEvacuacion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatTipoEvacuacionDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatTipoEvacuacion.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatTipoEvacuacionDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatTipoEvacuacion(SIMS_CatTipoEvacuacionDTO item)
        {
            try
            {
                SIMS_CatTipoEvacuacion regIn = new SIMS_CatTipoEvacuacion();
                regIn.cDescrpcion = item.cDescrpcion;
                regIn.bActivo = item.bActivo;
                regIn.cDescripcion = item.cDescripcion;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatTipoEvacuacion.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatTipoEvacuacion");
                _cache?.Remove("Leer_SIMS_CatTipoEvacuacion_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 13. SIMS_CatTipoParticipacion
        // =========================================================================
        public async Task<bool> Editar_SIMS_CatTipoParticipacion(SIMS_CatTipoParticipacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIMS_CatTipoParticipacion.Obtener(c => c.iCveSIMS_CatTipoParticipacion == item.iCveSIMS_CatTipoParticipacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoSIMS_CatTipoParticipacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIMS_CatTipoParticipacion");
                    _cache?.Remove("Leer_SIMS_CatTipoParticipacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIMS_CatTipoParticipacionDTO>> Leer_SIMS_CatTipoParticipacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatTipoParticipacion", async () =>
                    {
                        var qry = await _repoSIMS_CatTipoParticipacion.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIMS_CatTipoParticipacionDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatTipoParticipacion.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().ToListAsync();
                return _mapper.Map<List<SIMS_CatTipoParticipacionDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<List<SIMS_CatTipoParticipacionDTO>> Leer_SIMS_CatTipoParticipacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIMS_CatTipoParticipacion_Activo", async () =>
                    {
                        var qry = await _repoSIMS_CatTipoParticipacion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIMS_CatTipoParticipacionDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIMS_CatTipoParticipacion.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIMS_CatTipoParticipacionDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIMS_CatTipoParticipacion(SIMS_CatTipoParticipacionDTO item)
        {
            try
            {
                SIMS_CatTipoParticipacion regIn = new SIMS_CatTipoParticipacion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoSIMS_CatTipoParticipacion.Crear(regIn);
                _cache?.Remove("Leer_SIMS_CatTipoParticipacion");
                _cache?.Remove("Leer_SIMS_CatTipoParticipacion_Activo");
                return true;
            }
            catch { throw; }
        }
    }
}
