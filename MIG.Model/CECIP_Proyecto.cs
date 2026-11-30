using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_Proyecto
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

    public virtual ICollection<CECIP_HistorialEstatus> CECIP_HistorialEstatus { get; set; } = new List<CECIP_HistorialEstatus>();

    public virtual ICollection<CECIP_ProyectoDescartes> CECIP_ProyectoDescartes { get; set; } = new List<CECIP_ProyectoDescartes>();

    public virtual ICollection<CECIP_ProyectoImagen> CECIP_ProyectoImagen { get; set; } = new List<CECIP_ProyectoImagen>();

    public virtual ICollection<CECIP_ProyectoObservacion> CECIP_ProyectoObservacion { get; set; } = new List<CECIP_ProyectoObservacion>();

    public virtual ICollection<CECIP_ProyectoRespuesta> CECIP_ProyectoRespuesta { get; set; } = new List<CECIP_ProyectoRespuesta>();

    public virtual ICollection<CECIP_ProyectoSeccionAvance> CECIP_ProyectoSeccionAvance { get; set; } = new List<CECIP_ProyectoSeccionAvance>();

    public virtual Cat_INEGI_Municipios? c { get; set; }

    public virtual CatLocalidades? cCve { get; set; }

    public virtual CatDelegaciones? cCveDelegacionNavigation { get; set; }

    public virtual Cat_INEGI_Entidades? cEFE_KEYNavigation { get; set; }

    public virtual Cat_INEGI_Localidades? cNavigation { get; set; }

    public virtual CECIP_CatEstatusProyecto iCveEstatusProyectoNavigation { get; set; } = null!;

    public virtual CECIP_CatDonTipoDonante? iCveTipoDonanteNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
