using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_RespuestasDTO
{
    public int iCveRegistroRespuesta { get; set; }

    public int iCveUnica { get; set; }

    public int iCveVersion { get; set; }

    public int iCveVersionPregunta { get; set; }

    public int? iCveOpcionRespuesta { get; set; }

    public string? cRespuestaAbierta { get; set; }

    public int? iRespuestaNumerica { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual CVMS_OpcionRespuestaDTO? iCveOpcionRespuestaNavigation { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;

    public virtual CVMS_VersionCuestionarioDTO iCveVersionNavigation { get; set; } = null!;

    public virtual CVMS_VersionPreguntaDTO iCveVersionPreguntaNavigation { get; set; } = null!;
}
