using System;
using System.Collections.Generic;

namespace MIG.DTO
{
    public class CVMS_Cuestionario_ObtenerActivo_DTO
    {
        public int iSemestre { get; set; }
        public int iAnio { get; set; }
        public string cCveEsquema { get; set; }
        public int? iCveVersion { get; set; }
    }

    public class CVMS_Cuestionario_ObtenerActivo_Response_DTO
    {
        public string CuestionarioJSON { get; set; }
    }

    public class CVMS_VersionCuestionario_Clonar_DTO
    {
        public int iCveVersionOrigen { get; set; }
        public int iSemestreNuevo { get; set; }
        public int iAnioNuevo { get; set; }
        public string cDescripcionNueva { get; set; }
        public DateTime dFechaInicioVigencia { get; set; }
        public DateTime dFechaFinVigencia { get; set; }
    }

    public class CVMS_VersionCuestionario_Clonar_Response_DTO
    {
        public int iCveVersionNueva { get; set; }
    }

    public class CVMS_VersionCuestionario_Listar_Response_DTO
    {
        public int iCveVersion { get; set; }
        public int iSemestre { get; set; }
        public int iAnio { get; set; }
        public string cDescripcion { get; set; }
        public DateTime dFechaInicioVigencia { get; set; }
        public DateTime? dFechaFinVigencia { get; set; }
        public bool bActiva { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public string Esquemas { get; set; }
    }

    public class CVMS_VersionCuestionario_GuardarEsquemas_DTO
    {
        public int iCveVersion { get; set; }
        public string EsquemasJSON { get; set; }
    }

    public class CVMS_VersionPregunta_GuardarOpciones_DTO
    {
        public int iCveVersionPregunta { get; set; }
        public string OpcionesJSON { get; set; }
        public int? iCveCatTipoRespuesta { get; set; }
    }

    public class CVMS_VersionPregunta_Crear_DTO
    {
        public int iCveVersion { get; set; }
        public int iCveRegistroPregunta { get; set; }
        public int iCveSubSeccionGeneral { get; set; }
        public int? iNumeral { get; set; }
        public int iCveCatTipoRespuesta { get; set; }
        public int iOrden { get; set; }
        public bool bObligatoria { get; set; }
    }

    public class CVMS_VersionCuestionario_Activar_DTO
    {
        public int iCveVersion { get; set; }
        public bool bActiva { get; set; }
    }

    public class CVMS_ReglaNegocio_Guardar_DTO
    {
        public int? iCveReglaNegocio { get; set; }
        public int iCveVersion { get; set; }
        public string cDescRegla { get; set; }
        public int iCveRegistroPreguntaDisparador { get; set; }
        public string cValorDisparador { get; set; }
        public bool bActiva { get; set; }
        public string DetallesJSON { get; set; }
    }

    public class CVMS_ReglaNegocio_Eliminar_DTO
    {
        public int iCveReglaNegocio { get; set; }
    }

    public class CVMS_VersionSeccion_Guardar_DTO
    {
        public int? iCveVersionSeccion { get; set; }
        public int iCveVersion { get; set; }
        public int iCveSeccion { get; set; }
        public int iOrden { get; set; }
        public bool bActiva { get; set; }
    }
}
