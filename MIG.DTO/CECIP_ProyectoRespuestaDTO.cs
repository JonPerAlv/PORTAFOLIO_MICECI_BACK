using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_ProyectoRespuestaDTO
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

    public virtual CECIP_CatPreguntaDTO iCve { get; set; } = null!;

    public virtual CECIP_CatOpcionesRespuestaDTO? iCveOpcionRespuestaNavigation { get; set; }

    public virtual CECIP_ProyectoDTO iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
