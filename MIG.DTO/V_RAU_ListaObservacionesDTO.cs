using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_RAU_ListaObservacionesDTO
{
    public int iCveObservacion { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveSeccion { get; set; }

    public string? cDescSeccion { get; set; }

    public int iCveTipoObservador { get; set; }

    public string? cDescTipoObservador { get; set; }

    public int iCveEstatusObservacion { get; set; }

    public string? cDescEstatus { get; set; }

    public string? cObservacion { get; set; }

    public DateTime dFechaObservacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveCampo { get; set; }

    public string? cDescCampo { get; set; }

    public string? cControl { get; set; }
}
