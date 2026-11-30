using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_RegistroFirmaEliminados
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

    public virtual SIRE_CatEstatusFirma? iCveEstatusFirmaNavigation { get; set; }

    public virtual SIRE_CatEstatusRegistro? iCveEstatusNavigation { get; set; }

    public virtual SIRE_CatPeriodosProgramacion? iCvePeriodoNavigation { get; set; }

    public virtual SIRE_Registro iCveRegistroNavigation { get; set; } = null!;

    public virtual SIRE_CatTipoRegistroRiesgo? iCveTipoRegistroRiesgoNavigation { get; set; }

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
