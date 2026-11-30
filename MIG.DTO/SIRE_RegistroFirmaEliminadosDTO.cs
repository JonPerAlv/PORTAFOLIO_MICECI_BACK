using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_RegistroFirmaEliminadosDTO
{
    public int iCveRegistroFirma { get; set; }

    public int iCveUnica { get; set; }

    public int iCvePersonaFirma { get; set; }

    public int iCveRegistro { get; set; }

    public string? cDescLocal { get; set; }

    public int? iCveEstatus { get; set; }

    public int? iCveEstatusFirma { get; set; }

    public DateTime? dFechaFirma { get; set; }

    public int? iNumFirmaGuard { get; set; }

    public int? iCveTipoRegistroRiesgo { get; set; }

    public int? iCvePeriodo { get; set; }

    public DateTime? dFechaIdentificacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime dFechaEliminacion { get; set; }

    public string? SolicitadoPor { get; set; }

    public virtual SIRE_CatEstatusFirmaDTO? iCveEstatusFirmaNavigation { get; set; }

    public virtual SIRE_CatEstatusRegistroDTO? iCveEstatusNavigation { get; set; }

    public virtual SIRE_CatPeriodosProgramacionDTO? iCvePeriodoNavigation { get; set; }

    public virtual SIRE_RegistroDTO iCveRegistroNavigation { get; set; } = null!;

    public virtual SIRE_CatTipoRegistroRiesgoDTO? iCveTipoRegistroRiesgoNavigation { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
