using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatEstatusDTO
{
    public int iCveEstatus { get; set; }

    public string cDescEstatus { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_RegistroDTO> BR_Registro { get; set; } = new List<BR_RegistroDTO>();
}
