using System;
namespace MIG.DTO
{
    public class Persona_Registro_DTO
    {
        public string p_cCURP { get; set; }
        public string p_cNombre { get; set; }
        public string p_cPrimerApellido { get; set; }
        public string p_cSegundoApellido { get; set; }
    }
    public class PersonalUnidades_Registro_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveCatEstatusPersonal { get; set; }
    }
}
