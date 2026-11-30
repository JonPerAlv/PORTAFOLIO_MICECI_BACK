using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_VisitaGuarderiaDTO
{
    public int? iCveVisita { get; set; }

    public int? iCveUnica { get; set; }

    public int? iAnio { get; set; }

    public int? iCveUsuario { get; set; }

    public DateTime? dFechaProgramacion { get; set; }

    public DateTime? dFechaRealizada { get; set; }

    public bool? bReprogramada { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public double? fCalificacion { get; set; }

    public int? iCveEstatusVisita { get; set; }

    public int? iTotalPapasAsistentes { get; set; }

    public int? iTotalMamasAsistentes { get; set; }

}
