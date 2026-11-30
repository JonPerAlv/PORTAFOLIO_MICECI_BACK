using System;
using System.Collections.Generic;

namespace MIG.DTO
{
    public class UnidadExcelItemDTO
    {
        public int Fila { get; set; }
        public int? CveUnica { get; set; }
        public int? IDG { get; set; }
        public string? CvePREI { get; set; }
        public string? CveOOAD { get; set; }
        public string? CveLocalidad { get; set; }
        public string? CveEsquema { get; set; }
        public string? CveNumeroGuarderia { get; set; }
        public string? CveTurno { get; set; }
        public string? NombreGuarderia { get; set; }
        public string? RazonSocial { get; set; }
        public int? CveEstatusGuarderia { get; set; }
        public string? InicioOperacion { get; set; }
        public string? FecMovOperaAPartirDe { get; set; }
        public string? FechaAlta { get; set; }
        public string? FechaBaja { get; set; }
        public string? Calle { get; set; }
        public string? Colonia { get; set; }
        public string? NumeroExt { get; set; }
        public string? NumeroInt { get; set; }
        public string? CP { get; set; }
        public string? EntreCalle { get; set; }
        public string? YLaCalle { get; set; }
        public string? Esquina { get; set; }
        public int? CveEntidadFed { get; set; }
        public int? CveMunicipio { get; set; }
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }
        public string? Telefono { get; set; }
        public string? LADA { get; set; }

        // Datos de Usuario / Directora
        public string? UsuarioSIAG { get; set; }
        public string? ContraseniaSIAG { get; set; }
        public string? NombreDirectora { get; set; }
        public string? PrimerApDirectora { get; set; }
        public string? SegundoApDirectora { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? CorreoElectronicoDirectora { get; set; }
    }

    public class UnidadUsuarioDTO
    {
        public string cUsuario { get; set; } = string.Empty;
        public string? cPassword { get; set; }
        public string? cNombrePersona { get; set; }
        public string? cEmail { get; set; }
        public string? cCveDelegacion { get; set; }
        public int? iCveRol { get; set; }
        public bool Existe { get; set; }
        public bool Crear { get; set; }
    }

    public class CampoDiferenciaDTO
    {
        public string Campo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string? ValorMIG { get; set; }
        public string? ValorExcel { get; set; }
        public bool SeActualiza { get; set; }
    }

    public class UnidadAltaDTO
    {
        public int Fila { get; set; }
        public int iCveUnica { get; set; }
        public string? CvePREI { get; set; }
        public string cCveDelegacion { get; set; } = string.Empty;
        public string cCveLocalidad { get; set; } = string.Empty;
        public string cCveEsquema { get; set; } = string.Empty;
        public string cCveNumeroUnidad { get; set; } = string.Empty;
        public string? cCveTurno { get; set; }
        public string cNombreGuarderia { get; set; } = string.Empty;
        public string? cRazonSocial { get; set; }
        public int iCveEstatusUnidad { get; set; } = 1;
        public DateTime? dFechaInicioOperacion { get; set; }
        public DateTime? dFechaFinOperacion { get; set; }
        public string? cCalle { get; set; }
        public string? cNumeroExterior { get; set; }
        public string? cColonia { get; set; }
        public string? cCodigoPostal { get; set; }
        public string? cEntreCalle { get; set; }
        public string? cYCalle { get; set; }
        public string? cEsquina { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cNumeroTelefonico { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public UnidadUsuarioDTO? Usuario { get; set; }
        public bool Aprobado { get; set; } = true;
    }

    public class UnidadActualizacionDTO
    {
        public int Fila { get; set; }
        public int iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; } = string.Empty;
        public string? cPREI { get; set; }
        public string cCveDelegacion { get; set; } = string.Empty;
        public string cCveLocalidad { get; set; } = string.Empty;
        public string cCveEsquema { get; set; } = string.Empty;
        public string cCveNumeroUnidad { get; set; } = string.Empty;
        public int? iCveEstatusUnidadAnterior { get; set; }
        public int? iCveEstatusUnidadNuevo { get; set; }
        public List<CampoDiferenciaDTO> Campos { get; set; } = new();
        public UnidadUsuarioDTO? Usuario { get; set; }
        public bool Aprobado { get; set; } = true;
    }

    public class UnidadErrorCatalogoDTO
    {
        public int Fila { get; set; }
        public string? CveUnica { get; set; }
        public string? CvePREI { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string MotivoError { get; set; } = string.Empty;
        public string CatalogoFaltante { get; set; } = string.Empty;
    }

    public class UnidadSinCambioDTO
    {
        public int Fila { get; set; }
        public int iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; } = string.Empty;
        public string? cPREI { get; set; }
        public string cCveDelegacion { get; set; } = string.Empty;
        public string cCveLocalidad { get; set; } = string.Empty;
        public string cCveEsquema { get; set; } = string.Empty;
        public string cCveNumeroUnidad { get; set; } = string.Empty;
        public UnidadUsuarioDTO? Usuario { get; set; }
    }

    public class UnidadConciliacionRespuestaDTO
    {
        public int TotalLeidos { get; set; }
        public int TotalValidos { get; set; }
        public int TotalConErrores { get; set; }
        public int TotalAltas { get; set; }
        public int TotalActualizaciones { get; set; }
        public int TotalSinCambios { get; set; }
        public int TotalUsuariosNuevos { get; set; }
        public List<UnidadAltaDTO> Altas { get; set; } = new();
        public List<UnidadActualizacionDTO> Actualizaciones { get; set; } = new();
        public List<UnidadErrorCatalogoDTO> ErroresCatalogos { get; set; } = new();
        public List<UnidadSinCambioDTO> SinCambios { get; set; } = new();
    }

    public class UnidadesAplicarConciliacionDTO
    {
        public string? NombreArchivo { get; set; }
        public List<UnidadAltaDTO> Altas { get; set; } = new();
        public List<UnidadActualizacionDTO> Actualizaciones { get; set; } = new();
    }

    public class UnidadesAplicarResultadoDTO
    {
        public int TotalAltasProcesadas { get; set; }
        public int TotalActualizacionesProcesadas { get; set; }
        public int TotalCambiosEstatus { get; set; }
        public int TotalUsuariosCreados { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }
}
