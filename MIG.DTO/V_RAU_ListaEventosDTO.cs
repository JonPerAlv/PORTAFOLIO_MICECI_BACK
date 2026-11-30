using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_RAU_ListaEventosDTO
{
    public int iCveRAUNotificacion { get; set; }

    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCveRegistroPersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public int? iCveClasificacion { get; set; }

    public string? cDescripcionClasificacion { get; set; }

    public int iConsecutivoNino { get; set; }

    public int iConsecutivoGuarderia { get; set; }

    public int iConsecutivoGuarderiaXAnio { get; set; }

    public int iAnio { get; set; }

    public int iCveEstatus { get; set; }

    public string? cDescripcionEstatus { get; set; }

    public int? iCveSala { get; set; }

    public string? cDescripcionSala { get; set; }

    public DateTime dFechaIdentificacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string cHoraIdentificacion { get; set; } = null!;

    public string? cFirma { get; set; }
}
