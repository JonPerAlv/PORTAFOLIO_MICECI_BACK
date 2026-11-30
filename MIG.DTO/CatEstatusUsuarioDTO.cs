using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatEstatusUsuarioDTO
{
    public int iCveEstatusUsuario { get; set; }

    public string cDescEstatusUsuario { get; set; } = null!;

    public bool? bActivo { get; set; }
}
