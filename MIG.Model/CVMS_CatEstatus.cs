using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatEstatus
{
    public int iCveEstatusCVMS { get; set; }

    public string cDescEstatusCVMS { get; set; } = null!;

    public bool? bActivo { get; set; }
}
