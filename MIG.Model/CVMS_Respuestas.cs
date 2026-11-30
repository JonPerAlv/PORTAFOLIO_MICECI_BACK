using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_Respuestas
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

    public virtual CVMS_OpcionRespuesta? iCveOpcionRespuestaNavigation { get; set; }

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;

    public virtual CVMS_VersionCuestionario iCveVersionNavigation { get; set; } = null!;

    public virtual CVMS_VersionPregunta iCveVersionPreguntaNavigation { get; set; } = null!;
}
