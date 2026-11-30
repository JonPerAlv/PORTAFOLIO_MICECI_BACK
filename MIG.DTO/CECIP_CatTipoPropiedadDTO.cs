using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatTipoPropiedadDTO
{
    public int iCveTipoPropiedad { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }
}
