using System;

namespace MIG.DTO
{
    public class Unidades_Admin_Listar_Filtrado_DTO
    {
        public string? cCveDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cTextoBusqueda { get; set; }
    }

    public class Unidades_Admin_Listar_Filtrado_Response_DTO
    {
        public int iCveUnica { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cNombreDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cNombreLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cCveTurno { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cRazonSocial { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public DateTime? dFechaInicioOperacion { get; set; }
        public DateTime? dFechaFinOperacion { get; set; }
        public string? cCalle { get; set; }
        public string? cNumeroExterior { get; set; }
        public string? cColonia { get; set; }
        public string? cCodigoPostal { get; set; }
        public string? cNumeroTelefonico { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public string? cPREI { get; set; }
    }

    public class Unidades_Admin_Crear_DTO
    {
        public string cCveDelegacion { get; set; } = string.Empty;
        public string? cCveLocalidad { get; set; } = "01";
        public string? cCveEsquema { get; set; } = "1";
        public string cCveNumeroUnidad { get; set; } = string.Empty;
        public string? cCveTurno { get; set; } = "1";
        public string cNombreGuarderia { get; set; } = string.Empty;
        public string? cRazonSocial { get; set; }
        public int iCveEstatusUnidad { get; set; } = 1;
        public string? cCalle { get; set; }
        public string? cNumeroExterior { get; set; }
        public string? cColonia { get; set; }
        public string? cCodigoPostal { get; set; }
        public string? cNumeroTelefonico { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public string? cPREI { get; set; }
    }

    public class Unidades_Admin_Actualizar_DTO : Unidades_Admin_Crear_DTO
    {
        public int iCveUnica { get; set; }
    }
}
