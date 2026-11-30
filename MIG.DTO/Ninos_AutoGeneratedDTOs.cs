using System;
namespace MIG.DTO
{
    public class NinosUnidades_Registro_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveCatEstatusNino { get; set; }
        public string cDiagnosticoIngreso { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public DateTime? dFechaBaja { get; set; }
    }
}

