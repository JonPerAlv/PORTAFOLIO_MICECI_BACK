using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatDocumentosDTO
{
    public int iCveRegistro { get; set; }

    public string cArchivo { get; set; } = null!;

    public int? iCveTipoDocumento { get; set; }

    public bool bActivo { get; set; }

    public virtual CVMS_CatTipoDocumentoDTO? iCveTipoDocumentoNavigation { get; set; }
}
