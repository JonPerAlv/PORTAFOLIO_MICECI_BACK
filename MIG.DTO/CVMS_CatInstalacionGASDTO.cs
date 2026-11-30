using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatInstalacionGASDTO
{
    public int iCveInstalacionGAS { get; set; }

    public string cDescInstalacionGAS { get; set; } = null!;

    public bool? bActivo { get; set; }
}
