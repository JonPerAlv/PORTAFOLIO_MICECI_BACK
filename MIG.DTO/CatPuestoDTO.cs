using System;

namespace MIG.DTO;

public partial class CatPuestoDTO
{
    public int iCveCatPuesto { get; set; }

    public string cDescPuesto { get; set; } = null!;

    public bool bActivo { get; set; } = true;

    public bool? bPuestoCLIC { get; set; } = false;

    public DateTime? dFechaRegistro { get; set; }
}
