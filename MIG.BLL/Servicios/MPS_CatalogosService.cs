using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Model;
using MIG.Utility;

namespace MIG.BLL.Servicios
{
    public class MPS_CatalogosService : IMPS_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;
        private static readonly TimeSpan DefaultCatalogTtl = TimeSpan.FromMinutes(60);

        private readonly IGenericRepository<MPS_CatEstatusVisita> _repoMPS_CatEstatusVisita;
        private readonly IGenericRepository<MPS_CatPregunta> _repoMPS_CatPregunta;
        private readonly IGenericRepository<MPS_CatPreguntaActivas> _repoMPS_CatPreguntaActivas;
        private readonly IGenericRepository<MPS_CatSeccion> _repoMPS_CatSeccion;
        private readonly IGenericRepository<MPS_CatTipoRespuesta> _repoMPS_CatTipoRespuesta;
        private readonly IGenericRepository<MPS_CatTipoRespuestaActivas> _repoMPS_CatTipoRespuestaActivas;

        public MPS_CatalogosService(
            IMapper mapper,
            IGenericRepository<MPS_CatEstatusVisita> repoMPS_CatEstatusVisita,
            IGenericRepository<MPS_CatPregunta> repoMPS_CatPregunta,
            IGenericRepository<MPS_CatPreguntaActivas> repoMPS_CatPreguntaActivas,
            IGenericRepository<MPS_CatSeccion> repoMPS_CatSeccion,
            IGenericRepository<MPS_CatTipoRespuesta> repoMPS_CatTipoRespuesta,
            IGenericRepository<MPS_CatTipoRespuestaActivas> repoMPS_CatTipoRespuestaActivas,
            ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoMPS_CatEstatusVisita = repoMPS_CatEstatusVisita;
            _repoMPS_CatPregunta = repoMPS_CatPregunta;
            _repoMPS_CatPreguntaActivas = repoMPS_CatPreguntaActivas;
            _repoMPS_CatSeccion = repoMPS_CatSeccion;
            _repoMPS_CatTipoRespuesta = repoMPS_CatTipoRespuesta;
            _repoMPS_CatTipoRespuestaActivas = repoMPS_CatTipoRespuestaActivas;
        }

