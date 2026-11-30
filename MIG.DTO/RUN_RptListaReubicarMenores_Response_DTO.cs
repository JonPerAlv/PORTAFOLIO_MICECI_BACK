namespace MIG.DTO
{
    /// <summary>
    /// DTO de respuesta del SP RUN_RptListaReubicarMenores_CveUnica_4Salas
    /// y su variante por latitud/longitud.
    /// Contiene datos de capacidad instalada, inscripción y lugares disponibles por sala.
    /// </summary>
    public class RUN_RptListaReubicarMenores_Response_DTO
    {
        public int iCveUnica { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDescDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cDescLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNomGuarderia { get; set; }
        public string? cDomicilio { get; set; }
        public double nLatitud { get; set; }
        public double nLongitud { get; set; }
        public double nDistancia { get; set; }
        public string? cEstatus { get; set; }
        public string? cModelo { get; set; }
        public string? SalasFusionadas { get; set; }

        // Capacidad Instalada por sala
        public int? iCapInstaladaLA { get; set; }
        public int? iCapInstaladaLB { get; set; }
        public int? iCapInstaladaLC { get; set; }
        public int? iCapInstaladaMA { get; set; }
        public int? iCapInstaladaMB1 { get; set; }
        public int? iCapInstaladaMB2 { get; set; }
        public int? iCapInstaladaMC1 { get; set; }
        public int? iCapInstaladaMC2 { get; set; }
        public int? iCapInstaladaPA { get; set; }
        public int? iCapInstaladaPB { get; set; }
        public int? iCapInstaladaPC { get; set; }
        public int? iCapInstaladaE1 { get; set; }
        public int? iCapInstaladaE2 { get; set; }
        public int? iCapInstaladaE3 { get; set; }
        public int? iCapInstaladaE4 { get; set; }
        public int? iCapInstaladaI1 { get; set; }
        public int? iCapInstaladaI2 { get; set; }
        public int? iCapInstaladaI3 { get; set; }
        public int? iCapInstaladaP1 { get; set; }
        public int? iTotalCapInstalada { get; set; }

        // Inscripción por sala
        public int? iInscripcionLA { get; set; }
        public int? iInscripcionLB { get; set; }
        public int? iInscripcionLC { get; set; }
        public int? iInscripcionMA { get; set; }
        public int? iInscripcionMB1 { get; set; }
        public int? iInscripcionMB2 { get; set; }
        public int? iInscripcionMC1 { get; set; }
        public int? iInscripcionMC2 { get; set; }
        public int? iInscripcionPA { get; set; }
        public int? iInscripcionPB { get; set; }
        public int? iInscripcionPC { get; set; }
        public int? iInscripcionE1 { get; set; }
        public int? iInscripcionE2 { get; set; }
        public int? iInscripcionE3 { get; set; }
        public int? iInscripcionE4 { get; set; }
        public int? iInscripcionI1 { get; set; }
        public int? iInscripcionI2 { get; set; }
        public int? iInscripcionI3 { get; set; }
        public int? iInscripcionP1 { get; set; }
        public int? iTotalInscritos { get; set; }

        // Lugares disponibles por sala
        public int? iLugaresLA { get; set; }
        public int? iLugaresLB { get; set; }
        public int? iLugaresLC { get; set; }
        public int? iLugaresMA { get; set; }
        public int? iLugaresMB1 { get; set; }
        public int? iLugaresMB2 { get; set; }
        public int? iLugaresMC1 { get; set; }
        public int? iLugaresMC2 { get; set; }
        public int? iLugaresPA { get; set; }
        public int? iLugaresPB { get; set; }
        public int? iLugaresPC { get; set; }
        public int? iLugaresE1 { get; set; }
        public int? iLugaresE2 { get; set; }
        public int? iLugaresE3 { get; set; }
        public int? iLugaresE4 { get; set; }
        public int? iLugaresI1 { get; set; }
        public int? iLugaresI2 { get; set; }
        public int? iLugaresI3 { get; set; }
        public int? iLugaresP1 { get; set; }
        public int? iTotalLugares { get; set; }
    }

    public class RUN_RptListaReubicarMenores_DTO
    {
        public int iCveUnica { get; set; }
        public double iDistancia { get; set; }
    }

    public class RUN_RptListaReubicarMenores_LatLon_DTO
    {
        public double nLatitud { get; set; }
        public double nLongitud { get; set; }
        public double iDistancia { get; set; }
    }
}
