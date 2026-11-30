using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CensosEliminadosDTO
{
    public int iCveCenso { get; set; }

    public int iCveUnica { get; set; }

    public int iCveBroteGuarderia { get; set; }

    public int iCveTipoPersona { get; set; }

    public int? iCveSala { get; set; }

    public int? iCveTipoManejo { get; set; }

    public int? iCveTipoMuestra { get; set; }

    public int iAniosAlCenso { get; set; }

    public int iMesesAlCenso { get; set; }

    public string cCURP { get; set; } = null!;

    public string? cNSS { get; set; }

    public string? cDescPuesto { get; set; }

    public string? cOtraTipoMuestra { get; set; }

    public string? cResultadoLaboratorio { get; set; }

    public string? cDiagnosticoFinal { get; set; }

    public string? cObservaciones { get; set; }

    public DateTime? dFechaInicioSintomas { get; set; }

    public DateTime? dFechaAtencionMedica { get; set; }

    public DateTime? dFechaMuestra { get; set; }

    public DateTime? dFechaReingresoGuarderia { get; set; }

    public DateTime? dFechaDefuncion { get; set; }

    public bool? bTomoMuestra { get; set; }

    public bool? bReingresoGuarderia { get; set; }

    public bool? bDefuncion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveEstatusCenso { get; set; }

    public DateTime? dFechaConfirmacion { get; set; }

    public int? iCvePatologia { get; set; }

    public DateTime dFEchaEliminacion { get; set; }

    public int iCveUsuario { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO iCveUsuarioNavigation { get; set; } = null!;
}
