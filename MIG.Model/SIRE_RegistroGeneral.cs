using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_RegistroGeneral
{
    public int iCveUnica { get; set; }

    public int? iCveEstatus { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual SIRE_CatEstatusRegistro? iCveEstatusNavigation { get; set; }

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
