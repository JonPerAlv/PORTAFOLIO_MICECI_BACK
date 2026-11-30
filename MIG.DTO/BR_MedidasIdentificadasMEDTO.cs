using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_MedidasIdentificadasMEDTO
{
    public int iCveIdentificadaME { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int? iCveMedida { get; set; }

    public bool? bValor { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual BR_RegistroDTO? iCveBroteGeneralNavigation { get; set; }

    public virtual BR_CatMedidasAccionDTO? iCveMedidaNavigation { get; set; }
}
