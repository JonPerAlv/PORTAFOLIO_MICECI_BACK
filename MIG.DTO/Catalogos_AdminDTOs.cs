using System;

namespace MIG.DTO
{
    public class CatDelegaciones_Admin_Guardar_DTO
    {
        public string cCveDelegacion { get; set; } = string.Empty;
        public string cDescDelegacion { get; set; } = string.Empty;
        public bool bActivo { get; set; } = true;
        public int? iCveEntidadFederativa { get; set; }
    }

    public class CatLocalidades_Admin_Guardar_DTO
    {
        public string cCveDelegacion { get; set; } = string.Empty;
        public string cCveLocalidad { get; set; } = string.Empty;
        public string cDescLocalidad { get; set; } = string.Empty;
        public bool bActivo { get; set; } = true;
    }

    public class CatEsquema_Admin_Guardar_DTO
    {
        public string cCveEsquema { get; set; } = string.Empty;
        public string cEsquema { get; set; } = string.Empty;
        public bool bActivo { get; set; } = true;
    }
}
