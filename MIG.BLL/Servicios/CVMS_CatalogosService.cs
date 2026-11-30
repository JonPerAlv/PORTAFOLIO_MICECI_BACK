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
    public class CVMS_CatalogosService : ICVMS_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;
        private readonly IGenericRepository<CVMS_CatDocumentos> _repoCVMS_CatDocumentos;
                public CVMS_CatalogosService(IMapper mapper, IGenericRepository<CVMS_CatDocumentos> repoCVMS_CatDocumentos, IGenericRepository<CVMS_CatEstatus> repoCVMS_CatEstatus, IGenericRepository<CVMS_CatInstalacionGAS> repoCVMS_CatInstalacionGAS, IGenericRepository<CVMS_CatPregunta> repoCVMS_CatPregunta, IGenericRepository<CVMS_CatPreguntaActivas> repoCVMS_CatPreguntaActivas, IGenericRepository<CVMS_CatSeccion> repoCVMS_CatSeccion, IGenericRepository<CVMS_CatSubSeccion> repoCVMS_CatSubSeccion, IGenericRepository<CVMS_CatTipoDocumento> repoCVMS_CatTipoDocumento, IGenericRepository<CVMS_CatTipoRespuesta> repoCVMS_CatTipoRespuesta, IGenericRepository<CVMS_CatTipoRespuestaActivas> repoCVMS_CatTipoRespuestaActivas, ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoCVMS_CatDocumentos = repoCVMS_CatDocumentos;
            _repoCVMS_CatEstatus = repoCVMS_CatEstatus;
            _repoCVMS_CatInstalacionGAS = repoCVMS_CatInstalacionGAS;
            _repoCVMS_CatPregunta = repoCVMS_CatPregunta;
            _repoCVMS_CatPreguntaActivas = repoCVMS_CatPreguntaActivas;
            _repoCVMS_CatSeccion = repoCVMS_CatSeccion;
            _repoCVMS_CatSubSeccion = repoCVMS_CatSubSeccion;
            _repoCVMS_CatTipoDocumento = repoCVMS_CatTipoDocumento;
            _repoCVMS_CatTipoRespuesta = repoCVMS_CatTipoRespuesta;
            _repoCVMS_CatTipoRespuestaActivas = repoCVMS_CatTipoRespuestaActivas;
        }
        public async Task<bool> Editar_CVMS_CatDocumentos(CVMS_CatDocumentosDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatDocumentos.Obtener(c => c.iCveRegistro == item.iCveRegistro);
                if (elementoOriginal != null) {
                    elementoOriginal.cArchivo = item.cArchivo;
                    elementoOriginal.iCveTipoDocumento = item.iCveTipoDocumento;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCVMS_CatDocumentos.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatDocumentos");
                    _cache?.Remove("Leer_CVMS_CatDocumentos_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatDocumentosDTO>> Leer_CVMS_CatDocumentos()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatDocumentos", async () =>
                    {
                        var qry = await _repoCVMS_CatDocumentos.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatDocumentosDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatDocumentos.Consultar();
                return _mapper.Map<List<CVMS_CatDocumentosDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatDocumentosDTO>> Leer_CVMS_CatDocumentos_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatDocumentos_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatDocumentos.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatDocumentosDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatDocumentos.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatDocumentosDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatDocumentos(CVMS_CatDocumentosDTO item)
        {
            try {
                CVMS_CatDocumentos regIn = new CVMS_CatDocumentos();
                regIn.cArchivo = item.cArchivo;
                regIn.iCveTipoDocumento = item.iCveTipoDocumento;
                regIn.bActivo = item.bActivo;
                await _repoCVMS_CatDocumentos.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatDocumentos");
                _cache?.Remove("Leer_CVMS_CatDocumentos_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatEstatus> _repoCVMS_CatEstatus;
        public async Task<bool> Editar_CVMS_CatEstatus(CVMS_CatEstatusDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatEstatus.Obtener(c => c.iCveEstatusCVMS == item.iCveEstatusCVMS);
                if (elementoOriginal != null) {
                    elementoOriginal.cDescEstatusCVMS = item.cDescEstatusCVMS;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCVMS_CatEstatus.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatEstatus");
                    _cache?.Remove("Leer_CVMS_CatEstatus_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatEstatusDTO>> Leer_CVMS_CatEstatus()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatEstatus", async () =>
                    {
                        var qry = await _repoCVMS_CatEstatus.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatEstatusDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatEstatus.Consultar();
                return _mapper.Map<List<CVMS_CatEstatusDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatEstatusDTO>> Leer_CVMS_CatEstatus_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatEstatus_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatEstatus.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatEstatusDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatEstatus.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatEstatusDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatEstatus(CVMS_CatEstatusDTO item)
        {
            try {
                CVMS_CatEstatus regIn = new CVMS_CatEstatus();
                regIn.cDescEstatusCVMS = item.cDescEstatusCVMS;
                regIn.bActivo = item.bActivo;
                await _repoCVMS_CatEstatus.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatEstatus");
                _cache?.Remove("Leer_CVMS_CatEstatus_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatInstalacionGAS> _repoCVMS_CatInstalacionGAS;
        public async Task<bool> Editar_CVMS_CatInstalacionGAS(CVMS_CatInstalacionGASDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatInstalacionGAS.Obtener(c => c.iCveInstalacionGAS == item.iCveInstalacionGAS);
                if (elementoOriginal != null) {
                    elementoOriginal.cDescInstalacionGAS = item.cDescInstalacionGAS;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCVMS_CatInstalacionGAS.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatInstalacionGAS");
                    _cache?.Remove("Leer_CVMS_CatInstalacionGAS_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatInstalacionGASDTO>> Leer_CVMS_CatInstalacionGAS()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatInstalacionGAS", async () =>
                    {
                        var qry = await _repoCVMS_CatInstalacionGAS.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatInstalacionGASDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatInstalacionGAS.Consultar();
                return _mapper.Map<List<CVMS_CatInstalacionGASDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatInstalacionGASDTO>> Leer_CVMS_CatInstalacionGAS_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatInstalacionGAS_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatInstalacionGAS.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatInstalacionGASDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatInstalacionGAS.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatInstalacionGASDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatInstalacionGAS(CVMS_CatInstalacionGASDTO item)
        {
            try {
                CVMS_CatInstalacionGAS regIn = new CVMS_CatInstalacionGAS();
                regIn.cDescInstalacionGAS = item.cDescInstalacionGAS;
                regIn.bActivo = item.bActivo;
                await _repoCVMS_CatInstalacionGAS.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatInstalacionGAS");
                _cache?.Remove("Leer_CVMS_CatInstalacionGAS_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatPregunta> _repoCVMS_CatPregunta;
        public async Task<bool> Editar_CVMS_CatPregunta(CVMS_CatPreguntaDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatPregunta.Obtener(c => c.iCveRegistroPregunta == item.iCveRegistroPregunta);
                if (elementoOriginal != null) {
                    elementoOriginal.iCveSubSeccionGeneral = item.iCveSubSeccionGeneral;
                    elementoOriginal.iNumeral = item.iNumeral;
                    elementoOriginal.cPregunta = item.cPregunta;
                    elementoOriginal.bActiva = item.bActiva;
                    await _repoCVMS_CatPregunta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatPregunta");
                    _cache?.Remove("Leer_CVMS_CatPregunta_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatPreguntaDTO>> Leer_CVMS_CatPregunta()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatPregunta", async () =>
                    {
                        var qry = await _repoCVMS_CatPregunta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatPreguntaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatPregunta.Consultar();
                return _mapper.Map<List<CVMS_CatPreguntaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatPreguntaDTO>> Leer_CVMS_CatPregunta_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatPregunta_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatPregunta.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatPreguntaDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatPregunta.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatPreguntaDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatPregunta(CVMS_CatPreguntaDTO item)
        {
            try {
                CVMS_CatPregunta regIn = new CVMS_CatPregunta();
                regIn.iCveSubSeccionGeneral = item.iCveSubSeccionGeneral;
                regIn.iNumeral = item.iNumeral;
                regIn.cPregunta = item.cPregunta;
                regIn.bActiva = item.bActiva;
                await _repoCVMS_CatPregunta.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatPregunta");
                _cache?.Remove("Leer_CVMS_CatPregunta_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatPreguntaActivas> _repoCVMS_CatPreguntaActivas;
        public async Task<bool> Editar_CVMS_CatPreguntaActivas(CVMS_CatPreguntaActivasDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatPreguntaActivas.Obtener(c => c.iCvePreguntaActiva == item.iCvePreguntaActiva);
                if (elementoOriginal != null) {
                    elementoOriginal.iCveRegistroPregunta = item.iCveRegistroPregunta;
                    elementoOriginal.iAnio = item.iAnio;
                    elementoOriginal.iSemestre = item.iSemestre;
                    await _repoCVMS_CatPreguntaActivas.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatPreguntaActivas");
                    _cache?.Remove("Leer_CVMS_CatPreguntaActivas_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatPreguntaActivasDTO>> Leer_CVMS_CatPreguntaActivas()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatPreguntaActivas", async () =>
                    {
                        var qry = await _repoCVMS_CatPreguntaActivas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatPreguntaActivasDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatPreguntaActivas.Consultar();
                return _mapper.Map<List<CVMS_CatPreguntaActivasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatPreguntaActivasDTO>> Leer_CVMS_CatPreguntaActivas_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatPreguntaActivas_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatPreguntaActivas.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatPreguntaActivasDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatPreguntaActivas.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatPreguntaActivasDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatPreguntaActivas(CVMS_CatPreguntaActivasDTO item)
        {
            try {
                CVMS_CatPreguntaActivas regIn = new CVMS_CatPreguntaActivas();
                regIn.iCveRegistroPregunta = item.iCveRegistroPregunta;
                regIn.iAnio = item.iAnio;
                regIn.iSemestre = item.iSemestre;
                await _repoCVMS_CatPreguntaActivas.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatPreguntaActivas");
                _cache?.Remove("Leer_CVMS_CatPreguntaActivas_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatSeccion> _repoCVMS_CatSeccion;
        public async Task<bool> Editar_CVMS_CatSeccion(CVMS_CatSeccionDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatSeccion.Obtener(c => c.iCveSeccion == item.iCveSeccion);
                if (elementoOriginal != null) {
                    elementoOriginal.cSeccionNumeral = item.cSeccionNumeral;
                    elementoOriginal.cSeccionTitulo = item.cSeccionTitulo;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iOrden = item.iOrden;
                    await _repoCVMS_CatSeccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatSeccion");
                    _cache?.Remove("Leer_CVMS_CatSeccion_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatSeccionDTO>> Leer_CVMS_CatSeccion()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatSeccion", async () =>
                    {
                        var qry = await _repoCVMS_CatSeccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatSeccionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatSeccion.Consultar();
                return _mapper.Map<List<CVMS_CatSeccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatSeccionDTO>> Leer_CVMS_CatSeccion_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatSeccion_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatSeccion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatSeccionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatSeccion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatSeccionDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatSeccion(CVMS_CatSeccionDTO item)
        {
            try {
                CVMS_CatSeccion regIn = new CVMS_CatSeccion();
                regIn.cSeccionNumeral = item.cSeccionNumeral;
                regIn.cSeccionTitulo = item.cSeccionTitulo;
                regIn.bActivo = item.bActivo;
                regIn.iOrden = item.iOrden;
                await _repoCVMS_CatSeccion.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatSeccion");
                _cache?.Remove("Leer_CVMS_CatSeccion_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatSubSeccion> _repoCVMS_CatSubSeccion;
        public async Task<bool> Editar_CVMS_CatSubSeccion(CVMS_CatSubSeccionDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatSubSeccion.Obtener(c => c.iCveSubSeccionGeneral == item.iCveSubSeccionGeneral);
                if (elementoOriginal != null) {
                    elementoOriginal.iCveSeccion = item.iCveSeccion;
                    elementoOriginal.cSubSeccionTitulo1 = item.cSubSeccionTitulo1;
                    elementoOriginal.cSubSeccionTitulo2 = item.cSubSeccionTitulo2;
                    elementoOriginal.cSubSeccionPie = item.cSubSeccionPie;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iOrden = item.iOrden;
                    await _repoCVMS_CatSubSeccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatSubSeccion");
                    _cache?.Remove("Leer_CVMS_CatSubSeccion_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatSubSeccionDTO>> Leer_CVMS_CatSubSeccion()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatSubSeccion", async () =>
                    {
                        var qry = await _repoCVMS_CatSubSeccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatSubSeccionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatSubSeccion.Consultar();
                return _mapper.Map<List<CVMS_CatSubSeccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatSubSeccionDTO>> Leer_CVMS_CatSubSeccion_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatSubSeccion_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatSubSeccion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatSubSeccionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatSubSeccion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<CVMS_CatSubSeccionDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatSubSeccion(CVMS_CatSubSeccionDTO item)
        {
            try {
                CVMS_CatSubSeccion regIn = new CVMS_CatSubSeccion();
                regIn.iCveSeccion = item.iCveSeccion;
                regIn.cSubSeccionTitulo1 = item.cSubSeccionTitulo1;
                regIn.cSubSeccionTitulo2 = item.cSubSeccionTitulo2;
                regIn.cSubSeccionPie = item.cSubSeccionPie;
                regIn.bActivo = item.bActivo;
                regIn.iOrden = item.iOrden;
                await _repoCVMS_CatSubSeccion.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatSubSeccion");
                _cache?.Remove("Leer_CVMS_CatSubSeccion_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatTipoDocumento> _repoCVMS_CatTipoDocumento;
        public async Task<bool> Editar_CVMS_CatTipoDocumento(CVMS_CatTipoDocumentoDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatTipoDocumento.Obtener(c => c.iCveTipoDocumento == item.iCveTipoDocumento);
                if (elementoOriginal != null) {
                    elementoOriginal.cDescTipoDocumento = item.cDescTipoDocumento;
                    elementoOriginal.bActiva = item.bActiva;
                    await _repoCVMS_CatTipoDocumento.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatTipoDocumento");
                    _cache?.Remove("Leer_CVMS_CatTipoDocumento_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatTipoDocumentoDTO>> Leer_CVMS_CatTipoDocumento()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatTipoDocumento", async () =>
                    {
                        var qry = await _repoCVMS_CatTipoDocumento.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatTipoDocumentoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatTipoDocumento.Consultar();
                return _mapper.Map<List<CVMS_CatTipoDocumentoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatTipoDocumentoDTO>> Leer_CVMS_CatTipoDocumento_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatTipoDocumento_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatTipoDocumento.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatTipoDocumentoDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatTipoDocumento.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatTipoDocumentoDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatTipoDocumento(CVMS_CatTipoDocumentoDTO item)
        {
            try {
                CVMS_CatTipoDocumento regIn = new CVMS_CatTipoDocumento();
                regIn.cDescTipoDocumento = item.cDescTipoDocumento;
                regIn.bActiva = item.bActiva;
                await _repoCVMS_CatTipoDocumento.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatTipoDocumento");
                _cache?.Remove("Leer_CVMS_CatTipoDocumento_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatTipoRespuesta> _repoCVMS_CatTipoRespuesta;
        public async Task<bool> Editar_CVMS_CatTipoRespuesta(CVMS_CatTipoRespuestaDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatTipoRespuesta.Obtener(c => c.iCveCatTipoRespuesta == item.iCveCatTipoRespuesta);
                if (elementoOriginal != null) {
                    elementoOriginal.cDescTipoRespuesta = item.cDescTipoRespuesta;
                    elementoOriginal.bActiva = item.bActiva;
                    await _repoCVMS_CatTipoRespuesta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatTipoRespuesta");
                    _cache?.Remove("Leer_CVMS_CatTipoRespuesta_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatTipoRespuestaDTO>> Leer_CVMS_CatTipoRespuesta()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatTipoRespuesta", async () =>
                    {
                        var qry = await _repoCVMS_CatTipoRespuesta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatTipoRespuestaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatTipoRespuesta.Consultar();
                return _mapper.Map<List<CVMS_CatTipoRespuestaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatTipoRespuestaDTO>> Leer_CVMS_CatTipoRespuesta_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatTipoRespuesta_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatTipoRespuesta.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatTipoRespuestaDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatTipoRespuesta.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatTipoRespuestaDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatTipoRespuesta(CVMS_CatTipoRespuestaDTO item)
        {
            try {
                CVMS_CatTipoRespuesta regIn = new CVMS_CatTipoRespuesta();
                regIn.cDescTipoRespuesta = item.cDescTipoRespuesta;
                regIn.bActiva = item.bActiva;
                await _repoCVMS_CatTipoRespuesta.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatTipoRespuesta");
                _cache?.Remove("Leer_CVMS_CatTipoRespuesta_Activo");
                return true;
            } catch { throw; }
        }
        private readonly IGenericRepository<CVMS_CatTipoRespuestaActivas> _repoCVMS_CatTipoRespuestaActivas;
        public async Task<bool> Editar_CVMS_CatTipoRespuestaActivas(CVMS_CatTipoRespuestaActivasDTO item)
        {
            try {
                var elementoOriginal = await _repoCVMS_CatTipoRespuestaActivas.Obtener(c => c.iCveRegistro == item.iCveRegistro);
                if (elementoOriginal != null) {
                    elementoOriginal.iCveRegistroPregunta = item.iCveRegistroPregunta;
                    elementoOriginal.iAnio = item.iAnio;
                    elementoOriginal.iSemestre = item.iSemestre;
                    elementoOriginal.iCveCatTipoRespuesta = item.iCveCatTipoRespuesta;
                    await _repoCVMS_CatTipoRespuestaActivas.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CVMS_CatTipoRespuestaActivas");
                    _cache?.Remove("Leer_CVMS_CatTipoRespuestaActivas_Activo");
                    return true;
                }
            } catch { throw; }
            return false;
        }
        public async Task<List<CVMS_CatTipoRespuestaActivasDTO>> Leer_CVMS_CatTipoRespuestaActivas()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatTipoRespuestaActivas", async () =>
                    {
                        var qry = await _repoCVMS_CatTipoRespuestaActivas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CVMS_CatTipoRespuestaActivasDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCVMS_CatTipoRespuestaActivas.Consultar();
                return _mapper.Map<List<CVMS_CatTipoRespuestaActivasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            } catch { throw; }
        }
                public async Task<List<CVMS_CatTipoRespuestaActivasDTO>> Leer_CVMS_CatTipoRespuestaActivas_Activo()
        {
            try {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CVMS_CatTipoRespuestaActivas_Activo", async () =>
                    {
                        var qry = await _repoCVMS_CatTipoRespuestaActivas.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatTipoRespuestaActivasDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCVMS_CatTipoRespuestaActivas.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CVMS_CatTipoRespuestaActivasDTO>>(resultado);
            } catch { throw; }
        }
        public async Task<bool> Registro_CVMS_CatTipoRespuestaActivas(CVMS_CatTipoRespuestaActivasDTO item)
        {
            try {
                CVMS_CatTipoRespuestaActivas regIn = new CVMS_CatTipoRespuestaActivas();
                regIn.iCveRegistroPregunta = item.iCveRegistroPregunta;
                regIn.iAnio = item.iAnio;
                regIn.iSemestre = item.iSemestre;
                regIn.iCveCatTipoRespuesta = item.iCveCatTipoRespuesta;
                await _repoCVMS_CatTipoRespuestaActivas.Crear(regIn);
                _cache?.Remove("Leer_CVMS_CatTipoRespuestaActivas");
                _cache?.Remove("Leer_CVMS_CatTipoRespuestaActivas_Activo");
                return true;
            } catch { throw; }
        }
    }
}

