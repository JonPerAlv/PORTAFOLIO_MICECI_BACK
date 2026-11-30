using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Model;
using MIG.Utility;

namespace MIG.BLL.Servicios
{
    public class VAC_CatalogosService : IVAC_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;
        private static readonly TimeSpan DefaultCatalogTtl = TimeSpan.FromMinutes(60);

        private readonly IGenericRepository<VAC_CatEnfermedades> _repoVAC_CatEnfermedades;
        private readonly IGenericRepository<VAC_CatMotivosJustificaciones> _repoVAC_CatMotivosJustificaciones;
        private readonly IGenericRepository<VAC_CatPeriodoInvernal> _repoVAC_CatPeriodoInvernal;
        private readonly IGenericRepository<VAC_CatReactivo> _repoVAC_CatReactivo;

        public VAC_CatalogosService(
            IMapper mapper,
            IGenericRepository<VAC_CatEnfermedades> repoVAC_CatEnfermedades,
            IGenericRepository<VAC_CatMotivosJustificaciones> repoVAC_CatMotivosJustificaciones,
            IGenericRepository<VAC_CatPeriodoInvernal> repoVAC_CatPeriodoInvernal,
            IGenericRepository<VAC_CatReactivo> repoVAC_CatReactivo,
            ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoVAC_CatEnfermedades = repoVAC_CatEnfermedades;
            _repoVAC_CatMotivosJustificaciones = repoVAC_CatMotivosJustificaciones;
            _repoVAC_CatPeriodoInvernal = repoVAC_CatPeriodoInvernal;
            _repoVAC_CatReactivo = repoVAC_CatReactivo;
        }

