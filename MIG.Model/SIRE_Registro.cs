using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_Registro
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

    public virtual ICollection<SIRE_RegistroFirma> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirma>();

    public virtual ICollection<SIRE_RegistroFirmaEliminados> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminados>();

    public virtual SIRE_CatTipoRiesgo? iCveCatTipoRiesgoNavigation { get; set; }

    public virtual SIRE_CatEstatusRegistro? iCveEstatusNavigation { get; set; }

    public virtual Unidades? iCveUnicaNavigation { get; set; }
}
