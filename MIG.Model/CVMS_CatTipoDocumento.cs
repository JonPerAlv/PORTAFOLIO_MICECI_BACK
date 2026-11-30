using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatTipoDocumento
{
    public int iCveTipoDocumento { get; set; }

    public string? cDescTipoDocumento { get; set; }

    public bool? bActiva { get; set; }

    public virtual ICollection<CVMS_CatDocumentos> CVMS_CatDocumentos { get; set; } = new List<CVMS_CatDocumentos>();
}
