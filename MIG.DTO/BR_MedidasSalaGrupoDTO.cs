using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_MedidasSalaGrupoDTO
{
    public int iCveMedidasSalaGrupo { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int? iCveSala { get; set; }

    public int? iNumCasosNinos { get; set; }

    public int? iNumCasosPersonal { get; set; }

    public int? iNumNinosExpuestos { get; set; }

    public int? iNumPersonalExpuesto { get; set; }

    public DateTime? dAislamientoInicio { get; set; }

    public DateTime? dAislamientoTermino { get; set; }

    public DateTime? dCierreTemporalInicio { get; set; }

    public DateTime? dCierreTemporalTermino { get; set; }

    public bool? bExaustivo { get; set; }

    public bool? bAislamiento { get; set; }

    public bool? bCierreTemporal { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual BR_RegistroDTO? iCveBroteGeneralNavigation { get; set; }

    public virtual CatSalasDTO? iCveSalaNavigation { get; set; }
}
