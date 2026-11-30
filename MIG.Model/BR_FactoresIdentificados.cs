using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_FactoresIdentificados
{
    public int iCveFactoresIdentidficados { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int? iCveFactor { get; set; }

    public bool? bValor { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual BR_Registro? iCveBroteGeneralNavigation { get; set; }

    public virtual BR_CatFactorRiesgo? iCveFactorNavigation { get; set; }
}
