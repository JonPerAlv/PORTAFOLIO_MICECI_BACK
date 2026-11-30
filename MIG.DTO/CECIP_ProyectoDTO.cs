using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_ProyectoDTO
{
    public int iCveProyecto { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cUnidad { get; set; }

    public string? cMP { get; set; }

    public int? iCapacidad { get; set; }

    public double? fSuperficie { get; set; }

    public string? cDireccion { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public int iCveEstatusProyecto { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public string? cAccionesARealizar { get; set; }

    public int? iCveTipoPropiedad { get; set; }

    public int? iCveTipoCECI { get; set; }

    public string? cEFE_KEY { get; set; }

    public string? cMUN_KEY { get; set; }

    public string? cLOC_KEY { get; set; }

    public double? fSuperficieConstruccion { get; set; }

    public bool? bRequiereSubdivision { get; set; }

    public int? iCveTipoDonante { get; set; }

    public string? cRFI { get; set; }

    public string? cNombreUnidadReserva { get; set; }

    public int? iCvePrioridad { get; set; }

    public DateTime? dFechaInicioProyecto { get; set; }

    public DateTime? dFechaInicioProbableObra { get; set; }

    public int? iCvePredio { get; set; }

    public string? cMedioIngreso { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public string? cMotivoCancelacion { get; set; }

    public DateTime? dFechaCancelacion { get; set; }

    public virtual ICollection<CECIP_HistorialEstatusDTO> CECIP_HistorialEstatus { get; set; } = new List<CECIP_HistorialEstatusDTO>();

    public virtual ICollection<CECIP_ProyectoDescartesDTO> CECIP_ProyectoDescartes { get; set; } = new List<CECIP_ProyectoDescartesDTO>();

    public virtual ICollection<CECIP_ProyectoImagenDTO> CECIP_ProyectoImagen { get; set; } = new List<CECIP_ProyectoImagenDTO>();

    public virtual ICollection<CECIP_ProyectoObservacionDTO> CECIP_ProyectoObservacion { get; set; } = new List<CECIP_ProyectoObservacionDTO>();

    public virtual ICollection<CECIP_ProyectoRespuestaDTO> CECIP_ProyectoRespuesta { get; set; } = new List<CECIP_ProyectoRespuestaDTO>();

    public virtual ICollection<CECIP_ProyectoSeccionAvanceDTO> CECIP_ProyectoSeccionAvance { get; set; } = new List<CECIP_ProyectoSeccionAvanceDTO>();

    public virtual Cat_INEGI_MunicipiosDTO? c { get; set; }

    public virtual CatLocalidadesDTO? cCve { get; set; }

    public virtual CatDelegacionesDTO? cCveDelegacionNavigation { get; set; }

    public virtual Cat_INEGI_EntidadesDTO? cEFE_KEYNavigation { get; set; }

    public virtual Cat_INEGI_LocalidadesDTO? cNavigation { get; set; }

    public virtual CECIP_CatEstatusProyectoDTO iCveEstatusProyectoNavigation { get; set; } = null!;

    public virtual CECIP_CatDonTipoDonanteDTO? iCveTipoDonanteNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
