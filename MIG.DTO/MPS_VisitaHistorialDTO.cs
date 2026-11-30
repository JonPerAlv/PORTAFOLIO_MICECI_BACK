using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_VisitaHistorialDTO
{
    public int? iCveHistorial { get; set; }

    public int? iCveVisita { get; set; }

    public int? iCveEstatusVisitaAnterior { get; set; }

    public int? iCveEstatusVisitaNuevo { get; set; }

    public DateTime? dFechaCambio { get; set; }

    public int? iCveUsuario { get; set; }

    public string? cMotivo { get; set; }

    public string? cTipoMovimiento { get; set; } = null!;

    public DateTime? dFechaReprogramacion { get; set; }

    public DateTime? dFechaCancelacion { get; set; }

    public int? iAnio { get; set; }
}