        // =========================================================================
        // 1. MPS_CatEstatusVisita
        // =========================================================================
        public async Task<bool> Editar_MPS_CatEstatusVisita(MPS_CatEstatusVisitaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoMPS_CatEstatusVisita.Obtener(c => c.iCveEstatusVisita == item.iCveEstatusVisita);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescEstatusVisita = item.cDescEstatusVisita;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoMPS_CatEstatusVisita.Editar(elementoOriginal);
                    _cache?.Remove("Leer_MPS_CatEstatusVisita");
                    _cache?.Remove("Leer_MPS_CatEstatusVisita_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<MPS_CatEstatusVisitaDTO>> Leer_MPS_CatEstatusVisita()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatEstatusVisita", async () =>
                    {
                        var qry = await _repoMPS_CatEstatusVisita.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatEstatusVisitaDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatEstatusVisita.Consultar();
                return _mapper.Map<List<MPS_CatEstatusVisitaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<MPS_CatEstatusVisitaDTO>> Leer_MPS_CatEstatusVisita_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatEstatusVisita_Activo", async () =>
                    {
                        var qry = await _repoMPS_CatEstatusVisita.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<MPS_CatEstatusVisitaDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatEstatusVisita.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<MPS_CatEstatusVisitaDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_MPS_CatEstatusVisita(MPS_CatEstatusVisitaDTO item)
        {
            try
            {
                MPS_CatEstatusVisita regIn = new MPS_CatEstatusVisita();
                regIn.cDescEstatusVisita = item.cDescEstatusVisita;
                regIn.bActivo = item.bActivo;
                await _repoMPS_CatEstatusVisita.Crear(regIn);
                _cache?.Remove("Leer_MPS_CatEstatusVisita");
                _cache?.Remove("Leer_MPS_CatEstatusVisita_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 2. MPS_CatPregunta
        // =========================================================================
        public async Task<bool> Editar_MPS_CatPregunta(MPS_CatPreguntaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoMPS_CatPregunta.Obtener(c => c.iCveRegistroPregunta == item.iCveRegistroPregunta);
                if (elementoOriginal != null)
                {
                    if (item.iCveSeccion > 0) elementoOriginal.iCveSeccion = item.iCveSeccion;
                    if (!string.IsNullOrWhiteSpace(item.cPregunta)) elementoOriginal.cPregunta = item.cPregunta;
                    elementoOriginal.cNota1 = item.cNota1;
                    elementoOriginal.cNota2 = item.cNota2;
                    if (!string.IsNullOrWhiteSpace(item.iNumeral)) elementoOriginal.iNumeral = item.iNumeral;
                    if (item.bActiva.HasValue) elementoOriginal.bActiva = item.bActiva;
                    if (!string.IsNullOrWhiteSpace(item.cPreguntaCorta)) elementoOriginal.cPreguntaCorta = item.cPreguntaCorta;
                    await _repoMPS_CatPregunta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_MPS_CatPregunta");
                    _cache?.Remove("Leer_MPS_CatPregunta_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<MPS_CatPreguntaDTO>> Leer_MPS_CatPregunta()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatPregunta", async () =>
                    {
                        var qry = await _repoMPS_CatPregunta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatPreguntaDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatPregunta.Consultar();
                return _mapper.Map<List<MPS_CatPreguntaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<MPS_CatPreguntaDTO>> Leer_MPS_CatPregunta_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatPregunta_Activo", async () =>
                    {
                        var qry = await _repoMPS_CatPregunta.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActiva == true).ToListAsync();
                        return _mapper.Map<List<MPS_CatPreguntaDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatPregunta.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActiva == true).ToListAsync();
                return _mapper.Map<List<MPS_CatPreguntaDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_MPS_CatPregunta(MPS_CatPreguntaDTO item)
        {
            try
            {
                MPS_CatPregunta regIn = new MPS_CatPregunta();
                regIn.iCveSeccion = item.iCveSeccion;
                regIn.cPregunta = item.cPregunta;
                regIn.cNota1 = item.cNota1;
                regIn.cNota2 = item.cNota2;
                regIn.iNumeral = item.iNumeral;
                regIn.bActiva = item.bActiva;
                regIn.cPreguntaCorta = item.cPreguntaCorta;
                await _repoMPS_CatPregunta.Crear(regIn);
                _cache?.Remove("Leer_MPS_CatPregunta");
                _cache?.Remove("Leer_MPS_CatPregunta_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 3. MPS_CatPreguntaActivas
        // =========================================================================
        public async Task<bool> Editar_MPS_CatPreguntaActivas(MPS_CatPreguntaActivasDTO item)
        {
            try
            {
                var elementoOriginal = await _repoMPS_CatPreguntaActivas.Obtener(c => c.iCvePreguntaActiva == item.iCvePreguntaActiva);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCveCuestionario = item.iCveCuestionario;
                    elementoOriginal.iCveRegistroPregunta = item.iCveRegistroPregunta;
                    await _repoMPS_CatPreguntaActivas.Editar(elementoOriginal);
                    _cache?.Remove("Leer_MPS_CatPreguntaActivas");
                    _cache?.Remove("Leer_MPS_CatPreguntaActivas_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<MPS_CatPreguntaActivasDTO>> Leer_MPS_CatPreguntaActivas()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatPreguntaActivas", async () =>
                    {
                        var qry = await _repoMPS_CatPreguntaActivas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatPreguntaActivasDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatPreguntaActivas.Consultar();
                return _mapper.Map<List<MPS_CatPreguntaActivasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<MPS_CatPreguntaActivasDTO>> Leer_MPS_CatPreguntaActivas_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatPreguntaActivas_Activo", async () =>
                    {
                        var qry = await _repoMPS_CatPreguntaActivas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatPreguntaActivasDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatPreguntaActivas.Consultar();
                return _mapper.Map<List<MPS_CatPreguntaActivasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_MPS_CatPreguntaActivas(MPS_CatPreguntaActivasDTO item)
        {
            try
            {
                MPS_CatPreguntaActivas regIn = new MPS_CatPreguntaActivas();
                regIn.iCveCuestionario = item.iCveCuestionario;
                regIn.iCveRegistroPregunta = item.iCveRegistroPregunta;
                await _repoMPS_CatPreguntaActivas.Crear(regIn);
                _cache?.Remove("Leer_MPS_CatPreguntaActivas");
                _cache?.Remove("Leer_MPS_CatPreguntaActivas_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 4. MPS_CatSeccion
        // =========================================================================
        public async Task<bool> Editar_MPS_CatSeccion(MPS_CatSeccionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoMPS_CatSeccion.Obtener(c => c.iCveSeccion == item.iCveSeccion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cSeccionNumeral = item.cSeccionNumeral;
                    elementoOriginal.cSeccionTitulo = item.cSeccionTitulo;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iOrden = item.iOrden;
                    await _repoMPS_CatSeccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_MPS_CatSeccion");
                    _cache?.Remove("Leer_MPS_CatSeccion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<MPS_CatSeccionDTO>> Leer_MPS_CatSeccion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatSeccion", async () =>
                    {
                        var qry = await _repoMPS_CatSeccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatSeccionDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatSeccion.Consultar();
                return _mapper.Map<List<MPS_CatSeccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<MPS_CatSeccionDTO>> Leer_MPS_CatSeccion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatSeccion_Activo", async () =>
                    {
                        var qry = await _repoMPS_CatSeccion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<MPS_CatSeccionDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatSeccion.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<MPS_CatSeccionDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_MPS_CatSeccion(MPS_CatSeccionDTO item)
        {
            try
            {
                MPS_CatSeccion regIn = new MPS_CatSeccion();
                regIn.cSeccionNumeral = item.cSeccionNumeral;
                regIn.cSeccionTitulo = item.cSeccionTitulo;
                regIn.bActivo = item.bActivo;
                regIn.iOrden = item.iOrden;
                await _repoMPS_CatSeccion.Crear(regIn);
                _cache?.Remove("Leer_MPS_CatSeccion");
                _cache?.Remove("Leer_MPS_CatSeccion_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 5. MPS_CatTipoRespuesta
        // =========================================================================
        public async Task<bool> Editar_MPS_CatTipoRespuesta(MPS_CatTipoRespuestaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoMPS_CatTipoRespuesta.Obtener(c => c.iCveCatTipoRespuesta == item.iCveCatTipoRespuesta);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoRespuesta = item.cDescTipoRespuesta;
                    elementoOriginal.bActiva = item.bActiva;
                    await _repoMPS_CatTipoRespuesta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_MPS_CatTipoRespuesta");
                    _cache?.Remove("Leer_MPS_CatTipoRespuesta_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<MPS_CatTipoRespuestaDTO>> Leer_MPS_CatTipoRespuesta()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatTipoRespuesta", async () =>
                    {
                        var qry = await _repoMPS_CatTipoRespuesta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatTipoRespuestaDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatTipoRespuesta.Consultar();
                return _mapper.Map<List<MPS_CatTipoRespuestaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<MPS_CatTipoRespuestaDTO>> Leer_MPS_CatTipoRespuesta_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatTipoRespuesta_Activo", async () =>
                    {
                        var qry = await _repoMPS_CatTipoRespuesta.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActiva == true).ToListAsync();
                        return _mapper.Map<List<MPS_CatTipoRespuestaDTO>>(resultado);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatTipoRespuesta.Consultar();
                var resDirecto = await qryDirecto.AsNoTracking().Where(f => f.bActiva == true).ToListAsync();
                return _mapper.Map<List<MPS_CatTipoRespuestaDTO>>(resDirecto);
            }
            catch { throw; }
        }

        public async Task<bool> Registro_MPS_CatTipoRespuesta(MPS_CatTipoRespuestaDTO item)
        {
            try
            {
                MPS_CatTipoRespuesta regIn = new MPS_CatTipoRespuesta();
                regIn.cDescTipoRespuesta = item.cDescTipoRespuesta;
                regIn.bActiva = item.bActiva;
                await _repoMPS_CatTipoRespuesta.Crear(regIn);
                _cache?.Remove("Leer_MPS_CatTipoRespuesta");
                _cache?.Remove("Leer_MPS_CatTipoRespuesta_Activo");
                return true;
            }
            catch { throw; }
        }

        // =========================================================================
        // 6. MPS_CatTipoRespuestaActivas
        // =========================================================================
        public async Task<bool> Editar_MPS_CatTipoRespuestaActivas(MPS_CatTipoRespuestaActivasDTO item)
        {
            try
            {
                var elementoOriginal = await _repoMPS_CatTipoRespuestaActivas.Obtener(c => c.iCveRegistro == item.iCveRegistro);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCveCuestionario = item.iCveCuestionario;
                    elementoOriginal.iCveRegistroPregunta = item.iCveRegistroPregunta;
                    elementoOriginal.iCveTipoRespuesta = item.iCveTipoRespuesta;
                    await _repoMPS_CatTipoRespuestaActivas.Editar(elementoOriginal);
                    _cache?.Remove("Leer_MPS_CatTipoRespuestaActivas");
                    _cache?.Remove("Leer_MPS_CatTipoRespuestaActivas_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<MPS_CatTipoRespuestaActivasDTO>> Leer_MPS_CatTipoRespuestaActivas()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatTipoRespuestaActivas", async () =>
                    {
                        var qry = await _repoMPS_CatTipoRespuestaActivas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatTipoRespuestaActivasDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatTipoRespuestaActivas.Consultar();
                return _mapper.Map<List<MPS_CatTipoRespuestaActivasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<MPS_CatTipoRespuestaActivasDTO>> Leer_MPS_CatTipoRespuestaActivas_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_MPS_CatTipoRespuestaActivas_Activo", async () =>
                    {
                        var qry = await _repoMPS_CatTipoRespuestaActivas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<MPS_CatTipoRespuestaActivasDTO>>(res);
                    }, DefaultCatalogTtl);
                }
                var qryDirecto = await _repoMPS_CatTipoRespuestaActivas.Consultar();
                return _mapper.Map<List<MPS_CatTipoRespuestaActivasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_MPS_CatTipoRespuestaActivas(MPS_CatTipoRespuestaActivasDTO item)
        {
            try
            {
                MPS_CatTipoRespuestaActivas regIn = new MPS_CatTipoRespuestaActivas();
                regIn.iCveCuestionario = item.iCveCuestionario;
                regIn.iCveRegistroPregunta = item.iCveRegistroPregunta;
                regIn.iCveTipoRespuesta = item.iCveTipoRespuesta;
                await _repoMPS_CatTipoRespuestaActivas.Crear(regIn);
                _cache?.Remove("Leer_MPS_CatTipoRespuestaActivas");
                _cache?.Remove("Leer_MPS_CatTipoRespuestaActivas_Activo");
                return true;
            }
            catch { throw; }
        }
    }
}

