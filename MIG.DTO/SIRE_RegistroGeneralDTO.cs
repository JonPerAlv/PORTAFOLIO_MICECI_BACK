using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_RegistroGeneralDTO
{
    public int iCveUnica { get; set; }

    public int? iCveEstatus { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual SIRE_CatEstatusRegistroDTO? iCveEstatusNavigation { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
