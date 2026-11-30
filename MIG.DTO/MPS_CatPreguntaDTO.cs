using System;

namespace MIG.DTO
{
    public class MPS_CatPreguntaDTO
    {
        public int iCveRegistroPregunta { get; set; }
        public int iCveSeccion { get; set; }
        public string cPregunta { get; set; } = null!;
        public string? cNota1 { get; set; }
        public string? cNota2 { get; set; }
        public string? iNumeral { get; set; }
        public bool? bActiva { get; set; }
        public string? cPreguntaCorta { get; set; }
        public string? cPregunta36 { get; set; }
        public string? cPreguntaResumen { get; set; }
    }
}
