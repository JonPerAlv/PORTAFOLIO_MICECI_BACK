using System.Collections.Generic;
using System;

namespace MIG.DTO
{
    public class MIG_Usuarios_AdminListar_Filtrado_DTO
    {
        public string? cCveDelegacion { get; set; }
        public int? iCveUnica { get; set; }
        public string? cTextoBusqueda { get; set; }
        public int? iCveRol { get; set; }
    }

    public class MIG_Usuarios_AdminListar_Filtrado_Response_DTO
    {
        public int iCveUsuario { get; set; }
        public string? cUsuario { get; set; }
        public string? cNombrePersona { get; set; }
        public string? cEmail { get; set; }
        public int iCveRol { get; set; }
        public string? cNombreRol { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cNombreDelegacion { get; set; }
        public int iCveUnica { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public bool bActivo { get; set; }
        public bool bBloqueado { get; set; }
        public bool bDosFactores { get; set; }
        public bool bFirmoAvisoPrivacidad { get; set; }
        public DateTime? dFechaFirmaAvisoPrivacidad { get; set; }
        public DateTime? dBloqueoHasta { get; set; }
        public int iIntentosFallidos { get; set; }
        public int bBloqueadoPorTiempo { get; set; }
    }

    public class MIG_Usuarios_AdminDesbloquearYResetear_DTO
    {
        public int iCveUsuario { get; set; }
        public bool bDesbloquear { get; set; } = true;
        public bool bReactivar { get; set; } = true;
        public string? cNuevaPassword { get; set; }
    }

    public class MIG_RolOperacion_GuardarPermisos_DTO
    {
        public int iCveRol { get; set; }
        public int iCvePagina { get; set; }
        public bool bAcceso { get; set; }
        public bool bConsulta { get; set; } = true;
        public bool bRegistro { get; set; } = true;
        public bool bActualizacion { get; set; } = true;
        public bool bObservaciones { get; set; } = true;
        public bool bReportes { get; set; } = true;
        public int? iCveUsuario { get; set; }
    }

    public class MIG_CatPagina_Listar_DTO
    {
        public int? iCveHerramienta { get; set; }
        public string? cTextoBusqueda { get; set; }
    }

    public class MIG_CatPagina_Listar_Response_DTO
    {
        public int iCvePagina { get; set; }
        public int iCveHerramienta { get; set; }
        public string? cDescHerramienta { get; set; }
        public string? cRuta { get; set; }
        public string? cTextoMenu { get; set; }
        public bool bVisibleEnMenu { get; set; }
        public int iOrden { get; set; }
        public bool bActivo { get; set; }
    }

    public class MIG_CatPagina_Guardar_DTO
    {
        public int iCvePagina { get; set; } = 0;
        public int iCveHerramienta { get; set; } = 14;
        public string cRuta { get; set; } = string.Empty;
        public string cTextoMenu { get; set; } = string.Empty;
        public bool bVisibleEnMenu { get; set; } = true;
        public int iOrden { get; set; } = 1;
        public bool bActivo { get; set; } = true;
    }

    public class PagedResultDTO<T>
    {
        public int Total { get; set; }
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalPaginas { get; set; }
        public List<T> Items { get; set; } = new List<T>();
    }

    public class MIG_Usuarios_AdminListar_Paginado_DTO
    {
        public int Pagina { get; set; } = 1;
        public int RegistrosPorPagina { get; set; } = 25;
        public string? cCveDelegacion { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        public string? cTextoBusqueda { get; set; }
        public string? cOrdenColumna { get; set; } = "cUsuario";
        public string? cOrdenDir { get; set; } = "ASC";
    }

    public class MIG_Usuarios_AdminListar_Paginado_Item_DTO
    {
        public int iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        public string? cUsuario { get; set; }
        public string? cEmail { get; set; }
        public string? cNombrePersona { get; set; }
        public string? cCveDelegacion { get; set; }
        public bool bActivo { get; set; }
        public bool bDosFactores { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cDelegacion { get; set; }
        public string? cLocalidad { get; set; }
        public string? cDescRol { get; set; }
        public string? cDescEstatus { get; set; }
        public int TotalRegistros { get; set; }
    }
}
