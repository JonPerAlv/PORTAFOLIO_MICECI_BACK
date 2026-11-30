using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatInstalacionGAS
{
    public int iCveInstalacionGAS { get; set; }

    public string cDescInstalacionGAS { get; set; } = null!;

    public bool? bActivo { get; set; }
}
