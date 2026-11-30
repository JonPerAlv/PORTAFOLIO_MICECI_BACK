using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatFormaOcurrioDTO
{
    public int iCveFormaOcurrio { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public int? iCalificacion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAccComoOcurrioDTO> RAU_ReporteAccComoOcurrio { get; set; } = new List<RAU_ReporteAccComoOcurrioDTO>();
}
