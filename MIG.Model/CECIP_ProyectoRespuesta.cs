using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_ProyectoRespuesta
{
    public int iCveProyecto { get; set; }

    public int iCveSeccion { get; set; }

    public int iCvePregunta { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public int? iCveOpcionRespuesta { get; set; }

    public string? cRespuestaTexto { get; set; }

    public DateTime? dFechaCompromiso { get; set; }

    public string? cObservacion { get; set; }

    public DateTime? dFechaConcluido { get; set; }

    public virtual CECIP_CatPregunta iCve { get; set; } = null!;

    public virtual CECIP_CatOpcionesRespuesta? iCveOpcionRespuestaNavigation { get; set; }

    public virtual CECIP_Proyecto iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
