using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_LeerLista_ReporteACCSitAnatLes_ResponseDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int? iCveSitioAnatomico { get; set; }
    public int? iPrioridad { get; set; }
    public string? cDetalleOtro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }


}
