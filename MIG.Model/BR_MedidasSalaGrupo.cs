using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_MedidasSalaGrupo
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

    public virtual BR_Registro? iCveBroteGeneralNavigation { get; set; }

    public virtual CatSalas? iCveSalaNavigation { get; set; }
}
