using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatConsecuenciaDTO
{
    public int iCveConsecuencia { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public int? iCalificacion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAccConsecuenciaDTO> RAU_ReporteAccConsecuencia { get; set; } = new List<RAU_ReporteAccConsecuenciaDTO>();
}