        // =========================================================================
        // 1. VAC_CatEnfermedades
        // =========================================================================
        public async Task<bool> Editar_VAC_CatEnfermedades(VAC_CatEnfermedadesDTO item)
        {
            try
            {
                var elementoOriginal = await _repoVAC_CatEnfermedades.Obtener(c => c.iCveEnfermedad == item.iCveEnfermedad);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescEnfermedad = item.cDescEnfermedad;
                    await _repoVAC_CatEnfermedades.Editar(elementoOriginal);
                    _cache?.Remove("Leer_VAC_CatEnfermedades");
                    _cache?.Remove("Leer_VAC_CatEnfermedades_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<VAC_CatEnfermedadesDTO>> Leer_VAC_CatEnfermedades()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatEnfermedades", async () =>
                    {
                        var qry = await _repoVAC_CatEnfermedades.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatEnfermedadesDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatEnfermedades.Consultar();
                return _mapper.Map<List<VAC_CatEnfermedadesDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<VAC_CatEnfermedadesDTO>> Leer_VAC_CatEnfermedades_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatEnfermedades_Activo", async () =>
                    {
                        var qry = await _repoVAC_CatEnfermedades.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatEnfermedadesDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatEnfermedades.Consultar();
                return _mapper.Map<List<VAC_CatEnfermedadesDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_VAC_CatEnfermedades(VAC_CatEnfermedadesDTO item)
        {
            try
            {
                VAC_CatEnfermedades regIn = new VAC_CatEnfermedades();
                regIn.cDescEnfermedad = item.cDescEnfermedad;
                await _repoVAC_CatEnfermedades.Crear(regIn);
                _cache?.Remove("Leer_VAC_CatEnfermedades");
                _cache?.Remove("Leer_VAC_CatEnfermedades_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 2. VAC_CatMotivosJustificaciones
        // =========================================================================
        public async Task<bool> Editar_VAC_CatMotivosJustificaciones(VAC_CatMotivosJustificacionesDTO item)
        {
            try
            {
                var elementoOriginal = await _repoVAC_CatMotivosJustificaciones.Obtener(c => c.iCveMotivo == item.iCveMotivo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cMotivo = item.cMotivo;
                    await _repoVAC_CatMotivosJustificaciones.Editar(elementoOriginal);
                    _cache?.Remove("Leer_VAC_CatMotivosJustificaciones");
                    _cache?.Remove("Leer_VAC_CatMotivosJustificaciones_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<VAC_CatMotivosJustificacionesDTO>> Leer_VAC_CatMotivosJustificaciones()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatMotivosJustificaciones", async () =>
                    {
                        var qry = await _repoVAC_CatMotivosJustificaciones.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatMotivosJustificacionesDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatMotivosJustificaciones.Consultar();
                return _mapper.Map<List<VAC_CatMotivosJustificacionesDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<VAC_CatMotivosJustificacionesDTO>> Leer_VAC_CatMotivosJustificaciones_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatMotivosJustificaciones_Activo", async () =>
                    {
                        var qry = await _repoVAC_CatMotivosJustificaciones.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatMotivosJustificacionesDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatMotivosJustificaciones.Consultar();
                return _mapper.Map<List<VAC_CatMotivosJustificacionesDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_VAC_CatMotivosJustificaciones(VAC_CatMotivosJustificacionesDTO item)
        {
            try
            {
                VAC_CatMotivosJustificaciones regIn = new VAC_CatMotivosJustificaciones();
                regIn.cMotivo = item.cMotivo;
                await _repoVAC_CatMotivosJustificaciones.Crear(regIn);
                _cache?.Remove("Leer_VAC_CatMotivosJustificaciones");
                _cache?.Remove("Leer_VAC_CatMotivosJustificaciones_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 3. VAC_CatPeriodoInvernal
        // =========================================================================
        public async Task<bool> Editar_VAC_CatPeriodoInvernal(VAC_CatPeriodoInvernalDTO item)
        {
            try
            {
                var elementoOriginal = await _repoVAC_CatPeriodoInvernal.Obtener(c => c.iCvePeriodo == item.iCvePeriodo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iAnio = item.iAnio;
                    elementoOriginal.dFechaInicio = item.dFechaInicio;
                    elementoOriginal.dFechaFin = item.dFechaFin;
                    elementoOriginal.cObservaciones = item.cObservaciones;
                    await _repoVAC_CatPeriodoInvernal.Editar(elementoOriginal);
                    _cache?.Remove("Leer_VAC_CatPeriodoInvernal");
                    _cache?.Remove("Leer_VAC_CatPeriodoInvernal_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<VAC_CatPeriodoInvernalDTO>> Leer_VAC_CatPeriodoInvernal()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatPeriodoInvernal", async () =>
                    {
                        var qry = await _repoVAC_CatPeriodoInvernal.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatPeriodoInvernalDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatPeriodoInvernal.Consultar();
                return _mapper.Map<List<VAC_CatPeriodoInvernalDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<VAC_CatPeriodoInvernalDTO>> Leer_VAC_CatPeriodoInvernal_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatPeriodoInvernal_Activo", async () =>
                    {
                        var qry = await _repoVAC_CatPeriodoInvernal.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatPeriodoInvernalDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatPeriodoInvernal.Consultar();
                return _mapper.Map<List<VAC_CatPeriodoInvernalDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_VAC_CatPeriodoInvernal(VAC_CatPeriodoInvernalDTO item)
        {
            try
            {
                VAC_CatPeriodoInvernal regIn = new VAC_CatPeriodoInvernal();
                regIn.iAnio = item.iAnio;
                regIn.dFechaInicio = item.dFechaInicio;
                regIn.dFechaFin = item.dFechaFin;
                regIn.cObservaciones = item.cObservaciones;
                await _repoVAC_CatPeriodoInvernal.Crear(regIn);
                _cache?.Remove("Leer_VAC_CatPeriodoInvernal");
                _cache?.Remove("Leer_VAC_CatPeriodoInvernal_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 4. VAC_CatReactivo
        // =========================================================================
        public async Task<bool> Editar_VAC_CatReactivo(VAC_CatReactivoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoVAC_CatReactivo.Obtener(c => c.iCveReactivo == item.iCveReactivo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cNombre = item.cNombre;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    await _repoVAC_CatReactivo.Editar(elementoOriginal);
                    _cache?.Remove("Leer_VAC_CatReactivo");
                    _cache?.Remove("Leer_VAC_CatReactivo_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<VAC_CatReactivoDTO>> Leer_VAC_CatReactivo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatReactivo", async () =>
                    {
                        var qry = await _repoVAC_CatReactivo.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatReactivoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatReactivo.Consultar();
                return _mapper.Map<List<VAC_CatReactivoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<VAC_CatReactivoDTO>> Leer_VAC_CatReactivo_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_VAC_CatReactivo_Activo", async () =>
                    {
                        var qry = await _repoVAC_CatReactivo.Consultar();
                        var resultado = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<VAC_CatReactivoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoVAC_CatReactivo.Consultar();
                return _mapper.Map<List<VAC_CatReactivoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_VAC_CatReactivo(VAC_CatReactivoDTO item)
        {
            try
            {
                VAC_CatReactivo regIn = new VAC_CatReactivo();
                regIn.cNombre = item.cNombre;
                regIn.cDescripcion = item.cDescripcion;
                await _repoVAC_CatReactivo.Crear(regIn);
                _cache?.Remove("Leer_VAC_CatReactivo");
                _cache?.Remove("Leer_VAC_CatReactivo_Activo");
                return true;
            }
            catch { throw; }
        }
    }
}

