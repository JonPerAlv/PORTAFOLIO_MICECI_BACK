using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatDocumentos
{
    public int iCveRegistro { get; set; }

    public string cArchivo { get; set; } = null!;

    public int? iCveTipoDocumento { get; set; }

    public bool bActivo { get; set; }

    public virtual CVMS_CatTipoDocumento? iCveTipoDocumentoNavigation { get; set; }
}
