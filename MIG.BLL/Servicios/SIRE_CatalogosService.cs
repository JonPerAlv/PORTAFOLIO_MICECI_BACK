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
    public class SIRE_CatalogosService : ISIRE_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;
        private static readonly TimeSpan DefaultCatalogTtl = TimeSpan.FromMinutes(60);

        private readonly IGenericRepository<SIRE_CatEstatusFirma> _repoSIRE_CatEstatusFirma;
        private readonly IGenericRepository<SIRE_CatEstatusGeneral> _repoSIRE_CatEstatusGeneral;
        private readonly IGenericRepository<SIRE_CatEstatusRegistro> _repoSIRE_CatEstatusRegistro;
        private readonly IGenericRepository<SIRE_CatPeriodosProgramacion> _repoSIRE_CatPeriodosProgramacion;
        private readonly IGenericRepository<SIRE_CatTipoObservador> _repoSIRE_CatTipoObservador;
        private readonly IGenericRepository<SIRE_CatTipoRegistroRiesgo> _repoSIRE_CatTipoRegistroRiesgo;
        private readonly IGenericRepository<SIRE_CatTipoRiesgo> _repoSIRE_CatTipoRiesgo;

        public SIRE_CatalogosService(
            IMapper mapper,
            IGenericRepository<SIRE_CatEstatusFirma> repoSIRE_CatEstatusFirma,
            IGenericRepository<SIRE_CatEstatusGeneral> repoSIRE_CatEstatusGeneral,
            IGenericRepository<SIRE_CatEstatusRegistro> repoSIRE_CatEstatusRegistro,
            IGenericRepository<SIRE_CatPeriodosProgramacion> repoSIRE_CatPeriodosProgramacion,
            IGenericRepository<SIRE_CatTipoObservador> repoSIRE_CatTipoObservador,
            IGenericRepository<SIRE_CatTipoRegistroRiesgo> repoSIRE_CatTipoRegistroRiesgo,
            IGenericRepository<SIRE_CatTipoRiesgo> repoSIRE_CatTipoRiesgo,
            ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoSIRE_CatEstatusFirma = repoSIRE_CatEstatusFirma;
            _repoSIRE_CatEstatusGeneral = repoSIRE_CatEstatusGeneral;
            _repoSIRE_CatEstatusRegistro = repoSIRE_CatEstatusRegistro;
            _repoSIRE_CatPeriodosProgramacion = repoSIRE_CatPeriodosProgramacion;
            _repoSIRE_CatTipoObservador = repoSIRE_CatTipoObservador;
            _repoSIRE_CatTipoRegistroRiesgo = repoSIRE_CatTipoRegistroRiesgo;
            _repoSIRE_CatTipoRiesgo = repoSIRE_CatTipoRiesgo;
        }

        // =========================================================================
        // 1. SIRE_CatEstatusFirma
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatEstatusFirma(SIRE_CatEstatusFirmaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatEstatusFirma.Obtener(c => c.iCveEstatus == item.iCveEstatus);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescEstatusFirma = item.cDescEstatusFirma;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoSIRE_CatEstatusFirma.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatEstatusFirma");
                    _cache?.Remove("Leer_SIRE_CatEstatusFirma_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatEstatusFirmaDTO>> Leer_SIRE_CatEstatusFirma()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatEstatusFirma", async () =>
                    {
                        var qry = await _repoSIRE_CatEstatusFirma.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatEstatusFirmaDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatEstatusFirma.Consultar();
                return _mapper.Map<List<SIRE_CatEstatusFirmaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatEstatusFirmaDTO>> Leer_SIRE_CatEstatusFirma_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatEstatusFirma_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatEstatusFirma.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatEstatusFirmaDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatEstatusFirma.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatEstatusFirmaDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatEstatusFirma(SIRE_CatEstatusFirmaDTO item)
        {
            try
            {
                SIRE_CatEstatusFirma regIn = new SIRE_CatEstatusFirma();
                regIn.cDescEstatusFirma = item.cDescEstatusFirma;
                regIn.bActivo = item.bActivo;
                await _repoSIRE_CatEstatusFirma.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatEstatusFirma");
                _cache?.Remove("Leer_SIRE_CatEstatusFirma_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 2. SIRE_CatEstatusGeneral
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatEstatusGeneral(SIRE_CatEstatusGeneralDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatEstatusGeneral.Obtener(c => c.iCveEstatus == item.iCveEstatus);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescEstatusGeneral = item.cDescEstatusGeneral;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoSIRE_CatEstatusGeneral.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatEstatusGeneral");
                    _cache?.Remove("Leer_SIRE_CatEstatusGeneral_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatEstatusGeneralDTO>> Leer_SIRE_CatEstatusGeneral()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatEstatusGeneral", async () =>
                    {
                        var qry = await _repoSIRE_CatEstatusGeneral.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatEstatusGeneralDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatEstatusGeneral.Consultar();
                return _mapper.Map<List<SIRE_CatEstatusGeneralDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatEstatusGeneralDTO>> Leer_SIRE_CatEstatusGeneral_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatEstatusGeneral_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatEstatusGeneral.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatEstatusGeneralDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatEstatusGeneral.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatEstatusGeneralDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatEstatusGeneral(SIRE_CatEstatusGeneralDTO item)
        {
            try
            {
                SIRE_CatEstatusGeneral regIn = new SIRE_CatEstatusGeneral();
                regIn.cDescEstatusGeneral = item.cDescEstatusGeneral;
                regIn.bActivo = item.bActivo;
                await _repoSIRE_CatEstatusGeneral.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatEstatusGeneral");
                _cache?.Remove("Leer_SIRE_CatEstatusGeneral_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 3. SIRE_CatEstatusRegistro
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatEstatusRegistro(SIRE_CatEstatusRegistroDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatEstatusRegistro.Obtener(c => c.iCveEstatus == item.iCveEstatus);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescLocal = item.cDescLocal;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoSIRE_CatEstatusRegistro.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatEstatusRegistro");
                    _cache?.Remove("Leer_SIRE_CatEstatusRegistro_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatEstatusRegistroDTO>> Leer_SIRE_CatEstatusRegistro()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatEstatusRegistro", async () =>
                    {
                        var qry = await _repoSIRE_CatEstatusRegistro.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatEstatusRegistroDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatEstatusRegistro.Consultar();
                return _mapper.Map<List<SIRE_CatEstatusRegistroDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatEstatusRegistroDTO>> Leer_SIRE_CatEstatusRegistro_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatEstatusRegistro_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatEstatusRegistro.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatEstatusRegistroDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatEstatusRegistro.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatEstatusRegistroDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatEstatusRegistro(SIRE_CatEstatusRegistroDTO item)
        {
            try
            {
                SIRE_CatEstatusRegistro regIn = new SIRE_CatEstatusRegistro();
                regIn.cDescLocal = item.cDescLocal;
                regIn.bActivo = item.bActivo;
                await _repoSIRE_CatEstatusRegistro.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatEstatusRegistro");
                _cache?.Remove("Leer_SIRE_CatEstatusRegistro_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 4. SIRE_CatPeriodosProgramacion
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatPeriodosProgramacion(SIRE_CatPeriodosProgramacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatPeriodosProgramacion.Obtener(c => c.iCveCatPeriodosProgramacion == item.iCveCatPeriodosProgramacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.dFechaInicio = item.dFechaInicio;
                    elementoOriginal.dFechaFin = item.dFechaFin;
                    elementoOriginal.dFechaExtension = item.dFechaExtension;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoSIRE_CatPeriodosProgramacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatPeriodosProgramacion");
                    _cache?.Remove("Leer_SIRE_CatPeriodosProgramacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatPeriodosProgramacionDTO>> Leer_SIRE_CatPeriodosProgramacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatPeriodosProgramacion", async () =>
                    {
                        var qry = await _repoSIRE_CatPeriodosProgramacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatPeriodosProgramacionDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatPeriodosProgramacion.Consultar();
                return _mapper.Map<List<SIRE_CatPeriodosProgramacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatPeriodosProgramacionDTO>> Leer_SIRE_CatPeriodosProgramacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatPeriodosProgramacion_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatPeriodosProgramacion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatPeriodosProgramacionDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatPeriodosProgramacion.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatPeriodosProgramacionDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatPeriodosProgramacion(SIRE_CatPeriodosProgramacionDTO item)
        {
            try
            {
                SIRE_CatPeriodosProgramacion regIn = new SIRE_CatPeriodosProgramacion();
                regIn.dFechaInicio = item.dFechaInicio;
                regIn.dFechaFin = item.dFechaFin;
                regIn.dFechaExtension = item.dFechaExtension;
                regIn.bActivo = item.bActivo;
                await _repoSIRE_CatPeriodosProgramacion.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatPeriodosProgramacion");
                _cache?.Remove("Leer_SIRE_CatPeriodosProgramacion_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 5. SIRE_CatTipoObservador
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatTipoObservador(SIRE_CatTipoObservadorDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatTipoObservador.Obtener(c => c.iCveCatTipoObservador == item.iCveCatTipoObservador);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescCatTipoObservador = item.cDescCatTipoObservador;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoSIRE_CatTipoObservador.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatTipoObservador");
                    _cache?.Remove("Leer_SIRE_CatTipoObservador_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatTipoObservadorDTO>> Leer_SIRE_CatTipoObservador()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatTipoObservador", async () =>
                    {
                        var qry = await _repoSIRE_CatTipoObservador.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatTipoObservadorDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatTipoObservador.Consultar();
                return _mapper.Map<List<SIRE_CatTipoObservadorDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatTipoObservadorDTO>> Leer_SIRE_CatTipoObservador_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatTipoObservador_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatTipoObservador.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatTipoObservadorDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatTipoObservador.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatTipoObservadorDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatTipoObservador(SIRE_CatTipoObservadorDTO item)
        {
            try
            {
                SIRE_CatTipoObservador regIn = new SIRE_CatTipoObservador();
                regIn.cDescCatTipoObservador = item.cDescCatTipoObservador;
                regIn.bActivo = item.bActivo;
                await _repoSIRE_CatTipoObservador.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatTipoObservador");
                _cache?.Remove("Leer_SIRE_CatTipoObservador_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 6. SIRE_CatTipoRegistroRiesgo
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatTipoRegistroRiesgo(SIRE_CatTipoRegistroRiesgoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatTipoRegistroRiesgo.Obtener(c => c.iCveTipoRegistroRiesgo == item.iCveTipoRegistroRiesgo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoRegistroRiesgo = item.cDescTipoRegistroRiesgo;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoSIRE_CatTipoRegistroRiesgo.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatTipoRegistroRiesgo");
                    _cache?.Remove("Leer_SIRE_CatTipoRegistroRiesgo_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatTipoRegistroRiesgoDTO>> Leer_SIRE_CatTipoRegistroRiesgo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatTipoRegistroRiesgo", async () =>
                    {
                        var qry = await _repoSIRE_CatTipoRegistroRiesgo.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatTipoRegistroRiesgoDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatTipoRegistroRiesgo.Consultar();
                return _mapper.Map<List<SIRE_CatTipoRegistroRiesgoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatTipoRegistroRiesgoDTO>> Leer_SIRE_CatTipoRegistroRiesgo_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatTipoRegistroRiesgo_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatTipoRegistroRiesgo.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatTipoRegistroRiesgoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatTipoRegistroRiesgo.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatTipoRegistroRiesgoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatTipoRegistroRiesgo(SIRE_CatTipoRegistroRiesgoDTO item)
        {
            try
            {
                SIRE_CatTipoRegistroRiesgo regIn = new SIRE_CatTipoRegistroRiesgo();
                regIn.cDescTipoRegistroRiesgo = item.cDescTipoRegistroRiesgo;
                regIn.bActivo = item.bActivo;
                await _repoSIRE_CatTipoRegistroRiesgo.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatTipoRegistroRiesgo");
                _cache?.Remove("Leer_SIRE_CatTipoRegistroRiesgo_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 7. SIRE_CatTipoRiesgo
        // =========================================================================
        public async Task<bool> Editar_SIRE_CatTipoRiesgo(SIRE_CatTipoRiesgoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoSIRE_CatTipoRiesgo.Obtener(c => c.iCveCatTipoRiesgo == item.iCveCatTipoRiesgo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoRiesgo = item.cDescTipoRiesgo;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.cImagen = item.cImagen;
                    await _repoSIRE_CatTipoRiesgo.Editar(elementoOriginal);
                    _cache?.Remove("Leer_SIRE_CatTipoRiesgo");
                    _cache?.Remove("Leer_SIRE_CatTipoRiesgo_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<SIRE_CatTipoRiesgoDTO>> Leer_SIRE_CatTipoRiesgo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatTipoRiesgo", async () =>
                    {
                        var qry = await _repoSIRE_CatTipoRiesgo.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<SIRE_CatTipoRiesgoDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatTipoRiesgo.Consultar();
                return _mapper.Map<List<SIRE_CatTipoRiesgoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<SIRE_CatTipoRiesgoDTO>> Leer_SIRE_CatTipoRiesgo_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_SIRE_CatTipoRiesgo_Activo", async () =>
                    {
                        var qry = await _repoSIRE_CatTipoRiesgo.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<SIRE_CatTipoRiesgoDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoSIRE_CatTipoRiesgo.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<SIRE_CatTipoRiesgoDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_SIRE_CatTipoRiesgo(SIRE_CatTipoRiesgoDTO item)
        {
            try
            {
                SIRE_CatTipoRiesgo regIn = new SIRE_CatTipoRiesgo();
                regIn.cDescTipoRiesgo = item.cDescTipoRiesgo;
                regIn.bActivo = item.bActivo;
                regIn.cImagen = item.cImagen;
                await _repoSIRE_CatTipoRiesgo.Crear(regIn);
                _cache?.Remove("Leer_SIRE_CatTipoRiesgo");
                _cache?.Remove("Leer_SIRE_CatTipoRiesgo_Activo");
                return true;
            }
            catch { throw; }
        }
    }
}