using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_RegistroDTO
{
    public int iCveRegistro { get; set; }

    public int? iCveUnica { get; set; }

    public int? iCveCatTipoRiesgo { get; set; }

    public string? cLatitud { get; set; }

    public string? cLongitud { get; set; }

    public string? cDescLocal { get; set; }

    public int? iCveEstatus { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public double? fDistanciaGuarderia { get; set; }

    public DateTime? dFechaIdentificacion { get; set; }

    public double? fDistanciaReal { get; set; }

    public bool? bRiesgoAlto { get; set; }

    public virtual ICollection<SIRE_RegistroFirmaDTO> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirmaDTO>();

    public virtual ICollection<SIRE_RegistroFirmaEliminadosDTO> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminadosDTO>();

    public virtual SIRE_CatTipoRiesgoDTO? iCveCatTipoRiesgoNavigation { get; set; }

    public virtual SIRE_CatEstatusRegistroDTO? iCveEstatusNavigation { get; set; }

    public virtual UnidadesDTO? iCveUnicaNavigation { get; set; }
}
