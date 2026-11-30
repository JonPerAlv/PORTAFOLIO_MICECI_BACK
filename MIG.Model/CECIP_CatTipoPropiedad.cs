using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatTipoPropiedad
{
    public int iCveTipoPropiedad { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }
}
