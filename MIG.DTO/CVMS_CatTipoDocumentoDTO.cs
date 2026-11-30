using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatTipoDocumentoDTO
{
    public int iCveTipoDocumento { get; set; }

    public string? cDescTipoDocumento { get; set; }

    public bool? bActiva { get; set; }

    public virtual ICollection<CVMS_CatDocumentosDTO> CVMS_CatDocumentos { get; set; } = new List<CVMS_CatDocumentosDTO>();
}
