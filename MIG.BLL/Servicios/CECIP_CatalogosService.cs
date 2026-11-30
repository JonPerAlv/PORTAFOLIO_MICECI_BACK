using Microsoft.EntityFrameworkCore;
using MIG.Utility;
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
    public class CECIP_CatalogosService : ICECIP_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;
        private readonly IGenericRepository<CECIP_CatDireccionResponsable> _repoCECIP_CatDireccionResponsable;
        public CECIP_CatalogosService(IMapper mapper, IGenericRepository<CECIP_CatDireccionResponsable> repoCECIP_CatDireccionResponsable, IGenericRepository<CECIP_CatDonTipoDonante> repoCECIP_CatDonTipoDonante, IGenericRepository<CECIP_CatEstatusObservacion> repoCECIP_CatEstatusObservacion, IGenericRepository<CECIP_CatEstatusProyecto> repoCECIP_CatEstatusProyecto, IGenericRepository<CECIP_CatEstatusTransicion> repoCECIP_CatEstatusTransicion, IGenericRepository<CECIP_CatFase> repoCECIP_CatFase, IGenericRepository<CECIP_CatMeta> repoCECIP_CatMeta, IGenericRepository<CECIP_CatMetaAnual> repoCECIP_CatMetaAnual, IGenericRepository<CECIP_CatOpcionesRespuesta> repoCECIP_CatOpcionesRespuesta, IGenericRepository<CECIP_CatPregunta> repoCECIP_CatPregunta, IGenericRepository<CECIP_CatPrioridad> repoCECIP_CatPrioridad, IGenericRepository<CECIP_CatSeccion> repoCECIP_CatSeccion, IGenericRepository<CECIP_CatTipoCECI> repoCECIP_CatTipoCECI, IGenericRepository<CECIP_CatTipoPropiedad> repoCECIP_CatTipoPropiedad, ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoCECIP_CatDireccionResponsable = repoCECIP_CatDireccionResponsable;
            _repoCECIP_CatDonTipoDonante = repoCECIP_CatDonTipoDonante;
            _repoCECIP_CatEstatusObservacion = repoCECIP_CatEstatusObservacion;
            _repoCECIP_CatEstatusProyecto = repoCECIP_CatEstatusProyecto;
            _repoCECIP_CatEstatusTransicion = repoCECIP_CatEstatusTransicion;
            _repoCECIP_CatFase = repoCECIP_CatFase;
            _repoCECIP_CatMeta = repoCECIP_CatMeta;
            _repoCECIP_CatMetaAnual = repoCECIP_CatMetaAnual;
            _repoCECIP_CatOpcionesRespuesta = repoCECIP_CatOpcionesRespuesta;
            _repoCECIP_CatPregunta = repoCECIP_CatPregunta;
            _repoCECIP_CatPrioridad = repoCECIP_CatPrioridad;
            _repoCECIP_CatSeccion = repoCECIP_CatSeccion;
            _repoCECIP_CatTipoCECI = repoCECIP_CatTipoCECI;
            _repoCECIP_CatTipoPropiedad = repoCECIP_CatTipoPropiedad;
        }
        public async Task<bool> Editar_CECIP_CatDireccionResponsable(CECIP_CatDireccionResponsableDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatDireccionResponsable.Obtener(c => c.iCveDireccionResponsable == item.iCveDireccionResponsable);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescDireccionResponsable = item.cDescDireccionResponsable;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatDireccionResponsable.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatDireccionResponsable");
                    _cache?.Remove("Leer_CECIP_CatDireccionResponsable_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatDireccionResponsableDTO>> Leer_CECIP_CatDireccionResponsable()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatDireccionResponsable", async () =>
                    {
                        var qry = await _repoCECIP_CatDireccionResponsable.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatDireccionResponsableDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatDireccionResponsable.Consultar();
                return _mapper.Map<List<CECIP_CatDireccionResponsableDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatDireccionResponsableDTO>> Leer_CECIP_CatDireccionResponsable_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatDireccionResponsable_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatDireccionResponsable.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatDireccionResponsableDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatDireccionResponsable.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatDireccionResponsableDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatDireccionResponsable(CECIP_CatDireccionResponsableDTO item)
        {
            try
            {
                CECIP_CatDireccionResponsable regIn = new CECIP_CatDireccionResponsable();
                regIn.cDescDireccionResponsable = item.cDescDireccionResponsable;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatDireccionResponsable.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatDireccionResponsable");
                _cache?.Remove("Leer_CECIP_CatDireccionResponsable_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatDonTipoDonante> _repoCECIP_CatDonTipoDonante;
        public async Task<bool> Editar_CECIP_CatDonTipoDonante(CECIP_CatDonTipoDonanteDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatDonTipoDonante.Obtener(c => c.iCveDonTipoDonante == item.iCveDonTipoDonante);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescDonTipoDonante = item.cDescDonTipoDonante;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatDonTipoDonante.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatDonTipoDonante");
                    _cache?.Remove("Leer_CECIP_CatDonTipoDonante_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatDonTipoDonanteDTO>> Leer_CECIP_CatDonTipoDonante()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatDonTipoDonante", async () =>
                    {
                        var qry = await _repoCECIP_CatDonTipoDonante.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatDonTipoDonanteDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatDonTipoDonante.Consultar();
                return _mapper.Map<List<CECIP_CatDonTipoDonanteDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatDonTipoDonanteDTO>> Leer_CECIP_CatDonTipoDonante_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatDonTipoDonante_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatDonTipoDonante.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatDonTipoDonanteDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatDonTipoDonante.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatDonTipoDonanteDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatDonTipoDonante(CECIP_CatDonTipoDonanteDTO item)
        {
            try
            {
                CECIP_CatDonTipoDonante regIn = new CECIP_CatDonTipoDonante();
                regIn.cDescDonTipoDonante = item.cDescDonTipoDonante;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatDonTipoDonante.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatDonTipoDonante");
                _cache?.Remove("Leer_CECIP_CatDonTipoDonante_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatEstatusObservacion> _repoCECIP_CatEstatusObservacion;
        public async Task<bool> Editar_CECIP_CatEstatusObservacion(CECIP_CatEstatusObservacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatEstatusObservacion.Obtener(c => c.iCveEstatusObservacion == item.iCveEstatusObservacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatEstatusObservacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatEstatusObservacion");
                    _cache?.Remove("Leer_CECIP_CatEstatusObservacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatEstatusObservacionDTO>> Leer_CECIP_CatEstatusObservacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatEstatusObservacion", async () =>
                    {
                        var qry = await _repoCECIP_CatEstatusObservacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatEstatusObservacionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatEstatusObservacion.Consultar();
                return _mapper.Map<List<CECIP_CatEstatusObservacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatEstatusObservacionDTO>> Leer_CECIP_CatEstatusObservacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatEstatusObservacion_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatEstatusObservacion.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatEstatusObservacionDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatEstatusObservacion.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatEstatusObservacionDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatEstatusObservacion(CECIP_CatEstatusObservacionDTO item)
        {
            try
            {
                CECIP_CatEstatusObservacion regIn = new CECIP_CatEstatusObservacion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatEstatusObservacion.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatEstatusObservacion");
                _cache?.Remove("Leer_CECIP_CatEstatusObservacion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatEstatusProyecto> _repoCECIP_CatEstatusProyecto;
        public async Task<bool> Editar_CECIP_CatEstatusProyecto(CECIP_CatEstatusProyectoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatEstatusProyecto.Obtener(c => c.iCveEstatusProyecto == item.iCveEstatusProyecto);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iOrden = item.iOrden;
                    await _repoCECIP_CatEstatusProyecto.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatEstatusProyecto");
                    _cache?.Remove("Leer_CECIP_CatEstatusProyecto_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatEstatusProyectoDTO>> Leer_CECIP_CatEstatusProyecto()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatEstatusProyecto", async () =>
                    {
                        var qry = await _repoCECIP_CatEstatusProyecto.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatEstatusProyectoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatEstatusProyecto.Consultar();
                return _mapper.Map<List<CECIP_CatEstatusProyectoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatEstatusProyectoDTO>> Leer_CECIP_CatEstatusProyecto_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatEstatusProyecto_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatEstatusProyecto.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatEstatusProyectoDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatEstatusProyecto.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatEstatusProyectoDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatEstatusProyecto(CECIP_CatEstatusProyectoDTO item)
        {
            try
            {
                CECIP_CatEstatusProyecto regIn = new CECIP_CatEstatusProyecto();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.iOrden = item.iOrden;
                await _repoCECIP_CatEstatusProyecto.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatEstatusProyecto");
                _cache?.Remove("Leer_CECIP_CatEstatusProyecto_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatEstatusTransicion> _repoCECIP_CatEstatusTransicion;
        public async Task<bool> Editar_CECIP_CatEstatusTransicion(CECIP_CatEstatusTransicionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatEstatusTransicion.Obtener(c => c.iCveCatEstatusTransicion == item.iCveCatEstatusTransicion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCveEstatusDestino = item.iCveEstatusDestino;
                    elementoOriginal.iCveSeccionRequerida = item.iCveSeccionRequerida;
                    elementoOriginal.iPorcentajeRequerido = item.iPorcentajeRequerido;
                    elementoOriginal.bObligatorio = item.bObligatorio;
                    await _repoCECIP_CatEstatusTransicion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatEstatusTransicion");
                    _cache?.Remove("Leer_CECIP_CatEstatusTransicion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatEstatusTransicionDTO>> Leer_CECIP_CatEstatusTransicion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatEstatusTransicion", async () =>
                    {
                        var qry = await _repoCECIP_CatEstatusTransicion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatEstatusTransicionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatEstatusTransicion.Consultar();
                return _mapper.Map<List<CECIP_CatEstatusTransicionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatEstatusTransicionDTO>> Leer_CECIP_CatEstatusTransicion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatEstatusTransicion_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatEstatusTransicion.Consultar();
                        var resultado = qry.ToList();
                        return _mapper.Map<List<CECIP_CatEstatusTransicionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatEstatusTransicion.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<CECIP_CatEstatusTransicionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatEstatusTransicion(CECIP_CatEstatusTransicionDTO item)
        {
            try
            {
                CECIP_CatEstatusTransicion regIn = new CECIP_CatEstatusTransicion();
                regIn.iCveEstatusDestino = item.iCveEstatusDestino;
                regIn.iCveSeccionRequerida = item.iCveSeccionRequerida;
                regIn.iPorcentajeRequerido = item.iPorcentajeRequerido;
                regIn.bObligatorio = item.bObligatorio;
                await _repoCECIP_CatEstatusTransicion.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatEstatusTransicion");
                _cache?.Remove("Leer_CECIP_CatEstatusTransicion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatFase> _repoCECIP_CatFase;
        public async Task<bool> Editar_CECIP_CatFase(CECIP_CatFaseDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatFase.Obtener(c => c.iCveFase == item.iCveFase);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.cColor = item.cColor;
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatFase.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatFase");
                    _cache?.Remove("Leer_CECIP_CatFase_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatFaseDTO>> Leer_CECIP_CatFase()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatFase", async () =>
                    {
                        var qry = await _repoCECIP_CatFase.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatFaseDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatFase.Consultar();
                return _mapper.Map<List<CECIP_CatFaseDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatFaseDTO>> Leer_CECIP_CatFase_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatFase_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatFase.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatFaseDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatFase.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatFaseDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatFase(CECIP_CatFaseDTO item)
        {
            try
            {
                CECIP_CatFase regIn = new CECIP_CatFase();
                regIn.cDescripcion = item.cDescripcion;
                regIn.cColor = item.cColor;
                regIn.iOrden = item.iOrden;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                await _repoCECIP_CatFase.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatFase");
                _cache?.Remove("Leer_CECIP_CatFase_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatMeta> _repoCECIP_CatMeta;
        public async Task<bool> Editar_CECIP_CatMeta(CECIP_CatMetaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatMeta.Obtener(c => c.iCveMeta == item.iCveMeta);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cEFE_KEY = item.cEFE_KEY;
                    elementoOriginal.iTotal = item.iTotal;
                    elementoOriginal.iCveUsuarioRegistro = item.iCveUsuarioRegistro;
                    elementoOriginal.iCveUsuarioUltimaActualizacion = item.iCveUsuarioUltimaActualizacion;
                    elementoOriginal.cMUN_KEY = item.cMUN_KEY;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoCECIP_CatMeta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatMeta");
                    _cache?.Remove("Leer_CECIP_CatMeta_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatMetaDTO>> Leer_CECIP_CatMeta()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatMeta", async () =>
                    {
                        var qry = await _repoCECIP_CatMeta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatMetaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatMeta.Consultar();
                return _mapper.Map<List<CECIP_CatMetaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatMetaDTO>> Leer_CECIP_CatMeta_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatMeta_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatMeta.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatMetaDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatMeta.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatMetaDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatMeta(CECIP_CatMetaDTO item)
        {
            try
            {
                CECIP_CatMeta regIn = new CECIP_CatMeta();
                regIn.cEFE_KEY = item.cEFE_KEY;
                regIn.iTotal = item.iTotal;
                regIn.iCveUsuarioRegistro = item.iCveUsuarioRegistro;
                regIn.iCveUsuarioUltimaActualizacion = item.iCveUsuarioUltimaActualizacion;
                regIn.cMUN_KEY = item.cMUN_KEY;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoCECIP_CatMeta.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatMeta");
                _cache?.Remove("Leer_CECIP_CatMeta_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatMetaAnual> _repoCECIP_CatMetaAnual;
        public async Task<bool> Editar_CECIP_CatMetaAnual(CECIP_CatMetaAnualDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatMetaAnual.Obtener(c => c.iCveCatMetaAnual == item.iCveCatMetaAnual);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iAnio = item.iAnio;
                    elementoOriginal.iTotal = item.iTotal;
                    elementoOriginal.iCveUsuarioRegistro = item.iCveUsuarioRegistro;
                    elementoOriginal.iCveUsuarioUltimaActualizacion = item.iCveUsuarioUltimaActualizacion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.dFechaUltimaActualizacion = DateTime.Now;
                    await _repoCECIP_CatMetaAnual.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatMetaAnual");
                    _cache?.Remove("Leer_CECIP_CatMetaAnual_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatMetaAnualDTO>> Leer_CECIP_CatMetaAnual()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatMetaAnual", async () =>
                    {
                        var qry = await _repoCECIP_CatMetaAnual.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatMetaAnualDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatMetaAnual.Consultar();
                return _mapper.Map<List<CECIP_CatMetaAnualDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatMetaAnualDTO>> Leer_CECIP_CatMetaAnual_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatMetaAnual_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatMetaAnual.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatMetaAnualDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatMetaAnual.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatMetaAnualDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatMetaAnual(CECIP_CatMetaAnualDTO item)
        {
            try
            {
                CECIP_CatMetaAnual regIn = new CECIP_CatMetaAnual();
                regIn.iAnio = item.iAnio;
                regIn.iTotal = item.iTotal;
                regIn.iCveUsuarioRegistro = item.iCveUsuarioRegistro;
                regIn.iCveUsuarioUltimaActualizacion = item.iCveUsuarioUltimaActualizacion;
                regIn.bActivo = item.bActivo;
                regIn.dFechaRegistro = DateTime.Now;
                regIn.dFechaUltimaActualizacion = DateTime.Now;
                await _repoCECIP_CatMetaAnual.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatMetaAnual");
                _cache?.Remove("Leer_CECIP_CatMetaAnual_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatOpcionesRespuesta> _repoCECIP_CatOpcionesRespuesta;
        public async Task<bool> Editar_CECIP_CatOpcionesRespuesta(CECIP_CatOpcionesRespuestaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatOpcionesRespuesta.Obtener(c => c.iCveOpcionRespuesta == item.iCveOpcionRespuesta);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatOpcionesRespuesta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatOpcionesRespuesta");
                    _cache?.Remove("Leer_CECIP_CatOpcionesRespuesta_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatOpcionesRespuestaDTO>> Leer_CECIP_CatOpcionesRespuesta()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatOpcionesRespuesta", async () =>
                    {
                        var qry = await _repoCECIP_CatOpcionesRespuesta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatOpcionesRespuestaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatOpcionesRespuesta.Consultar();
                return _mapper.Map<List<CECIP_CatOpcionesRespuestaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatOpcionesRespuestaDTO>> Leer_CECIP_CatOpcionesRespuesta_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatOpcionesRespuesta_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatOpcionesRespuesta.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatOpcionesRespuestaDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatOpcionesRespuesta.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatOpcionesRespuestaDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatOpcionesRespuesta(CECIP_CatOpcionesRespuestaDTO item)
        {
            try
            {
                CECIP_CatOpcionesRespuesta regIn = new CECIP_CatOpcionesRespuesta();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatOpcionesRespuesta.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatOpcionesRespuesta");
                _cache?.Remove("Leer_CECIP_CatOpcionesRespuesta_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatPregunta> _repoCECIP_CatPregunta;
        public async Task<bool> Editar_CECIP_CatPregunta(CECIP_CatPreguntaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatPregunta.Obtener(c => c.iCveCatPregunta == item.iCveCatPregunta);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCvePregunta = item.iCvePregunta;
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.cTipo = item.cTipo;
                    elementoOriginal.cAbreviatura = item.cAbreviatura;
                    elementoOriginal.cDescripcionLarga = item.cDescripcionLarga;
                    elementoOriginal.cEjecuta = item.cEjecuta;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.cEjecutaExterno = item.cEjecutaExterno;
                    elementoOriginal.iCveDireccionResponsable = item.iCveDireccionResponsable;
                    await _repoCECIP_CatPregunta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatPregunta");
                    _cache?.Remove("Leer_CECIP_CatPregunta_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatPreguntaDTO>> Leer_CECIP_CatPregunta()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatPregunta", async () =>
                    {
                        var qry = await _repoCECIP_CatPregunta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatPreguntaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatPregunta.Consultar();
                return _mapper.Map<List<CECIP_CatPreguntaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatPreguntaDTO>> Leer_CECIP_CatPregunta_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatPregunta_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatPregunta.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatPreguntaDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatPregunta.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatPreguntaDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatPregunta(CECIP_CatPreguntaDTO item)
        {
            try
            {
                CECIP_CatPregunta regIn = new CECIP_CatPregunta();
                regIn.iCvePregunta = item.iCvePregunta;
                regIn.iOrden = item.iOrden;
                regIn.cDescripcion = item.cDescripcion;
                regIn.cTipo = item.cTipo;
                regIn.cAbreviatura = item.cAbreviatura;
                regIn.cDescripcionLarga = item.cDescripcionLarga;
                regIn.cEjecuta = item.cEjecuta;
                regIn.bActivo = item.bActivo;
                regIn.cEjecutaExterno = item.cEjecutaExterno;
                regIn.iCveDireccionResponsable = item.iCveDireccionResponsable;
                await _repoCECIP_CatPregunta.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatPregunta");
                _cache?.Remove("Leer_CECIP_CatPregunta_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatPrioridad> _repoCECIP_CatPrioridad;
        public async Task<bool> Editar_CECIP_CatPrioridad(CECIP_CatPrioridadDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatPrioridad.Obtener(c => c.iCvePrioridad == item.iCvePrioridad);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescPrioridad = item.cDescPrioridad;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatPrioridad.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatPrioridad");
                    _cache?.Remove("Leer_CECIP_CatPrioridad_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatPrioridadDTO>> Leer_CECIP_CatPrioridad()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatPrioridad", async () =>
                    {
                        var qry = await _repoCECIP_CatPrioridad.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatPrioridadDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatPrioridad.Consultar();
                return _mapper.Map<List<CECIP_CatPrioridadDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatPrioridadDTO>> Leer_CECIP_CatPrioridad_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatPrioridad_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatPrioridad.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatPrioridadDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatPrioridad.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatPrioridadDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatPrioridad(CECIP_CatPrioridadDTO item)
        {
            try
            {
                CECIP_CatPrioridad regIn = new CECIP_CatPrioridad();
                regIn.cDescPrioridad = item.cDescPrioridad;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatPrioridad.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatPrioridad");
                _cache?.Remove("Leer_CECIP_CatPrioridad_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatSeccion> _repoCECIP_CatSeccion;
        public async Task<bool> Editar_CECIP_CatSeccion(CECIP_CatSeccionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatSeccion.Obtener(c => c.iCveSeccion == item.iCveSeccion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.cAbreviatura = item.cAbreviatura;
                    elementoOriginal.iCveFase = item.iCveFase;
                    elementoOriginal.iOrden = item.iOrden;
                    await _repoCECIP_CatSeccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatSeccion");
                    _cache?.Remove("Leer_CECIP_CatSeccion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatSeccionDTO>> Leer_CECIP_CatSeccion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatSeccion", async () =>
                    {
                        var qry = await _repoCECIP_CatSeccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatSeccionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatSeccion.Consultar();
                return _mapper.Map<List<CECIP_CatSeccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatSeccionDTO>> Leer_CECIP_CatSeccion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatSeccion_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatSeccion.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatSeccionDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatSeccion.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatSeccionDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatSeccion(CECIP_CatSeccionDTO item)
        {
            try
            {
                CECIP_CatSeccion regIn = new CECIP_CatSeccion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.cAbreviatura = item.cAbreviatura;
                regIn.iCveFase = item.iCveFase;
                regIn.iOrden = item.iOrden;
                await _repoCECIP_CatSeccion.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatSeccion");
                _cache?.Remove("Leer_CECIP_CatSeccion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatTipoCECI> _repoCECIP_CatTipoCECI;
        public async Task<bool> Editar_CECIP_CatTipoCECI(CECIP_CatTipoCECIDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatTipoCECI.Obtener(c => c.iCveTipoCECI == item.iCveTipoCECI);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatTipoCECI.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatTipoCECI");
                    _cache?.Remove("Leer_CECIP_CatTipoCECI_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatTipoCECIDTO>> Leer_CECIP_CatTipoCECI()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatTipoCECI", async () =>
                    {
                        var qry = await _repoCECIP_CatTipoCECI.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatTipoCECIDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatTipoCECI.Consultar();
                return _mapper.Map<List<CECIP_CatTipoCECIDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatTipoCECIDTO>> Leer_CECIP_CatTipoCECI_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatTipoCECI_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatTipoCECI.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatTipoCECIDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatTipoCECI.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatTipoCECIDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatTipoCECI(CECIP_CatTipoCECIDTO item)
        {
            try
            {
                CECIP_CatTipoCECI regIn = new CECIP_CatTipoCECI();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatTipoCECI.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatTipoCECI");
                _cache?.Remove("Leer_CECIP_CatTipoCECI_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<CECIP_CatTipoPropiedad> _repoCECIP_CatTipoPropiedad;
        public async Task<bool> Editar_CECIP_CatTipoPropiedad(CECIP_CatTipoPropiedadDTO item)
        {
            try
            {
                var elementoOriginal = await _repoCECIP_CatTipoPropiedad.Obtener(c => c.iCveTipoPropiedad == item.iCveTipoPropiedad);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoCECIP_CatTipoPropiedad.Editar(elementoOriginal);
                    _cache?.Remove("Leer_CECIP_CatTipoPropiedad");
                    _cache?.Remove("Leer_CECIP_CatTipoPropiedad_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<CECIP_CatTipoPropiedadDTO>> Leer_CECIP_CatTipoPropiedad()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatTipoPropiedad", async () =>
                    {
                        var qry = await _repoCECIP_CatTipoPropiedad.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<CECIP_CatTipoPropiedadDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoCECIP_CatTipoPropiedad.Consultar();
                return _mapper.Map<List<CECIP_CatTipoPropiedadDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<CECIP_CatTipoPropiedadDTO>> Leer_CECIP_CatTipoPropiedad_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_CECIP_CatTipoPropiedad_Activo", async () =>
                    {
                        var qry = await _repoCECIP_CatTipoPropiedad.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<CECIP_CatTipoPropiedadDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoCECIP_CatTipoPropiedad.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<CECIP_CatTipoPropiedadDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_CECIP_CatTipoPropiedad(CECIP_CatTipoPropiedadDTO item)
        {
            try
            {
                CECIP_CatTipoPropiedad regIn = new CECIP_CatTipoPropiedad();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoCECIP_CatTipoPropiedad.Crear(regIn);
                _cache?.Remove("Leer_CECIP_CatTipoPropiedad");
                _cache?.Remove("Leer_CECIP_CatTipoPropiedad_Activo");
                return true;
            }
            catch { throw; }
        }
    }
}

