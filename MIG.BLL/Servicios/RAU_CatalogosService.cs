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
    public class RAU_CatalogosService : IRAU_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly ICacheService? _cache;
        private readonly IGenericRepository<RAU_CatActividad> _repoRAU_CatActividad;
        private readonly IGenericRepository<RAU_CatDiagnosticoUnificado> _repoRAU_CatDiagnosticoUnificado;
        public RAU_CatalogosService(IMapper mapper, IGenericRepository<RAU_CatActividad> repoRAU_CatActividad, IGenericRepository<RAU_CatAgente> repoRAU_CatAgente, IGenericRepository<RAU_CatAgresor> repoRAU_CatAgresor, IGenericRepository<RAU_CatCalificaciones> repoRAU_CatCalificaciones, IGenericRepository<RAU_CatCampos> repoRAU_CatCampos, IGenericRepository<RAU_CatClasificacion> repoRAU_CatClasificacion, IGenericRepository<RAU_CatClasificacionAtencion> repoRAU_CatClasificacionAtencion, IGenericRepository<RAU_CatComplicacion> repoRAU_CatComplicacion, IGenericRepository<RAU_CatConsecuencia> repoRAU_CatConsecuencia, IGenericRepository<RAU_CatEstatus> repoRAU_CatEstatus, IGenericRepository<RAU_CatEstatusObservacion> repoRAU_CatEstatusObservacion, IGenericRepository<RAU_CatFormaOcurrio> repoRAU_CatFormaOcurrio, IGenericRepository<RAU_CatLugarEvento> repoRAU_CatLugarEvento, IGenericRepository<RAU_CatNivelAtencion> repoRAU_CatNivelAtencion, IGenericRepository<RAU_CatProfesionalSalud> repoRAU_CatProfesionalSalud, IGenericRepository<RAU_CatProfesionalSaludIndico> repoRAU_CatProfesionalSaludIndico, IGenericRepository<RAU_CatSeccion> repoRAU_CatSeccion, IGenericRepository<RAU_CatSectorSalud> repoRAU_CatSectorSalud, IGenericRepository<RAU_CatSignosSintomas> repoRAU_CatSignosSintomas, IGenericRepository<RAU_CatSitioAnatomico> repoRAU_CatSitioAnatomico, IGenericRepository<RAU_CatTipoLesion> repoRAU_CatTipoLesion, IGenericRepository<RAU_CatTipoObservador> repoRAU_CatTipoObservador, IGenericRepository<RAU_CatDiagnosticoUnificado> repoRAU_CatDiagnosticoUnificado, ICacheService? cache = null)
        {
            _cache = cache;
            _mapper = mapper;
            _repoRAU_CatActividad = repoRAU_CatActividad;
            _repoRAU_CatAgente = repoRAU_CatAgente;
            _repoRAU_CatAgresor = repoRAU_CatAgresor;
            _repoRAU_CatCalificaciones = repoRAU_CatCalificaciones;
            _repoRAU_CatCampos = repoRAU_CatCampos;
            _repoRAU_CatClasificacion = repoRAU_CatClasificacion;
            _repoRAU_CatClasificacionAtencion = repoRAU_CatClasificacionAtencion;
            _repoRAU_CatComplicacion = repoRAU_CatComplicacion;
            _repoRAU_CatConsecuencia = repoRAU_CatConsecuencia;
            _repoRAU_CatEstatus = repoRAU_CatEstatus;
            _repoRAU_CatEstatusObservacion = repoRAU_CatEstatusObservacion;
            _repoRAU_CatFormaOcurrio = repoRAU_CatFormaOcurrio;
            _repoRAU_CatLugarEvento = repoRAU_CatLugarEvento;
            _repoRAU_CatNivelAtencion = repoRAU_CatNivelAtencion;
            _repoRAU_CatProfesionalSalud = repoRAU_CatProfesionalSalud;
            _repoRAU_CatProfesionalSaludIndico = repoRAU_CatProfesionalSaludIndico;
            _repoRAU_CatSeccion = repoRAU_CatSeccion;
            _repoRAU_CatSectorSalud = repoRAU_CatSectorSalud;
            _repoRAU_CatSignosSintomas = repoRAU_CatSignosSintomas;
            _repoRAU_CatSitioAnatomico = repoRAU_CatSitioAnatomico;
            _repoRAU_CatTipoLesion = repoRAU_CatTipoLesion;
            _repoRAU_CatTipoObservador = repoRAU_CatTipoObservador;
            _repoRAU_CatDiagnosticoUnificado = repoRAU_CatDiagnosticoUnificado;
        }
        public async Task<bool> Editar_RAU_CatActividad(RAU_CatActividadDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatActividad.Obtener(c => c.iCveActividad == item.iCveActividad);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatActividad.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatActividad");
                    _cache?.Remove("Leer_RAU_CatActividad_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatActividadDTO>> Leer_RAU_CatActividad()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatActividad", async () =>
                    {
                        var qry = await _repoRAU_CatActividad.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatActividadDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatActividad.Consultar();
                return _mapper.Map<List<RAU_CatActividadDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatActividadDTO>> Leer_RAU_CatActividad_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatActividad_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatActividad.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatActividadDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatActividad.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatActividadDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatActividad(RAU_CatActividadDTO item)
        {
            try
            {
                RAU_CatActividad regIn = new RAU_CatActividad();
                regIn.iOrden = item.iOrden;
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatActividad.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatActividad");
                _cache?.Remove("Leer_RAU_CatActividad_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatAgente> _repoRAU_CatAgente;
        public async Task<bool> Editar_RAU_CatAgente(RAU_CatAgenteDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatAgente.Obtener(c => c.iCveAgente == item.iCveAgente);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iCalificacion = item.iCalificacion;
                    await _repoRAU_CatAgente.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatAgente");
                    _cache?.Remove("Leer_RAU_CatAgente_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatAgenteDTO>> Leer_RAU_CatAgente()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatAgente", async () =>
                    {
                        var qry = await _repoRAU_CatAgente.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatAgenteDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatAgente.Consultar();
                return _mapper.Map<List<RAU_CatAgenteDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatAgenteDTO>> Leer_RAU_CatAgente_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatAgente_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatAgente.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatAgenteDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatAgente.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatAgenteDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatAgente(RAU_CatAgenteDTO item)
        {
            try
            {
                RAU_CatAgente regIn = new RAU_CatAgente();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                regIn.iCalificacion = item.iCalificacion;
                await _repoRAU_CatAgente.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatAgente");
                _cache?.Remove("Leer_RAU_CatAgente_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatAgresor> _repoRAU_CatAgresor;
        public async Task<bool> Editar_RAU_CatAgresor(RAU_CatAgresorDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatAgresor.Obtener(c => c.iCveAgresor == item.iCveAgresor);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatAgresor.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatAgresor");
                    _cache?.Remove("Leer_RAU_CatAgresor_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatAgresorDTO>> Leer_RAU_CatAgresor()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatAgresor", async () =>
                    {
                        var qry = await _repoRAU_CatAgresor.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatAgresorDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatAgresor.Consultar();
                return _mapper.Map<List<RAU_CatAgresorDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatAgresorDTO>> Leer_RAU_CatAgresor_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatAgresor_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatAgresor.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatAgresorDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatAgresor.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatAgresorDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatAgresor(RAU_CatAgresorDTO item)
        {
            try
            {
                RAU_CatAgresor regIn = new RAU_CatAgresor();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatAgresor.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatAgresor");
                _cache?.Remove("Leer_RAU_CatAgresor_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatCalificaciones> _repoRAU_CatCalificaciones;
        public async Task<bool> Editar_RAU_CatCalificaciones(RAU_CatCalificacionesDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatCalificaciones.Obtener(c => c.iCveCalificacion == item.iCveCalificacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.nValorMinimo = item.nValorMinimo;
                    elementoOriginal.nValorMaximo = item.nValorMaximo;
                    elementoOriginal.iCveClasificacionAtencion = item.iCveClasificacionAtencion;
                    await _repoRAU_CatCalificaciones.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatCalificaciones");
                    _cache?.Remove("Leer_RAU_CatCalificaciones_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatCalificacionesDTO>> Leer_RAU_CatCalificaciones()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatCalificaciones", async () =>
                    {
                        var qry = await _repoRAU_CatCalificaciones.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatCalificacionesDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatCalificaciones.Consultar();
                return _mapper.Map<List<RAU_CatCalificacionesDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatCalificacionesDTO>> Leer_RAU_CatCalificaciones_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatCalificaciones_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatCalificaciones.Consultar();
                        var resultado = qry.ToList();
                        return _mapper.Map<List<RAU_CatCalificacionesDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatCalificaciones.Consultar();
                var resultado = qry.ToList();
                return _mapper.Map<List<RAU_CatCalificacionesDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatCalificaciones(RAU_CatCalificacionesDTO item)
        {
            try
            {
                RAU_CatCalificaciones regIn = new RAU_CatCalificaciones();
                regIn.cDescripcion = item.cDescripcion;
                regIn.nValorMinimo = item.nValorMinimo;
                regIn.nValorMaximo = item.nValorMaximo;
                regIn.iCveClasificacionAtencion = item.iCveClasificacionAtencion;
                await _repoRAU_CatCalificaciones.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatCalificaciones");
                _cache?.Remove("Leer_RAU_CatCalificaciones_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatCampos> _repoRAU_CatCampos;
        public async Task<bool> Editar_RAU_CatCampos(RAU_CatCamposDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatCampos.Obtener(c => c.iCveCampo == item.iCveCampo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCveSeccion = item.iCveSeccion;
                    elementoOriginal.cDescCampo = item.cDescCampo;
                    elementoOriginal.cControl = item.cControl;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatCampos.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatCampos");
                    _cache?.Remove("Leer_RAU_CatCampos_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatCamposDTO>> Leer_RAU_CatCampos()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatCampos", async () =>
                    {
                        var qry = await _repoRAU_CatCampos.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatCamposDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatCampos.Consultar();
                return _mapper.Map<List<RAU_CatCamposDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatCamposDTO>> Leer_RAU_CatCampos_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatCampos_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatCampos.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatCamposDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatCampos.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatCamposDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatCampos(RAU_CatCamposDTO item)
        {
            try
            {
                RAU_CatCampos regIn = new RAU_CatCampos();
                regIn.iCveSeccion = item.iCveSeccion;
                regIn.cDescCampo = item.cDescCampo;
                regIn.cControl = item.cControl;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatCampos.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatCampos");
                _cache?.Remove("Leer_RAU_CatCampos_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatClasificacion> _repoRAU_CatClasificacion;
        public async Task<bool> Editar_RAU_CatClasificacion(RAU_CatClasificacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatClasificacion.Obtener(c => c.iCveClasificacion == item.iCveClasificacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.cPregunta = item.cPregunta;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatClasificacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatClasificacion");
                    _cache?.Remove("Leer_RAU_CatClasificacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatClasificacionDTO>> Leer_RAU_CatClasificacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatClasificacion", async () =>
                    {
                        var qry = await _repoRAU_CatClasificacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatClasificacionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatClasificacion.Consultar();
                return _mapper.Map<List<RAU_CatClasificacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatClasificacionDTO>> Leer_RAU_CatClasificacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatClasificacion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatClasificacion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatClasificacionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatClasificacion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatClasificacionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatClasificacion(RAU_CatClasificacionDTO item)
        {
            try
            {
                RAU_CatClasificacion regIn = new RAU_CatClasificacion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.cPregunta = item.cPregunta;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatClasificacion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatClasificacion");
                _cache?.Remove("Leer_RAU_CatClasificacion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatClasificacionAtencion> _repoRAU_CatClasificacionAtencion;
        public async Task<bool> Editar_RAU_CatClasificacionAtencion(RAU_CatClasificacionAtencionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatClasificacionAtencion.Obtener(c => c.iCveClasificacionAtencion == item.iCveClasificacionAtencion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatClasificacionAtencion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatClasificacionAtencion");
                    _cache?.Remove("Leer_RAU_CatClasificacionAtencion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatClasificacionAtencionDTO>> Leer_RAU_CatClasificacionAtencion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatClasificacionAtencion", async () =>
                    {
                        var qry = await _repoRAU_CatClasificacionAtencion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatClasificacionAtencionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatClasificacionAtencion.Consultar();
                return _mapper.Map<List<RAU_CatClasificacionAtencionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatClasificacionAtencionDTO>> Leer_RAU_CatClasificacionAtencion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatClasificacionAtencion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatClasificacionAtencion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatClasificacionAtencionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatClasificacionAtencion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatClasificacionAtencionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatClasificacionAtencion(RAU_CatClasificacionAtencionDTO item)
        {
            try
            {
                RAU_CatClasificacionAtencion regIn = new RAU_CatClasificacionAtencion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatClasificacionAtencion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatClasificacionAtencion");
                _cache?.Remove("Leer_RAU_CatClasificacionAtencion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatComplicacion> _repoRAU_CatComplicacion;
        public async Task<bool> Editar_RAU_CatComplicacion(RAU_CatComplicacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatComplicacion.Obtener(c => c.iCveComplicacion == item.iCveComplicacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatComplicacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatComplicacion");
                    _cache?.Remove("Leer_RAU_CatComplicacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatComplicacionDTO>> Leer_RAU_CatComplicacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatComplicacion", async () =>
                    {
                        var qry = await _repoRAU_CatComplicacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatComplicacionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatComplicacion.Consultar();
                return _mapper.Map<List<RAU_CatComplicacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatComplicacionDTO>> Leer_RAU_CatComplicacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatComplicacion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatComplicacion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatComplicacionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatComplicacion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatComplicacionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatComplicacion(RAU_CatComplicacionDTO item)
        {
            try
            {
                RAU_CatComplicacion regIn = new RAU_CatComplicacion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatComplicacion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatComplicacion");
                _cache?.Remove("Leer_RAU_CatComplicacion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatConsecuencia> _repoRAU_CatConsecuencia;
        public async Task<bool> Editar_RAU_CatConsecuencia(RAU_CatConsecuenciaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatConsecuencia.Obtener(c => c.iCveConsecuencia == item.iCveConsecuencia);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.iCalificacion = item.iCalificacion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatConsecuencia.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatConsecuencia");
                    _cache?.Remove("Leer_RAU_CatConsecuencia_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatConsecuenciaDTO>> Leer_RAU_CatConsecuencia()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatConsecuencia", async () =>
                    {
                        var qry = await _repoRAU_CatConsecuencia.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatConsecuenciaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatConsecuencia.Consultar();
                return _mapper.Map<List<RAU_CatConsecuenciaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatConsecuenciaDTO>> Leer_RAU_CatConsecuencia_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatConsecuencia_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatConsecuencia.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatConsecuenciaDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatConsecuencia.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatConsecuenciaDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatConsecuencia(RAU_CatConsecuenciaDTO item)
        {
            try
            {
                RAU_CatConsecuencia regIn = new RAU_CatConsecuencia();
                regIn.iOrden = item.iOrden;
                regIn.cDescripcion = item.cDescripcion;
                regIn.iCalificacion = item.iCalificacion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatConsecuencia.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatConsecuencia");
                _cache?.Remove("Leer_RAU_CatConsecuencia_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatEstatus> _repoRAU_CatEstatus;
        public async Task<bool> Editar_RAU_CatEstatus(RAU_CatEstatusDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatEstatus.Obtener(c => c.iCveEstatus == item.iCveEstatus);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatEstatus.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatEstatus");
                    _cache?.Remove("Leer_RAU_CatEstatus_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatEstatusDTO>> Leer_RAU_CatEstatus()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatEstatus", async () =>
                    {
                        var qry = await _repoRAU_CatEstatus.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatEstatusDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatEstatus.Consultar();
                return _mapper.Map<List<RAU_CatEstatusDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatEstatusDTO>> Leer_RAU_CatEstatus_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatEstatus_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatEstatus.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatEstatusDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatEstatus.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatEstatusDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatEstatus(RAU_CatEstatusDTO item)
        {
            try
            {
                RAU_CatEstatus regIn = new RAU_CatEstatus();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatEstatus.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatEstatus");
                _cache?.Remove("Leer_RAU_CatEstatus_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatEstatusObservacion> _repoRAU_CatEstatusObservacion;
        public async Task<bool> Editar_RAU_CatEstatusObservacion(RAU_CatEstatusObservacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatEstatusObservacion.Obtener(c => c.iCveEstatusObservacion == item.iCveEstatusObservacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatEstatusObservacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatEstatusObservacion");
                    _cache?.Remove("Leer_RAU_CatEstatusObservacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatEstatusObservacionDTO>> Leer_RAU_CatEstatusObservacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatEstatusObservacion", async () =>
                    {
                        var qry = await _repoRAU_CatEstatusObservacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatEstatusObservacionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatEstatusObservacion.Consultar();
                return _mapper.Map<List<RAU_CatEstatusObservacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatEstatusObservacionDTO>> Leer_RAU_CatEstatusObservacion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatEstatusObservacion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatEstatusObservacion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatEstatusObservacionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatEstatusObservacion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatEstatusObservacionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatEstatusObservacion(RAU_CatEstatusObservacionDTO item)
        {
            try
            {
                RAU_CatEstatusObservacion regIn = new RAU_CatEstatusObservacion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatEstatusObservacion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatEstatusObservacion");
                _cache?.Remove("Leer_RAU_CatEstatusObservacion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatFormaOcurrio> _repoRAU_CatFormaOcurrio;
        public async Task<bool> Editar_RAU_CatFormaOcurrio(RAU_CatFormaOcurrioDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatFormaOcurrio.Obtener(c => c.iCveFormaOcurrio == item.iCveFormaOcurrio);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.iCalificacion = item.iCalificacion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatFormaOcurrio.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatFormaOcurrio");
                    _cache?.Remove("Leer_RAU_CatFormaOcurrio_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatFormaOcurrioDTO>> Leer_RAU_CatFormaOcurrio()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatFormaOcurrio", async () =>
                    {
                        var qry = await _repoRAU_CatFormaOcurrio.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatFormaOcurrioDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatFormaOcurrio.Consultar();
                return _mapper.Map<List<RAU_CatFormaOcurrioDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatFormaOcurrioDTO>> Leer_RAU_CatFormaOcurrio_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatFormaOcurrio_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatFormaOcurrio.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatFormaOcurrioDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatFormaOcurrio.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatFormaOcurrioDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatFormaOcurrio(RAU_CatFormaOcurrioDTO item)
        {
            try
            {
                RAU_CatFormaOcurrio regIn = new RAU_CatFormaOcurrio();
                regIn.iOrden = item.iOrden;
                regIn.cDescripcion = item.cDescripcion;
                regIn.iCalificacion = item.iCalificacion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatFormaOcurrio.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatFormaOcurrio");
                _cache?.Remove("Leer_RAU_CatFormaOcurrio_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatLugarEvento> _repoRAU_CatLugarEvento;
        public async Task<bool> Editar_RAU_CatLugarEvento(RAU_CatLugarEventoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatLugarEvento.Obtener(c => c.iCveLugarEvento == item.iCveLugarEvento);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatLugarEvento.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatLugarEvento");
                    _cache?.Remove("Leer_RAU_CatLugarEvento_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatLugarEventoDTO>> Leer_RAU_CatLugarEvento()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatLugarEvento", async () =>
                    {
                        var qry = await _repoRAU_CatLugarEvento.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatLugarEventoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatLugarEvento.Consultar();
                return _mapper.Map<List<RAU_CatLugarEventoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatLugarEventoDTO>> Leer_RAU_CatLugarEvento_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatLugarEvento_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatLugarEvento.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatLugarEventoDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatLugarEvento.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatLugarEventoDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatLugarEvento(RAU_CatLugarEventoDTO item)
        {
            try
            {
                RAU_CatLugarEvento regIn = new RAU_CatLugarEvento();
                regIn.iOrden = item.iOrden;
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatLugarEvento.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatLugarEvento");
                _cache?.Remove("Leer_RAU_CatLugarEvento_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatNivelAtencion> _repoRAU_CatNivelAtencion;
        public async Task<bool> Editar_RAU_CatNivelAtencion(RAU_CatNivelAtencionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatNivelAtencion.Obtener(c => c.iCveNivelAtencion == item.iCveNivelAtencion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatNivelAtencion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatNivelAtencion");
                    _cache?.Remove("Leer_RAU_CatNivelAtencion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatNivelAtencionDTO>> Leer_RAU_CatNivelAtencion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatNivelAtencion", async () =>
                    {
                        var qry = await _repoRAU_CatNivelAtencion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatNivelAtencionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatNivelAtencion.Consultar();
                return _mapper.Map<List<RAU_CatNivelAtencionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatNivelAtencionDTO>> Leer_RAU_CatNivelAtencion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatNivelAtencion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatNivelAtencion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatNivelAtencionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatNivelAtencion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatNivelAtencionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatNivelAtencion(RAU_CatNivelAtencionDTO item)
        {
            try
            {
                RAU_CatNivelAtencion regIn = new RAU_CatNivelAtencion();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatNivelAtencion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatNivelAtencion");
                _cache?.Remove("Leer_RAU_CatNivelAtencion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatProfesionalSalud> _repoRAU_CatProfesionalSalud;
        public async Task<bool> Editar_RAU_CatProfesionalSalud(RAU_CatProfesionalSaludDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatProfesionalSalud.Obtener(c => c.iCveProfesionalSalud == item.iCveProfesionalSalud);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatProfesionalSalud.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatProfesionalSalud");
                    _cache?.Remove("Leer_RAU_CatProfesionalSalud_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatProfesionalSaludDTO>> Leer_RAU_CatProfesionalSalud()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatProfesionalSalud", async () =>
                    {
                        var qry = await _repoRAU_CatProfesionalSalud.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatProfesionalSaludDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatProfesionalSalud.Consultar();
                return _mapper.Map<List<RAU_CatProfesionalSaludDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatProfesionalSaludDTO>> Leer_RAU_CatProfesionalSalud_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatProfesionalSalud_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatProfesionalSalud.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatProfesionalSaludDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatProfesionalSalud.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatProfesionalSaludDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatProfesionalSalud(RAU_CatProfesionalSaludDTO item)
        {
            try
            {
                RAU_CatProfesionalSalud regIn = new RAU_CatProfesionalSalud();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatProfesionalSalud.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatProfesionalSalud");
                _cache?.Remove("Leer_RAU_CatProfesionalSalud_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatProfesionalSaludIndico> _repoRAU_CatProfesionalSaludIndico;
        public async Task<bool> Editar_RAU_CatProfesionalSaludIndico(RAU_CatProfesionalSaludIndicoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatProfesionalSaludIndico.Obtener(c => c.iCveProfesionalSaludIndico == item.iCveProfesionalSaludIndico);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatProfesionalSaludIndico.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatProfesionalSaludIndico");
                    _cache?.Remove("Leer_RAU_CatProfesionalSaludIndico_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatProfesionalSaludIndicoDTO>> Leer_RAU_CatProfesionalSaludIndico()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatProfesionalSaludIndico", async () =>
                    {
                        var qry = await _repoRAU_CatProfesionalSaludIndico.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatProfesionalSaludIndicoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatProfesionalSaludIndico.Consultar();
                return _mapper.Map<List<RAU_CatProfesionalSaludIndicoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatProfesionalSaludIndicoDTO>> Leer_RAU_CatProfesionalSaludIndico_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatProfesionalSaludIndico_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatProfesionalSaludIndico.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatProfesionalSaludIndicoDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatProfesionalSaludIndico.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatProfesionalSaludIndicoDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatProfesionalSaludIndico(RAU_CatProfesionalSaludIndicoDTO item)
        {
            try
            {
                RAU_CatProfesionalSaludIndico regIn = new RAU_CatProfesionalSaludIndico();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatProfesionalSaludIndico.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatProfesionalSaludIndico");
                _cache?.Remove("Leer_RAU_CatProfesionalSaludIndico_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatSeccion> _repoRAU_CatSeccion;
        public async Task<bool> Editar_RAU_CatSeccion(RAU_CatSeccionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatSeccion.Obtener(c => c.iCveSeccion == item.iCveSeccion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescSeccion = item.cDescSeccion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatSeccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatSeccion");
                    _cache?.Remove("Leer_RAU_CatSeccion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatSeccionDTO>> Leer_RAU_CatSeccion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSeccion", async () =>
                    {
                        var qry = await _repoRAU_CatSeccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatSeccionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatSeccion.Consultar();
                return _mapper.Map<List<RAU_CatSeccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatSeccionDTO>> Leer_RAU_CatSeccion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSeccion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatSeccion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatSeccionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatSeccion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatSeccionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatSeccion(RAU_CatSeccionDTO item)
        {
            try
            {
                RAU_CatSeccion regIn = new RAU_CatSeccion();
                regIn.cDescSeccion = item.cDescSeccion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatSeccion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatSeccion");
                _cache?.Remove("Leer_RAU_CatSeccion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatSectorSalud> _repoRAU_CatSectorSalud;
        public async Task<bool> Editar_RAU_CatSectorSalud(RAU_CatSectorSaludDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatSectorSalud.Obtener(c => c.iCveSectorSalud == item.iCveSectorSalud);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatSectorSalud.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatSectorSalud");
                    _cache?.Remove("Leer_RAU_CatSectorSalud_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatSectorSaludDTO>> Leer_RAU_CatSectorSalud()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSectorSalud", async () =>
                    {
                        var qry = await _repoRAU_CatSectorSalud.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatSectorSaludDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatSectorSalud.Consultar();
                return _mapper.Map<List<RAU_CatSectorSaludDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatSectorSaludDTO>> Leer_RAU_CatSectorSalud_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSectorSalud_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatSectorSalud.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatSectorSaludDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatSectorSalud.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatSectorSaludDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatSectorSalud(RAU_CatSectorSaludDTO item)
        {
            try
            {
                RAU_CatSectorSalud regIn = new RAU_CatSectorSalud();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatSectorSalud.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatSectorSalud");
                _cache?.Remove("Leer_RAU_CatSectorSalud_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatSignosSintomas> _repoRAU_CatSignosSintomas;
        public async Task<bool> Editar_RAU_CatSignosSintomas(RAU_CatSignosSintomasDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatSignosSintomas.Obtener(c => c.iCveSignosSintomas == item.iCveSignosSintomas);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.iNumCatalogo = item.iNumCatalogo;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatSignosSintomas.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatSignosSintomas");
                    _cache?.Remove("Leer_RAU_CatSignosSintomas_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatSignosSintomasDTO>> Leer_RAU_CatSignosSintomas()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSignosSintomas", async () =>
                    {
                        var qry = await _repoRAU_CatSignosSintomas.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatSignosSintomasDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatSignosSintomas.Consultar();
                return _mapper.Map<List<RAU_CatSignosSintomasDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatSignosSintomasDTO>> Leer_RAU_CatSignosSintomas_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSignosSintomas_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatSignosSintomas.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatSignosSintomasDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatSignosSintomas.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatSignosSintomasDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatSignosSintomas(RAU_CatSignosSintomasDTO item)
        {
            try
            {
                RAU_CatSignosSintomas regIn = new RAU_CatSignosSintomas();
                regIn.iOrden = item.iOrden;
                regIn.iNumCatalogo = item.iNumCatalogo;
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatSignosSintomas.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatSignosSintomas");
                _cache?.Remove("Leer_RAU_CatSignosSintomas_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatSitioAnatomico> _repoRAU_CatSitioAnatomico;
        public async Task<bool> Editar_RAU_CatSitioAnatomico(RAU_CatSitioAnatomicoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatSitioAnatomico.Obtener(c => c.iCveSitioAnatomico == item.iCveSitioAnatomico);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.iCalificacion = item.iCalificacion;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatSitioAnatomico.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatSitioAnatomico");
                    _cache?.Remove("Leer_RAU_CatSitioAnatomico_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatSitioAnatomicoDTO>> Leer_RAU_CatSitioAnatomico()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSitioAnatomico", async () =>
                    {
                        var qry = await _repoRAU_CatSitioAnatomico.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatSitioAnatomicoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatSitioAnatomico.Consultar();
                return _mapper.Map<List<RAU_CatSitioAnatomicoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatSitioAnatomicoDTO>> Leer_RAU_CatSitioAnatomico_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatSitioAnatomico_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatSitioAnatomico.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatSitioAnatomicoDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatSitioAnatomico.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatSitioAnatomicoDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatSitioAnatomico(RAU_CatSitioAnatomicoDTO item)
        {
            try
            {
                RAU_CatSitioAnatomico regIn = new RAU_CatSitioAnatomico();
                regIn.iOrden = item.iOrden;
                regIn.iCalificacion = item.iCalificacion;
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatSitioAnatomico.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatSitioAnatomico");
                _cache?.Remove("Leer_RAU_CatSitioAnatomico_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatTipoLesion> _repoRAU_CatTipoLesion;
        public async Task<bool> Editar_RAU_CatTipoLesion(RAU_CatTipoLesionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatTipoLesion.Obtener(c => c.iCveTipoLesion == item.iCveTipoLesion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatTipoLesion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatTipoLesion");
                    _cache?.Remove("Leer_RAU_CatTipoLesion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatTipoLesionDTO>> Leer_RAU_CatTipoLesion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatTipoLesion", async () =>
                    {
                        var qry = await _repoRAU_CatTipoLesion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatTipoLesionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatTipoLesion.Consultar();
                return _mapper.Map<List<RAU_CatTipoLesionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatTipoLesionDTO>> Leer_RAU_CatTipoLesion_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatTipoLesion_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatTipoLesion.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatTipoLesionDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatTipoLesion.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatTipoLesionDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatTipoLesion(RAU_CatTipoLesionDTO item)
        {
            try
            {
                RAU_CatTipoLesion regIn = new RAU_CatTipoLesion();
                regIn.iOrden = item.iOrden;
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatTipoLesion.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatTipoLesion");
                _cache?.Remove("Leer_RAU_CatTipoLesion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<RAU_CatTipoObservador> _repoRAU_CatTipoObservador;
        public async Task<bool> Editar_RAU_CatTipoObservador(RAU_CatTipoObservadorDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatTipoObservador.Obtener(c => c.iCveTipoObservador == item.iCveTipoObservador);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescCatTipoObservador = item.cDescCatTipoObservador;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatTipoObservador.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatTipoObservador");
                    _cache?.Remove("Leer_RAU_CatTipoObservador_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<RAU_CatTipoObservadorDTO>> Leer_RAU_CatTipoObservador()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatTipoObservador", async () =>
                    {
                        var qry = await _repoRAU_CatTipoObservador.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatTipoObservadorDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatTipoObservador.Consultar();
                return _mapper.Map<List<RAU_CatTipoObservadorDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<RAU_CatTipoObservadorDTO>> Leer_RAU_CatTipoObservador_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatTipoObservador_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatTipoObservador.Consultar();
                        var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                        return _mapper.Map<List<RAU_CatTipoObservadorDTO>>(resultado);
                    }, TimeSpan.FromMinutes(60));
                }
                var qry = await _repoRAU_CatTipoObservador.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<RAU_CatTipoObservadorDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_RAU_CatTipoObservador(RAU_CatTipoObservadorDTO item)
        {
            try
            {
                RAU_CatTipoObservador regIn = new RAU_CatTipoObservador();
                regIn.cDescCatTipoObservador = item.cDescCatTipoObservador;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatTipoObservador.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatTipoObservador");
                _cache?.Remove("Leer_RAU_CatTipoObservador_Activo");
                return true;
            }
            catch { throw; }
        }
    
        public async Task<bool> Editar_RAU_CatDiagnosticoUnificado(RAU_CatDiagnosticoUnificadoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoRAU_CatDiagnosticoUnificado.Obtener(c => c.iCveDiagnosticoUnificado == item.iCveDiagnosticoUnificado);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoRAU_CatDiagnosticoUnificado.Editar(elementoOriginal);
                    _cache?.Remove("Leer_RAU_CatDiagnosticoUnificado");
                    _cache?.Remove("Leer_RAU_CatDiagnosticoUnificado_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<RAU_CatDiagnosticoUnificadoDTO>> Leer_RAU_CatDiagnosticoUnificado()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatDiagnosticoUnificado", async () =>
                    {
                        var qry = await _repoRAU_CatDiagnosticoUnificado.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<RAU_CatDiagnosticoUnificadoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoRAU_CatDiagnosticoUnificado.Consultar();
                return _mapper.Map<List<RAU_CatDiagnosticoUnificadoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<RAU_CatDiagnosticoUnificadoDTO>> Leer_RAU_CatDiagnosticoUnificado_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_RAU_CatDiagnosticoUnificado_Activo", async () =>
                    {
                        var qry = await _repoRAU_CatDiagnosticoUnificado.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<RAU_CatDiagnosticoUnificadoDTO>>(qry.ToList());
                    }, TimeSpan.FromMinutes(60));
                }
                var fallbackQry = await _repoRAU_CatDiagnosticoUnificado.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<RAU_CatDiagnosticoUnificadoDTO>>(fallbackQry.ToList());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_RAU_CatDiagnosticoUnificado(RAU_CatDiagnosticoUnificadoDTO item)
        {
            try
            {
                RAU_CatDiagnosticoUnificado regIn = new RAU_CatDiagnosticoUnificado();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo;
                await _repoRAU_CatDiagnosticoUnificado.Crear(regIn);
                _cache?.Remove("Leer_RAU_CatDiagnosticoUnificado");
                _cache?.Remove("Leer_RAU_CatDiagnosticoUnificado_Activo");
                return true;
            }
            catch { throw; }
        }
}
}

