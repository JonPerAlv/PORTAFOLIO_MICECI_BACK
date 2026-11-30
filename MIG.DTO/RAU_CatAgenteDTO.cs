using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatAgenteDTO
{
    public int iCveAgente { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public int? iCalificacion { get; set; }

    public virtual ICollection<RAU_ReporteAccAgenteDTO> RAU_ReporteAccAgente { get; set; } = new List<RAU_ReporteAccAgenteDTO>();
}
