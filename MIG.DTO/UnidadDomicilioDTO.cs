using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class UnidadDomicilioDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cCalle { get; set; }

    public string? cNumeroExterior { get; set; }

    public string? cColonia { get; set; }

    public string? cCodigoPostal { get; set; }

    public string? cCodigoPostalSEPOMEX { get; set; }

    public string? cEsquina { get; set; }

    public string? cEntreCalle { get; set; }

    public string? cYCalle { get; set; }

    public string? cMunicipio_Demarcacion { get; set; }

    public string? cNumeroTelefonico { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public virtual CatEntidadFederativaDTO? iCveEntidadFederativaNavigation { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
