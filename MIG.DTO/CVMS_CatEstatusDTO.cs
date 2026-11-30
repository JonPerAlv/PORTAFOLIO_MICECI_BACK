using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatEstatusDTO
{
    public int iCveEstatusCVMS { get; set; }

    public string cDescEstatusCVMS { get; set; } = null!;

    public bool? bActivo { get; set; }
}
