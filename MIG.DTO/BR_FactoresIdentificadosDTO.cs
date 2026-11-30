using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_FactoresIdentificadosDTO
{
    public int iCveFactoresIdentidficados { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int? iCveFactor { get; set; }

    public bool? bValor { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual BR_RegistroDTO? iCveBroteGeneralNavigation { get; set; }

    public virtual BR_CatFactorRiesgoDTO? iCveFactorNavigation { get; set; }
}
