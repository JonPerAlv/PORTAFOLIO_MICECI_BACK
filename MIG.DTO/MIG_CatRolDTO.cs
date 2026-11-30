using System;

namespace MIG.DTO
{
    public class MIG_CatRolDTO
    {
        public int iCveRol { get; set; }
        public string cNombreRol { get; set; } = null!;
        public string? cDescripcion { get; set; }
        public bool bActivo { get; set; }
    }
}
