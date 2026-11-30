using MIG.Utility;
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
namespace MIG.BLL.Servicios
{
    public class BR_CatalogosService : IBR_CatalogosService
    {
        private readonly IMapper _mapper;
        private readonly IGenericRepository<BR_CatCampos> _repoBR_CatCampos;
        private readonly IGenericRepository<BR_CatDiagnosticoUnificado> _repoBR_CatDiagnosticoUnificado;
        private readonly MIG.Utility.ICacheService _cache;

        public BR_CatalogosService(IMapper mapper, IGenericRepository<BR_CatCampos> repoBR_CatCampos, IGenericRepository<BR_CatCensoEstatus> repoBR_CatCensoEstatus, IGenericRepository<BR_CatEstatus> repoBR_CatEstatus, IGenericRepository<BR_CatEstatusObservacion> repoBR_CatEstatusObservacion, IGenericRepository<BR_CatFactorRiesgo> repoBR_CatFactorRiesgo, IGenericRepository<BR_CatFuenteContagio> repoBR_CatFuenteContagio, IGenericRepository<BR_CatHerramienta> repoBR_CatHerramienta, IGenericRepository<BR_CatMedidasAccion> repoBR_CatMedidasAccion, IGenericRepository<BR_CatMedidasInstrucciones> repoBR_CatMedidasInstrucciones, IGenericRepository<BR_CatMedioNotificacion> repoBR_CatMedioNotificacion, IGenericRepository<BR_CatPatologia> repoBR_CatPatologia, IGenericRepository<BR_CatSeccion> repoBR_CatSeccion, IGenericRepository<BR_CatTipoManejo> repoBR_CatTipoManejo, IGenericRepository<BR_CatTipoMuestra> repoBR_CatTipoMuestra, IGenericRepository<BR_CatTipoObservador> repoBR_CatTipoObservador, IGenericRepository<BR_CatTipoPersona> repoBR_CatTipoPersona, IGenericRepository<BR_CatDiagnosticoUnificado> repoBR_CatDiagnosticoUnificado, MIG.Utility.ICacheService cache = null)
        {
            _mapper = mapper;
            _cache = cache;
            _repoBR_CatCampos = repoBR_CatCampos;
            _repoBR_CatCensoEstatus = repoBR_CatCensoEstatus;
            _repoBR_CatEstatus = repoBR_CatEstatus;
            _repoBR_CatEstatusObservacion = repoBR_CatEstatusObservacion;
            _repoBR_CatFactorRiesgo = repoBR_CatFactorRiesgo;
            _repoBR_CatFuenteContagio = repoBR_CatFuenteContagio;
            _repoBR_CatHerramienta = repoBR_CatHerramienta;
            _repoBR_CatMedidasAccion = repoBR_CatMedidasAccion;
            _repoBR_CatMedidasInstrucciones = repoBR_CatMedidasInstrucciones;
            _repoBR_CatMedioNotificacion = repoBR_CatMedioNotificacion;
            _repoBR_CatPatologia = repoBR_CatPatologia;
            _repoBR_CatSeccion = repoBR_CatSeccion;
            _repoBR_CatTipoManejo = repoBR_CatTipoManejo;
            _repoBR_CatTipoMuestra = repoBR_CatTipoMuestra;
            _repoBR_CatTipoObservador = repoBR_CatTipoObservador;
            _repoBR_CatTipoPersona = repoBR_CatTipoPersona;
            _repoBR_CatDiagnosticoUnificado = repoBR_CatDiagnosticoUnificado;
        }
        public async Task<bool> Editar_BR_CatCampos(BR_CatCamposDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatCampos.Obtener(c => c.iCveCampo == item.iCveCampo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCveSeccion = item.iCveSeccion;
                    elementoOriginal.cDescCampo = item.cDescCampo;
                    elementoOriginal.cControl = item.cControl;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatCampos.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatCampos");
                    _cache?.Remove("Leer_BR_CatCampos_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatCamposDTO>> Leer_BR_CatCampos()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatCampos", async () =>
                    {
                        var qry = await _repoBR_CatCampos.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatCamposDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatCampos.Consultar();
                return _mapper.Map<List<BR_CatCamposDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatCamposDTO>> Leer_BR_CatCampos_Activo()
        {
            try
            {
                var qry = await _repoBR_CatCampos.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatCamposDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatCampos(BR_CatCamposDTO item)
        {
            try
            {
                BR_CatCampos regIn = new BR_CatCampos();
                regIn.iCveSeccion = item.iCveSeccion;
                regIn.cDescCampo = item.cDescCampo;
                regIn.cControl = item.cControl;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatCampos.Crear(regIn);
                _cache?.Remove("Leer_BR_CatCampos");
                _cache?.Remove("Leer_BR_CatCampos_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatCensoEstatus> _repoBR_CatCensoEstatus;
        public async Task<bool> Editar_BR_CatCensoEstatus(BR_CatCensoEstatusDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatCensoEstatus.Obtener(c => c.iCveEstatusCenso == item.iCveEstatusCenso);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescCensoEstatus = item.cDescCensoEstatus;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatCensoEstatus.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatCensoEstatus");
                    _cache?.Remove("Leer_BR_CatCensoEstatus_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatCensoEstatusDTO>> Leer_BR_CatCensoEstatus()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatCensoEstatus", async () =>
                    {
                        var qry = await _repoBR_CatCensoEstatus.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatCensoEstatusDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatCensoEstatus.Consultar();
                return _mapper.Map<List<BR_CatCensoEstatusDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatCensoEstatusDTO>> Leer_BR_CatCensoEstatus_Activo()
        {
            try
            {
                var qry = await _repoBR_CatCensoEstatus.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatCensoEstatusDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatCensoEstatus(BR_CatCensoEstatusDTO item)
        {
            try
            {
                BR_CatCensoEstatus regIn = new BR_CatCensoEstatus();
                regIn.cDescCensoEstatus = item.cDescCensoEstatus;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatCensoEstatus.Crear(regIn);
                _cache?.Remove("Leer_BR_CatCensoEstatus");
                _cache?.Remove("Leer_BR_CatCensoEstatus_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatEstatus> _repoBR_CatEstatus;
        public async Task<bool> Editar_BR_CatEstatus(BR_CatEstatusDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatEstatus.Obtener(c => c.iCveEstatus == item.iCveEstatus);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescEstatus = item.cDescEstatus;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatEstatus.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatEstatus");
                    _cache?.Remove("Leer_BR_CatEstatus_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatEstatusDTO>> Leer_BR_CatEstatus()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatEstatus", async () =>
                    {
                        var qry = await _repoBR_CatEstatus.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatEstatusDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatEstatus.Consultar();
                return _mapper.Map<List<BR_CatEstatusDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatEstatusDTO>> Leer_BR_CatEstatus_Activo()
        {
            try
            {
                var qry = await _repoBR_CatEstatus.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatEstatusDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatEstatus(BR_CatEstatusDTO item)
        {
            try
            {
                BR_CatEstatus regIn = new BR_CatEstatus();
                regIn.cDescEstatus = item.cDescEstatus;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatEstatus.Crear(regIn);
                _cache?.Remove("Leer_BR_CatEstatus");
                _cache?.Remove("Leer_BR_CatEstatus_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatEstatusObservacion> _repoBR_CatEstatusObservacion;
        public async Task<bool> Editar_BR_CatEstatusObservacion(BR_CatEstatusObservacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatEstatusObservacion.Obtener(c => c.iCveEstatusObservacion == item.iCveEstatusObservacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescEstatusObservacion = item.cDescEstatusObservacion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatEstatusObservacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatEstatusObservacion");
                    _cache?.Remove("Leer_BR_CatEstatusObservacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatEstatusObservacionDTO>> Leer_BR_CatEstatusObservacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatEstatusObservacion", async () =>
                    {
                        var qry = await _repoBR_CatEstatusObservacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatEstatusObservacionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatEstatusObservacion.Consultar();
                return _mapper.Map<List<BR_CatEstatusObservacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatEstatusObservacionDTO>> Leer_BR_CatEstatusObservacion_Activo()
        {
            try
            {
                var qry = await _repoBR_CatEstatusObservacion.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatEstatusObservacionDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatEstatusObservacion(BR_CatEstatusObservacionDTO item)
        {
            try
            {
                BR_CatEstatusObservacion regIn = new BR_CatEstatusObservacion();
                regIn.cDescEstatusObservacion = item.cDescEstatusObservacion;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatEstatusObservacion.Crear(regIn);
                _cache?.Remove("Leer_BR_CatEstatusObservacion");
                _cache?.Remove("Leer_BR_CatEstatusObservacion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatFactorRiesgo> _repoBR_CatFactorRiesgo;
        public async Task<bool> Editar_BR_CatFactorRiesgo(BR_CatFactorRiesgoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatFactorRiesgo.Obtener(c => c.iCveFactorRiesgo == item.iCveFactorRiesgo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescFactorRiesgo = item.cDescFactorRiesgo;
                    elementoOriginal.cAbreviatura = item.cAbreviatura;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatFactorRiesgo.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatFactorRiesgo");
                    _cache?.Remove("Leer_BR_CatFactorRiesgo_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatFactorRiesgoDTO>> Leer_BR_CatFactorRiesgo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatFactorRiesgo", async () =>
                    {
                        var qry = await _repoBR_CatFactorRiesgo.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatFactorRiesgoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatFactorRiesgo.Consultar();
                return _mapper.Map<List<BR_CatFactorRiesgoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatFactorRiesgoDTO>> Leer_BR_CatFactorRiesgo_Activo()
        {
            try
            {
                var qry = await _repoBR_CatFactorRiesgo.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatFactorRiesgoDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatFactorRiesgo(BR_CatFactorRiesgoDTO item)
        {
            try
            {
                BR_CatFactorRiesgo regIn = new BR_CatFactorRiesgo();
                regIn.cDescFactorRiesgo = item.cDescFactorRiesgo;
                regIn.cAbreviatura = item.cAbreviatura;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatFactorRiesgo.Crear(regIn);
                _cache?.Remove("Leer_BR_CatFactorRiesgo");
                _cache?.Remove("Leer_BR_CatFactorRiesgo_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatFuenteContagio> _repoBR_CatFuenteContagio;
        public async Task<bool> Editar_BR_CatFuenteContagio(BR_CatFuenteContagioDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatFuenteContagio.Obtener(c => c.iCveFuenteContagio == item.iCveFuenteContagio);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescFuenteContagio = item.cDescFuenteContagio;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatFuenteContagio.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatFuenteContagio");
                    _cache?.Remove("Leer_BR_CatFuenteContagio_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatFuenteContagioDTO>> Leer_BR_CatFuenteContagio()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatFuenteContagio", async () =>
                    {
                        var qry = await _repoBR_CatFuenteContagio.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatFuenteContagioDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatFuenteContagio.Consultar();
                return _mapper.Map<List<BR_CatFuenteContagioDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatFuenteContagioDTO>> Leer_BR_CatFuenteContagio_Activo()
        {
            try
            {
                var qry = await _repoBR_CatFuenteContagio.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatFuenteContagioDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatFuenteContagio(BR_CatFuenteContagioDTO item)
        {
            try
            {
                BR_CatFuenteContagio regIn = new BR_CatFuenteContagio();
                regIn.cDescFuenteContagio = item.cDescFuenteContagio;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatFuenteContagio.Crear(regIn);
                _cache?.Remove("Leer_BR_CatFuenteContagio");
                _cache?.Remove("Leer_BR_CatFuenteContagio_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatHerramienta> _repoBR_CatHerramienta;
        public async Task<bool> Editar_BR_CatHerramienta(BR_CatHerramientaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatHerramienta.Obtener(c => c.iCveCatHerramienta == item.iCveCatHerramienta);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescHerramienta = item.cDescHerramienta;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatHerramienta.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatHerramienta");
                    _cache?.Remove("Leer_BR_CatHerramienta_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatHerramientaDTO>> Leer_BR_CatHerramienta()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatHerramienta", async () =>
                    {
                        var qry = await _repoBR_CatHerramienta.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatHerramientaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatHerramienta.Consultar();
                return _mapper.Map<List<BR_CatHerramientaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<List<BR_CatHerramientaDTO>> Leer_BR_CatHerramienta_Activo()
        {
            try
            {
                var qry = await _repoBR_CatHerramienta.Consultar();
                var resultado = await qry.AsNoTracking().Where(f => f.bActivo == true).ToListAsync();
                return _mapper.Map<List<BR_CatHerramientaDTO>>(resultado);
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatHerramienta(BR_CatHerramientaDTO item)
        {
            try
            {
                BR_CatHerramienta regIn = new BR_CatHerramienta();
                regIn.cDescHerramienta = item.cDescHerramienta;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatHerramienta.Crear(regIn);
                _cache?.Remove("Leer_BR_CatHerramienta");
                _cache?.Remove("Leer_BR_CatHerramienta_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatMedidasAccion> _repoBR_CatMedidasAccion;
        public async Task<bool> Editar_BR_CatMedidasAccion(BR_CatMedidasAccionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatMedidasAccion.Obtener(c => c.iCveMedidasAccion == item.iCveMedidasAccion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iTipoMedida = item.iTipoMedida;
                    elementoOriginal.cDescMedidasAccion = item.cDescMedidasAccion;
                    elementoOriginal.cAbreviatura = item.cAbreviatura;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatMedidasAccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatMedidasAccion");
                    _cache?.Remove("Leer_BR_CatMedidasAccion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatMedidasAccionDTO>> Leer_BR_CatMedidasAccion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatMedidasAccion", async () =>
                    {
                        var qry = await _repoBR_CatMedidasAccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatMedidasAccionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatMedidasAccion.Consultar();
                return _mapper.Map<List<BR_CatMedidasAccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatMedidasAccionDTO>> Leer_BR_CatMedidasAccion_Activo()
        {
            try
            {
                var qry = await _repoBR_CatMedidasAccion.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatMedidasAccionDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatMedidasAccion(BR_CatMedidasAccionDTO item)
        {
            try
            {
                BR_CatMedidasAccion regIn = new BR_CatMedidasAccion();
                regIn.iTipoMedida = item.iTipoMedida;
                regIn.cDescMedidasAccion = item.cDescMedidasAccion;
                regIn.cAbreviatura = item.cAbreviatura;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatMedidasAccion.Crear(regIn);
                _cache?.Remove("Leer_BR_CatMedidasAccion");
                _cache?.Remove("Leer_BR_CatMedidasAccion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatMedidasInstrucciones> _repoBR_CatMedidasInstrucciones;
        public async Task<bool> Editar_BR_CatMedidasInstrucciones(BR_CatMedidasInstruccionesDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatMedidasInstrucciones.Obtener(c => c.iCveMedidasInstrucciones == item.iCveMedidasInstrucciones);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iCveMedidasAccion = item.iCveMedidasAccion;
                    elementoOriginal.cDescMedidasInstrucciones = item.cDescMedidasInstrucciones;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatMedidasInstrucciones.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatMedidasInstrucciones");
                    _cache?.Remove("Leer_BR_CatMedidasInstrucciones_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatMedidasInstruccionesDTO>> Leer_BR_CatMedidasInstrucciones()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatMedidasInstrucciones", async () =>
                    {
                        var qry = await _repoBR_CatMedidasInstrucciones.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatMedidasInstruccionesDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatMedidasInstrucciones.Consultar();
                return _mapper.Map<List<BR_CatMedidasInstruccionesDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatMedidasInstruccionesDTO>> Leer_BR_CatMedidasInstrucciones_Activo()
        {
            try
            {
                var qry = await _repoBR_CatMedidasInstrucciones.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatMedidasInstruccionesDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatMedidasInstrucciones(BR_CatMedidasInstruccionesDTO item)
        {
            try
            {
                BR_CatMedidasInstrucciones regIn = new BR_CatMedidasInstrucciones();
                regIn.iCveMedidasAccion = item.iCveMedidasAccion;
                regIn.cDescMedidasInstrucciones = item.cDescMedidasInstrucciones;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatMedidasInstrucciones.Crear(regIn);
                _cache?.Remove("Leer_BR_CatMedidasInstrucciones");
                _cache?.Remove("Leer_BR_CatMedidasInstrucciones_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatMedioNotificacion> _repoBR_CatMedioNotificacion;
        public async Task<bool> Editar_BR_CatMedioNotificacion(BR_CatMedioNotificacionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatMedioNotificacion.Obtener(c => c.iCveMedioNotificacion == item.iCveMedioNotificacion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescMedioNotificacion = item.cDescMedioNotificacion;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    await _repoBR_CatMedioNotificacion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatMedioNotificacion");
                    _cache?.Remove("Leer_BR_CatMedioNotificacion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatMedioNotificacionDTO>> Leer_BR_CatMedioNotificacion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatMedioNotificacion", async () =>
                    {
                        var qry = await _repoBR_CatMedioNotificacion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatMedioNotificacionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatMedioNotificacion.Consultar();
                return _mapper.Map<List<BR_CatMedioNotificacionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatMedioNotificacionDTO>> Leer_BR_CatMedioNotificacion_Activo()
        {
            try
            {
                var qry = await _repoBR_CatMedioNotificacion.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatMedioNotificacionDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatMedioNotificacion(BR_CatMedioNotificacionDTO item)
        {
            try
            {
                BR_CatMedioNotificacion regIn = new BR_CatMedioNotificacion();
                regIn.cDescMedioNotificacion = item.cDescMedioNotificacion;
                regIn.bActivo = item.bActivo;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                await _repoBR_CatMedioNotificacion.Crear(regIn);
                _cache?.Remove("Leer_BR_CatMedioNotificacion");
                _cache?.Remove("Leer_BR_CatMedioNotificacion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatPatologia> _repoBR_CatPatologia;
        public async Task<bool> Editar_BR_CatPatologia(BR_CatPatologiaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatPatologia.Obtener(c => c.iCvePatologia == item.iCvePatologia);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescPatologia = item.cDescPatologia;
                    elementoOriginal.iEPIClave = item.iEPIClave;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    elementoOriginal.bPatologiaResumida = item.bPatologiaResumida;
                    await _repoBR_CatPatologia.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatPatologia");
                    _cache?.Remove("Leer_BR_CatPatologia_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatPatologiaDTO>> Leer_BR_CatPatologia()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatPatologia", async () =>
                    {
                        var qry = await _repoBR_CatPatologia.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatPatologiaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatPatologia.Consultar();
                return _mapper.Map<List<BR_CatPatologiaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatPatologiaDTO>> Leer_BR_CatPatologia_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("BR_CatPatologia_Activo", async () =>
                    {
                        var qry = await _repoBR_CatPatologia.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<BR_CatPatologiaDTO>>(qry.ToList());
                    }, TimeSpan.FromHours(1));
                }
                var fallbackQry = await _repoBR_CatPatologia.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatPatologiaDTO>>(fallbackQry.ToList());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatPatologiaDTO>> Leer_BR_CatPatologia_Resumida()
        {
            try
            {
                var qry = await _repoBR_CatPatologia.Consultar(f => f.bActivo == true && f.bPatologiaResumida == true);
                return _mapper.Map<List<BR_CatPatologiaDTO>>(qry.ToList());
            }
            catch { throw; }
        }

        
        public async Task<bool> Editar_BR_CatDiagnosticoUnificado(BR_CatDiagnosticoUnificadoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatDiagnosticoUnificado.Obtener(c => c.iCveDiagnosticoUnificado == item.iCveDiagnosticoUnificado);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescripcion = item.cDescripcion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatDiagnosticoUnificado.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatDiagnosticoUnificado");
                    _cache?.Remove("BR_CatDiagnosticoUnificado_Activo");
                    _cache?.Remove("Leer_BR_CatDiagnosticoUnificado_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }

        public async Task<List<BR_CatDiagnosticoUnificadoDTO>> Leer_BR_CatDiagnosticoUnificado()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatDiagnosticoUnificado", async () =>
                    {
                        var qry = await _repoBR_CatDiagnosticoUnificado.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatDiagnosticoUnificadoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatDiagnosticoUnificado.Consultar();
                return _mapper.Map<List<BR_CatDiagnosticoUnificadoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }

        public async Task<bool> Registro_BR_CatDiagnosticoUnificado(BR_CatDiagnosticoUnificadoDTO item)
        {
            try
            {
                BR_CatDiagnosticoUnificado regIn = new BR_CatDiagnosticoUnificado();
                regIn.cDescripcion = item.cDescripcion;
                regIn.bActivo = item.bActivo ?? true;
                await _repoBR_CatDiagnosticoUnificado.Crear(regIn);
                _cache?.Remove("Leer_BR_CatDiagnosticoUnificado");
                _cache?.Remove("BR_CatDiagnosticoUnificado_Activo");
                _cache?.Remove("Leer_BR_CatDiagnosticoUnificado_Activo");
                return true;
            }
            catch { throw; }
        }

public async Task<List<BR_CatDiagnosticoUnificadoDTO>> Leer_BR_CatDiagnosticoUnificado_Activo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("BR_CatDiagnosticoUnificado_Activo", async () =>
                    {
                        var qry = await _repoBR_CatDiagnosticoUnificado.Consultar(f => f.bActivo == true);
                        return _mapper.Map<List<BR_CatDiagnosticoUnificadoDTO>>(qry.ToList());
                    }, TimeSpan.FromHours(1));
                }
                var fallbackQry = await _repoBR_CatDiagnosticoUnificado.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatDiagnosticoUnificadoDTO>>(fallbackQry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatPatologia(BR_CatPatologiaDTO item)
        {
            try
            {
                BR_CatPatologia regIn = new BR_CatPatologia();
                regIn.cDescPatologia = item.cDescPatologia;
                regIn.iEPIClave = item.iEPIClave;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                regIn.bPatologiaResumida = item.bPatologiaResumida;
                await _repoBR_CatPatologia.Crear(regIn);
                _cache?.Remove("Leer_BR_CatPatologia");
                _cache?.Remove("Leer_BR_CatPatologia_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatSeccion> _repoBR_CatSeccion;
        public async Task<bool> Editar_BR_CatSeccion(BR_CatSeccionDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatSeccion.Obtener(c => c.iCveSeccion == item.iCveSeccion);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescSeccion = item.cDescSeccion;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatSeccion.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatSeccion");
                    _cache?.Remove("Leer_BR_CatSeccion_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatSeccionDTO>> Leer_BR_CatSeccion()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatSeccion", async () =>
                    {
                        var qry = await _repoBR_CatSeccion.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatSeccionDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatSeccion.Consultar();
                return _mapper.Map<List<BR_CatSeccionDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatSeccionDTO>> Leer_BR_CatSeccion_Activo()
        {
            try
            {
                var qry = await _repoBR_CatSeccion.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatSeccionDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatSeccion(BR_CatSeccionDTO item)
        {
            try
            {
                BR_CatSeccion regIn = new BR_CatSeccion();
                regIn.cDescSeccion = item.cDescSeccion;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatSeccion.Crear(regIn);
                _cache?.Remove("Leer_BR_CatSeccion");
                _cache?.Remove("Leer_BR_CatSeccion_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatTipoManejo> _repoBR_CatTipoManejo;
        public async Task<bool> Editar_BR_CatTipoManejo(BR_CatTipoManejoDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatTipoManejo.Obtener(c => c.iCveTipoManejo == item.iCveTipoManejo);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoManejo = item.cDescTipoManejo;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatTipoManejo.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatTipoManejo");
                    _cache?.Remove("Leer_BR_CatTipoManejo_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatTipoManejoDTO>> Leer_BR_CatTipoManejo()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatTipoManejo", async () =>
                    {
                        var qry = await _repoBR_CatTipoManejo.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatTipoManejoDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatTipoManejo.Consultar();
                return _mapper.Map<List<BR_CatTipoManejoDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatTipoManejoDTO>> Leer_BR_CatTipoManejo_Activo()
        {
            try
            {
                var qry = await _repoBR_CatTipoManejo.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatTipoManejoDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatTipoManejo(BR_CatTipoManejoDTO item)
        {
            try
            {
                BR_CatTipoManejo regIn = new BR_CatTipoManejo();
                regIn.cDescTipoManejo = item.cDescTipoManejo;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatTipoManejo.Crear(regIn);
                _cache?.Remove("Leer_BR_CatTipoManejo");
                _cache?.Remove("Leer_BR_CatTipoManejo_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatTipoMuestra> _repoBR_CatTipoMuestra;
        public async Task<bool> Editar_BR_CatTipoMuestra(BR_CatTipoMuestraDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatTipoMuestra.Obtener(c => c.iCveTipoMuestra == item.iCveTipoMuestra);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoMuestra = item.cDescTipoMuestra;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatTipoMuestra.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatTipoMuestra");
                    _cache?.Remove("Leer_BR_CatTipoMuestra_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatTipoMuestraDTO>> Leer_BR_CatTipoMuestra()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatTipoMuestra", async () =>
                    {
                        var qry = await _repoBR_CatTipoMuestra.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatTipoMuestraDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatTipoMuestra.Consultar();
                return _mapper.Map<List<BR_CatTipoMuestraDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatTipoMuestraDTO>> Leer_BR_CatTipoMuestra_Activo()
        {
            try
            {
                var qry = await _repoBR_CatTipoMuestra.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatTipoMuestraDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatTipoMuestra(BR_CatTipoMuestraDTO item)
        {
            try
            {
                BR_CatTipoMuestra regIn = new BR_CatTipoMuestra();
                regIn.cDescTipoMuestra = item.cDescTipoMuestra;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatTipoMuestra.Crear(regIn);
                _cache?.Remove("Leer_BR_CatTipoMuestra");
                _cache?.Remove("Leer_BR_CatTipoMuestra_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatTipoObservador> _repoBR_CatTipoObservador;
        public async Task<bool> Editar_BR_CatTipoObservador(BR_CatTipoObservadorDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatTipoObservador.Obtener(c => c.iCveTipoObservador == item.iCveTipoObservador);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoObservador = item.cDescTipoObservador;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatTipoObservador.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatTipoObservador");
                    _cache?.Remove("Leer_BR_CatTipoObservador_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatTipoObservadorDTO>> Leer_BR_CatTipoObservador()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatTipoObservador", async () =>
                    {
                        var qry = await _repoBR_CatTipoObservador.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatTipoObservadorDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatTipoObservador.Consultar();
                return _mapper.Map<List<BR_CatTipoObservadorDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatTipoObservadorDTO>> Leer_BR_CatTipoObservador_Activo()
        {
            try
            {
                var qry = await _repoBR_CatTipoObservador.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatTipoObservadorDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatTipoObservador(BR_CatTipoObservadorDTO item)
        {
            try
            {
                BR_CatTipoObservador regIn = new BR_CatTipoObservador();
                regIn.cDescTipoObservador = item.cDescTipoObservador;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatTipoObservador.Crear(regIn);
                _cache?.Remove("Leer_BR_CatTipoObservador");
                _cache?.Remove("Leer_BR_CatTipoObservador_Activo");
                return true;
            }
            catch { throw; }
        }
        private readonly IGenericRepository<BR_CatTipoPersona> _repoBR_CatTipoPersona;
        public async Task<bool> Editar_BR_CatTipoPersona(BR_CatTipoPersonaDTO item)
        {
            try
            {
                var elementoOriginal = await _repoBR_CatTipoPersona.Obtener(c => c.iCveTipoPersona == item.iCveTipoPersona);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescTipoPersona = item.cDescTipoPersona;
                    elementoOriginal.iOrdenMuestra = item.iOrdenMuestra;
                    elementoOriginal.bActivo = item.bActivo;
                    await _repoBR_CatTipoPersona.Editar(elementoOriginal);
                    _cache?.Remove("Leer_BR_CatTipoPersona");
                    _cache?.Remove("Leer_BR_CatTipoPersona_Activo");
                    return true;
                }
            }
            catch { throw; }
            return false;
        }
        public async Task<List<BR_CatTipoPersonaDTO>> Leer_BR_CatTipoPersona()
        {
            try
            {
                if (_cache != null)
                {
                    return await _cache.GetOrCreateAsync("Leer_BR_CatTipoPersona", async () =>
                    {
                        var qry = await _repoBR_CatTipoPersona.Consultar();
                        var res = await qry.AsNoTracking().ToListAsync();
                        return _mapper.Map<List<BR_CatTipoPersonaDTO>>(res);
                    }, TimeSpan.FromMinutes(60));
                }
                var qryDirecto = await _repoBR_CatTipoPersona.Consultar();
                return _mapper.Map<List<BR_CatTipoPersonaDTO>>(await qryDirecto.AsNoTracking().ToListAsync());
            }
            catch { throw; }
        }
        public async Task<List<BR_CatTipoPersonaDTO>> Leer_BR_CatTipoPersona_Activo()
        {
            try
            {
                var qry = await _repoBR_CatTipoPersona.Consultar(f => f.bActivo == true);
                return _mapper.Map<List<BR_CatTipoPersonaDTO>>(qry.ToList());
            }
            catch { throw; }
        }
        public async Task<bool> Registro_BR_CatTipoPersona(BR_CatTipoPersonaDTO item)
        {
            try
            {
                BR_CatTipoPersona regIn = new BR_CatTipoPersona();
                regIn.cDescTipoPersona = item.cDescTipoPersona;
                regIn.iOrdenMuestra = item.iOrdenMuestra;
                regIn.bActivo = item.bActivo;
                await _repoBR_CatTipoPersona.Crear(regIn);
                _cache?.Remove("Leer_BR_CatTipoPersona");
                _cache?.Remove("Leer_BR_CatTipoPersona_Activo");
                return true;
            }
            catch { throw; }
        }
    }
}

