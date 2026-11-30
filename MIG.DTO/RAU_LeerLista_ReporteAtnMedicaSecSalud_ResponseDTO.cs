using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_LeerLista_ReporteAtnMedicaSecSalud_ResponseDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int? iCveSectorSalud { get; set; }
    public int? iCveNivelAtencion { get; set; }

    public int? iPrioridad { get; set; }
    public string? cDetalleOtro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public string? cDetalleNivelAtencion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }


}
