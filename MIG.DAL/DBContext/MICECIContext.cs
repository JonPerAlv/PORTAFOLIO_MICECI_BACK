using System;
using System.Collections.Generic;
using MIG.Model;
using Microsoft.EntityFrameworkCore;

namespace MIG.DAL.DBContext;

public partial class MICECIContext : DbContext
{
    public MICECIContext()
    {
    }

    public MICECIContext(DbContextOptions<MICECIContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BR_CatCampos> BR_CatCampos { get; set; }

    public virtual DbSet<BR_CatCensoEstatus> BR_CatCensoEstatus { get; set; }

    public virtual DbSet<BR_CatDiagnosticoUnificado> BR_CatDiagnosticoUnificado { get; set; }

    public virtual DbSet<BR_CatEstatus> BR_CatEstatus { get; set; }

    public virtual DbSet<BR_CatEstatusObservacion> BR_CatEstatusObservacion { get; set; }

    public virtual DbSet<BR_CatFactorRiesgo> BR_CatFactorRiesgo { get; set; }

    public virtual DbSet<BR_CatFuenteContagio> BR_CatFuenteContagio { get; set; }

    public virtual DbSet<BR_CatMedidasAccion> BR_CatMedidasAccion { get; set; }

    public virtual DbSet<BR_CatMedidasInstrucciones> BR_CatMedidasInstrucciones { get; set; }

    public virtual DbSet<BR_CatMedioNotificacion> BR_CatMedioNotificacion { get; set; }

    public virtual DbSet<BR_CatPatologia> BR_CatPatologia { get; set; }

    public virtual DbSet<BR_CatSeccion> BR_CatSeccion { get; set; }

    public virtual DbSet<BR_CatTipoManejo> BR_CatTipoManejo { get; set; }

    public virtual DbSet<BR_CatTipoMuestra> BR_CatTipoMuestra { get; set; }

    public virtual DbSet<BR_CatTipoObservador> BR_CatTipoObservador { get; set; }

    public virtual DbSet<BR_CatTipoPersona> BR_CatTipoPersona { get; set; }

    public virtual DbSet<BR_Censo> BR_Censo { get; set; }

    public virtual DbSet<BR_FactoresIdentificados> BR_FactoresIdentificados { get; set; }

    public virtual DbSet<BR_MedidasIdentificadasME> BR_MedidasIdentificadasME { get; set; }

    public virtual DbSet<BR_MedidasIdentificadasMG> BR_MedidasIdentificadasMG { get; set; }

    public virtual DbSet<BR_MedidasSalaGrupo> BR_MedidasSalaGrupo { get; set; }

    public virtual DbSet<BR_Observaciones> BR_Observaciones { get; set; }

    public virtual DbSet<BR_Registro> BR_Registro { get; set; }

    public virtual DbSet<BR_VW_Campos> BR_VW_Campos { get; set; }

    public virtual DbSet<CECIP_CatDireccionResponsable> CECIP_CatDireccionResponsable { get; set; }

    public virtual DbSet<CECIP_CatDonTipoDonante> CECIP_CatDonTipoDonante { get; set; }

    public virtual DbSet<CECIP_CatEstatusObservacion> CECIP_CatEstatusObservacion { get; set; }

    public virtual DbSet<CECIP_CatEstatusProyecto> CECIP_CatEstatusProyecto { get; set; }

    public virtual DbSet<CECIP_CatEstatusTransicion> CECIP_CatEstatusTransicion { get; set; }

    public virtual DbSet<CECIP_CatFase> CECIP_CatFase { get; set; }

    public virtual DbSet<CECIP_CatMeta> CECIP_CatMeta { get; set; }

    public virtual DbSet<CECIP_CatMetaAnual> CECIP_CatMetaAnual { get; set; }

    public virtual DbSet<CECIP_CatOpcionesRespuesta> CECIP_CatOpcionesRespuesta { get; set; }

    public virtual DbSet<CECIP_CatPregunta> CECIP_CatPregunta { get; set; }

    public virtual DbSet<CECIP_CatPrioridad> CECIP_CatPrioridad { get; set; }

    public virtual DbSet<CECIP_CatSeccion> CECIP_CatSeccion { get; set; }

    public virtual DbSet<CECIP_CatTipoCECI> CECIP_CatTipoCECI { get; set; }

    public virtual DbSet<CECIP_CatTipoPropiedad> CECIP_CatTipoPropiedad { get; set; }

    public virtual DbSet<CECIP_HistorialEstatus> CECIP_HistorialEstatus { get; set; }

    public virtual DbSet<CECIP_PreguntaTipoDonante> CECIP_PreguntaTipoDonante { get; set; }

    public virtual DbSet<CECIP_Proyecto> CECIP_Proyecto { get; set; }

    public virtual DbSet<CECIP_ProyectoDescartes> CECIP_ProyectoDescartes { get; set; }

    public virtual DbSet<CECIP_ProyectoImagen> CECIP_ProyectoImagen { get; set; }

    public virtual DbSet<CECIP_ProyectoObservacion> CECIP_ProyectoObservacion { get; set; }

    public virtual DbSet<CECIP_ProyectoRespuesta> CECIP_ProyectoRespuesta { get; set; }

    public virtual DbSet<CECIP_ProyectoSeccionAvance> CECIP_ProyectoSeccionAvance { get; set; }

    public virtual DbSet<CECIP_RelEstatusFase> CECIP_RelEstatusFase { get; set; }

    public virtual DbSet<CVMS_AsignacionGuarderias> CVMS_AsignacionGuarderias { get; set; }

    public virtual DbSet<CVMS_CatDocumentos> CVMS_CatDocumentos { get; set; }

    public virtual DbSet<CVMS_CatEstatus> CVMS_CatEstatus { get; set; }

    public virtual DbSet<CVMS_CatInstalacionGAS> CVMS_CatInstalacionGAS { get; set; }

    public virtual DbSet<CVMS_CatPregunta> CVMS_CatPregunta { get; set; }

    public virtual DbSet<CVMS_CatSeccion> CVMS_CatSeccion { get; set; }

    public virtual DbSet<CVMS_CatSubSeccion> CVMS_CatSubSeccion { get; set; }

    public virtual DbSet<CVMS_CatTipoDocumento> CVMS_CatTipoDocumento { get; set; }

    public virtual DbSet<CVMS_CatTipoRespuesta> CVMS_CatTipoRespuesta { get; set; }

    public virtual DbSet<CVMS_Notificacion> CVMS_Notificacion { get; set; }

    public virtual DbSet<CVMS_OpcionRespuesta> CVMS_OpcionRespuesta { get; set; }

    public virtual DbSet<CVMS_Respuestas> CVMS_Respuestas { get; set; }

    public virtual DbSet<CVMS_VersionCuestionario> CVMS_VersionCuestionario { get; set; }

    public virtual DbSet<CVMS_VersionPregunta> CVMS_VersionPregunta { get; set; }

    public virtual DbSet<CatDelegaciones> CatDelegaciones { get; set; }


    public virtual DbSet<CatEntidadFederativa> CatEntidadFederativa { get; set; }


    public virtual DbSet<CatEsquema> CatEsquema { get; set; }


    public virtual DbSet<CatEstatusNino> CatEstatusNino { get; set; }


    public virtual DbSet<CatEstatusPersonal> CatEstatusPersonal { get; set; }


    public virtual DbSet<CatPuesto> CatPuesto { get; set; }


    public virtual DbSet<CatEstatusUnidad> CatEstatusUnidad { get; set; }


    public virtual DbSet<CatEstatusUsuario> CatEstatusUsuario { get; set; }


    public virtual DbSet<CatLocalidades> CatLocalidades { get; set; }


    public virtual DbSet<CatSalas> CatSalas { get; set; }

    public virtual DbSet<Cat_INEGI_Entidades> Cat_INEGI_Entidades { get; set; }

    public virtual DbSet<Cat_INEGI_Localidades> Cat_INEGI_Localidades { get; set; }

    public virtual DbSet<Cat_INEGI_Municipios> Cat_INEGI_Municipios { get; set; }

    public virtual DbSet<MIG_CatHerramienta> MIG_CatHerramienta { get; set; }


    public virtual DbSet<MIG_CatPagina> MIG_CatPagina { get; set; }


    public virtual DbSet<MIG_CatRol> MIG_CatRol { get; set; }


    public virtual DbSet<MIG_EstatusPage> MIG_EstatusPage { get; set; }

    public virtual DbSet<MIG_RolOperacion> MIG_RolOperacion { get; set; }

    public virtual DbSet<MIG_Usuarios> MIG_Usuarios { get; set; }

    public virtual DbSet<MIG_UsuariosAcceso> MIG_UsuariosAcceso { get; set; }


    public virtual DbSet<MIG_AvisoPrivacidadFirma> MIG_AvisoPrivacidadFirma { get; set; }

    public virtual DbSet<MPS_Calendarizacion> MPS_Calendarizacion { get; set; }

    public virtual DbSet<MPS_CatEstatusVisita> MPS_CatEstatusVisita { get; set; }

    public virtual DbSet<MPS_CatPregunta> MPS_CatPregunta { get; set; }

    public virtual DbSet<MPS_CatPreguntaActivas> MPS_CatPreguntaActivas { get; set; }

    public virtual DbSet<MPS_CatSeccion> MPS_CatSeccion { get; set; }

    public virtual DbSet<MPS_CatTipoRespuesta> MPS_CatTipoRespuesta { get; set; }

    public virtual DbSet<MPS_CatTipoRespuestaActivas> MPS_CatTipoRespuestaActivas { get; set; }

    public virtual DbSet<MPS_Cuestionario> MPS_Cuestionario { get; set; }

    public virtual DbSet<MPS_EstatusCalendarizacion> MPS_EstatusCalendarizacion { get; set; }

    public virtual DbSet<MPS_Respuestas> MPS_Respuestas { get; set; }

    public virtual DbSet<MPS_TipoRespuesta> MPS_TipoRespuesta { get; set; }

    public virtual DbSet<MPS_VisitaGuarderia> MPS_VisitaGuarderia { get; set; }

    public virtual DbSet<MPS_VisitaHistorial> MPS_VisitaHistorial { get; set; }

    public virtual DbSet<MPS_VisitasCancelaciones> MPS_VisitasCancelaciones { get; set; }

    public virtual DbSet<MPS_VisitasReprogramaciones> MPS_VisitasReprogramaciones { get; set; }

    public virtual DbSet<Migracion_Columna> Migracion_Columna { get; set; }

    public virtual DbSet<Migracion_Sistema> Migracion_Sistema { get; set; }

    public virtual DbSet<Migracion_Tabla> Migracion_Tabla { get; set; }

    public virtual DbSet<NinosUnidades> NinosUnidades { get; set; }

    public virtual DbSet<Persona> Persona { get; set; }


    public virtual DbSet<PersonalUnidades> PersonalUnidades { get; set; }

    public virtual DbSet<RAU_AlarmasGuard> RAU_AlarmasGuard { get; set; }

    public virtual DbSet<RAU_AlarmasOOAD> RAU_AlarmasOOAD { get; set; }

    public virtual DbSet<RAU_CatActividad> RAU_CatActividad { get; set; }

    public virtual DbSet<RAU_CatAgente> RAU_CatAgente { get; set; }

    public virtual DbSet<RAU_CatAgresor> RAU_CatAgresor { get; set; }

    public virtual DbSet<RAU_CatCalificaciones> RAU_CatCalificaciones { get; set; }

    public virtual DbSet<RAU_CatCampos> RAU_CatCampos { get; set; }

    public virtual DbSet<RAU_CatClasificacion> RAU_CatClasificacion { get; set; }

    public virtual DbSet<RAU_CatClasificacionAtencion> RAU_CatClasificacionAtencion { get; set; }

    public virtual DbSet<RAU_CatComplicacion> RAU_CatComplicacion { get; set; }

    public virtual DbSet<RAU_CatConsecuencia> RAU_CatConsecuencia { get; set; }

    public virtual DbSet<RAU_CatEstatus> RAU_CatEstatus { get; set; }

    public virtual DbSet<RAU_CatEstatusObservacion> RAU_CatEstatusObservacion { get; set; }

    public virtual DbSet<RAU_CatFormaOcurrio> RAU_CatFormaOcurrio { get; set; }

    public virtual DbSet<RAU_CatLugarEvento> RAU_CatLugarEvento { get; set; }

    public virtual DbSet<RAU_CatNivelAtencion> RAU_CatNivelAtencion { get; set; }

    public virtual DbSet<RAU_CatProfesionalSalud> RAU_CatProfesionalSalud { get; set; }

    public virtual DbSet<RAU_CatProfesionalSaludIndico> RAU_CatProfesionalSaludIndico { get; set; }

    public virtual DbSet<RAU_CatSeccion> RAU_CatSeccion { get; set; }

    public virtual DbSet<RAU_CatSectorSalud> RAU_CatSectorSalud { get; set; }

    public virtual DbSet<RAU_CatSignosSintomas> RAU_CatSignosSintomas { get; set; }

    public virtual DbSet<RAU_CatSitioAnatomico> RAU_CatSitioAnatomico { get; set; }

    public virtual DbSet<RAU_CatTipoLesion> RAU_CatTipoLesion { get; set; }

    public virtual DbSet<RAU_CatTipoObservador> RAU_CatTipoObservador { get; set; }

    public virtual DbSet<RAU_CatDiagnosticoUnificado> RAU_CatDiagnosticoUnificado { get; set; }

    public virtual DbSet<RAU_Notificacion> RAU_Notificacion { get; set; }

    public virtual DbSet<RAU_Observaciones> RAU_Observaciones { get; set; }

    public virtual DbSet<RAU_ReporteAccAgente> RAU_ReporteAccAgente { get; set; }

    public virtual DbSet<RAU_ReporteAccComoOcurrio> RAU_ReporteAccComoOcurrio { get; set; }

    public virtual DbSet<RAU_ReporteAccConsecuencia> RAU_ReporteAccConsecuencia { get; set; }

    public virtual DbSet<RAU_ReporteAccSitAnatLes> RAU_ReporteAccSitAnatLes { get; set; }

    public virtual DbSet<RAU_ReporteAtnMedica> RAU_ReporteAtnMedica { get; set; }

    public virtual DbSet<RAU_ReporteAtnMedicaIndicaciones> RAU_ReporteAtnMedicaIndicaciones { get; set; }

    public virtual DbSet<RAU_ReporteAtnMedicaProfSalud> RAU_ReporteAtnMedicaProfSalud { get; set; }

    public virtual DbSet<RAU_ReporteAtnMedicaSecSalud> RAU_ReporteAtnMedicaSecSalud { get; set; }

    public virtual DbSet<RAU_ReporteCierre> RAU_ReporteCierre { get; set; }

    public virtual DbSet<RAU_ReporteCierreComplicacion> RAU_ReporteCierreComplicacion { get; set; }

    public virtual DbSet<RAU_ReporteSeguimientos> RAU_ReporteSeguimientos { get; set; }

    public virtual DbSet<RAU_ReporteSignosSintomas> RAU_ReporteSignosSintomas { get; set; }

    public virtual DbSet<RAU_ReporteSospMaltrato> RAU_ReporteSospMaltrato { get; set; }

    public virtual DbSet<RAU_ReporteSospMaltratoAgresor> RAU_ReporteSospMaltratoAgresor { get; set; }

    public virtual DbSet<RAU_ReporteSospMaltratoSitAnatLes> RAU_ReporteSospMaltratoSitAnatLes { get; set; }

    public virtual DbSet<RAU_ReporteSospMaltratoTipoLesion> RAU_ReporteSospMaltratoTipoLesion { get; set; }

    public virtual DbSet<RUN_CapacidadxSala> RUN_CapacidadxSala { get; set; }

    public virtual DbSet<RUN_MigraCapacidad> RUN_MigraCapacidad { get; set; }

    public virtual DbSet<SIMS_AlarmasGuard> SIMS_AlarmasGuard { get; set; }

    public virtual DbSet<SIMS_AlarmasOOAD> SIMS_AlarmasOOAD { get; set; }

    public virtual DbSet<SIMS_CatBrigadas> SIMS_CatBrigadas { get; set; }

    public virtual DbSet<SIMS_CatCalificacionEvaluacionGeneral> SIMS_CatCalificacionEvaluacionGeneral { get; set; }

    public virtual DbSet<SIMS_CatEquipoUtilizado> SIMS_CatEquipoUtilizado { get; set; }

    public virtual DbSet<SIMS_CatEvaluacionGeneral> SIMS_CatEvaluacionGeneral { get; set; }

    public virtual DbSet<SIMS_CatHipotesisPlanteada> SIMS_CatHipotesisPlanteada { get; set; }

    public virtual DbSet<SIMS_CatInstitucionApoyo> SIMS_CatInstitucionApoyo { get; set; }

    public virtual DbSet<SIMS_CatMotivoSinSimulacro> SIMS_CatMotivoSinSimulacro { get; set; }

    public virtual DbSet<SIMS_CatParticipantesAutoridades> SIMS_CatParticipantesAutoridades { get; set; }

    public virtual DbSet<SIMS_CatPersonalEvacuado> SIMS_CatPersonalEvacuado { get; set; }

    public virtual DbSet<SIMS_CatSIAlertamiento> SIMS_CatSIAlertamiento { get; set; }

    public virtual DbSet<SIMS_CatSimulacroGabinete> SIMS_CatSimulacroGabinete { get; set; }

    public virtual DbSet<SIMS_CatTipoEvacuacion> SIMS_CatTipoEvacuacion { get; set; }

    public virtual DbSet<SIMS_CatTipoParticipacion> SIMS_CatTipoParticipacion { get; set; }

    public virtual DbSet<SIMS_DatosSimulacro> SIMS_DatosSimulacro { get; set; }

    public virtual DbSet<SIMS_DatosSimulacroGabinete> SIMS_DatosSimulacroGabinete { get; set; }

    public virtual DbSet<SIMS_Ejecucion> SIMS_Ejecucion { get; set; }

    public virtual DbSet<SIMS_EjecucionBrigadasParticiparon> SIMS_EjecucionBrigadasParticiparon { get; set; }

    public virtual DbSet<SIMS_EjecucionEquipoInstalado_Senalizado> SIMS_EjecucionEquipoInstalado_Senalizado { get; set; }

    public virtual DbSet<SIMS_EjecucionEquipoUsado> SIMS_EjecucionEquipoUsado { get; set; }

    public virtual DbSet<SIMS_EjecucionInstitucionApoyo> SIMS_EjecucionInstitucionApoyo { get; set; }

    public virtual DbSet<SIMS_EjecucionParticipantesAutoridades> SIMS_EjecucionParticipantesAutoridades { get; set; }

    public virtual DbSet<SIMS_EjecucionPersonalEvacuado> SIMS_EjecucionPersonalEvacuado { get; set; }

    public virtual DbSet<SIMS_EjecucionSIAlertamiento> SIMS_EjecucionSIAlertamiento { get; set; }

    public virtual DbSet<SIMS_EvaluacionGeneral> SIMS_EvaluacionGeneral { get; set; }

    public virtual DbSet<SIMS_General> SIMS_General { get; set; }

    public virtual DbSet<SIRE_CatEstatusFirma> SIRE_CatEstatusFirma { get; set; }

    public virtual DbSet<SIRE_CatEstatusGeneral> SIRE_CatEstatusGeneral { get; set; }

    public virtual DbSet<SIRE_CatEstatusRegistro> SIRE_CatEstatusRegistro { get; set; }

    public virtual DbSet<SIRE_CatPeriodosProgramacion> SIRE_CatPeriodosProgramacion { get; set; }

    public virtual DbSet<SIRE_CatTipoObservador> SIRE_CatTipoObservador { get; set; }

    public virtual DbSet<SIRE_CatTipoRegistroRiesgo> SIRE_CatTipoRegistroRiesgo { get; set; }

    public virtual DbSet<SIRE_CatTipoRiesgo> SIRE_CatTipoRiesgo { get; set; }

    public virtual DbSet<SIRE_CorreosNotificacion> SIRE_CorreosNotificacion { get; set; }

    public virtual DbSet<SIRE_Observaciones> SIRE_Observaciones { get; set; }

    public virtual DbSet<SIRE_Registro> SIRE_Registro { get; set; }

    public virtual DbSet<SIRE_RegistroEliminado> SIRE_RegistroEliminado { get; set; }

    public virtual DbSet<SIRE_RegistroFirma> SIRE_RegistroFirma { get; set; }

    public virtual DbSet<SIRE_RegistroFirmaEliminados> SIRE_RegistroFirmaEliminados { get; set; }

    public virtual DbSet<SIRE_RegistroFirmaOOAD> SIRE_RegistroFirmaOOAD { get; set; }

    public virtual DbSet<SIRE_RegistroGeneral> SIRE_RegistroGeneral { get; set; }

    public virtual DbSet<UnidadDomicilio> UnidadDomicilio { get; set; }

    public virtual DbSet<Unidades> Unidades { get; set; }


    public virtual DbSet<VAC_CatEnfermedades> VAC_CatEnfermedades { get; set; }

    public virtual DbSet<VAC_CatMotivosJustificaciones> VAC_CatMotivosJustificaciones { get; set; }

    public virtual DbSet<VAC_CatPeriodoInvernal> VAC_CatPeriodoInvernal { get; set; }

    public virtual DbSet<VAC_CatReactivo> VAC_CatReactivo { get; set; }

    public virtual DbSet<VAC_JustificacionNoVacuna> VAC_JustificacionNoVacuna { get; set; }

    public virtual DbSet<VAC_VacunaAplicada> VAC_VacunaAplicada { get; set; }

    public virtual DbSet<VW_BR_BrotesResumen> VW_BR_BrotesResumen { get; set; }

    public virtual DbSet<VW_BR_CensoPersonas> VW_BR_CensoPersonas { get; set; }

    public virtual DbSet<VW_CECIP_ProyectoResumen> VW_CECIP_ProyectoResumen { get; set; }

    public virtual DbSet<VW_CVMS_Calificaciones> VW_CVMS_Calificaciones { get; set; }

    public virtual DbSet<VW_CVMS_Respuestas> VW_CVMS_Respuestas { get; set; }

    public virtual DbSet<VW_Dashboard_KPIs> VW_Dashboard_KPIs { get; set; }

    public virtual DbSet<VW_MIG_Menu> VW_MIG_Menu { get; set; }

    public virtual DbSet<VW_MIG_RolesPermisos> VW_MIG_RolesPermisos { get; set; }

    public virtual DbSet<VW_MPS_Respuestas> VW_MPS_Respuestas { get; set; }

    public virtual DbSet<VW_MPS_Visitas> VW_MPS_Visitas { get; set; }

    public virtual DbSet<VW_NinosUnidades> VW_NinosUnidades { get; set; }

    public virtual DbSet<VW_PersonalUnidades> VW_PersonalUnidades { get; set; }

    public virtual DbSet<VW_RAU_Eventos> VW_RAU_Eventos { get; set; }

    public virtual DbSet<VW_RAU_Observaciones> VW_RAU_Observaciones { get; set; }

    public virtual DbSet<VW_RandomNum> VW_RandomNum { get; set; }

    public virtual DbSet<VW_SIMS_Simulacros> VW_SIMS_Simulacros { get; set; }

    public virtual DbSet<VW_SIRE_RegistroFirmas> VW_SIRE_RegistroFirmas { get; set; }

    public virtual DbSet<VW_SIRE_RegistroGeneral> VW_SIRE_RegistroGeneral { get; set; }

    public virtual DbSet<VW_SIRE_Registros> VW_SIRE_Registros { get; set; }

    public virtual DbSet<VW_Unidades> VW_Unidades { get; set; }

    public virtual DbSet<VW_UnidadesDomicilio> VW_UnidadesDomicilio { get; set; }

    public virtual DbSet<VW_Usuarios> VW_Usuarios { get; set; }

    public virtual DbSet<VW_VAC_JustificacionesNoVacuna> VW_VAC_JustificacionesNoVacuna { get; set; }

    public virtual DbSet<VW_VAC_VacunasAplicadas> VW_VAC_VacunasAplicadas { get; set; }

    public virtual DbSet<V_MPS_CatPregunta> V_MPS_CatPregunta { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MIG_AvisoPrivacidadFirma>(entity =>
        {
            entity.HasKey(e => e.iCveFirmaAviso);
            entity.ToTable("MIG_AvisoPrivacidadFirma");
        });

        modelBuilder.Entity<BR_CatCampos>(entity =>
        {
            entity.HasKey(e => e.iCveCampo);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cControl).HasMaxLength(200);
            entity.Property(e => e.cDescCampo).HasMaxLength(200);

            entity.HasOne(d => d.iCveSeccionNavigation).WithMany(p => p.BR_CatCampos)
                .HasForeignKey(d => d.iCveSeccion)
                .HasConstraintName("FK_BR_CatCampos_BR_CatSeccion");
        });

        modelBuilder.Entity<BR_CatCensoEstatus>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusCenso);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescCensoEstatus)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatEstatus>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEstatus)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatEstatusObservacion>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusObservacion);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEstatusObservacion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatFactorRiesgo>(entity =>
        {
            entity.HasKey(e => e.iCveFactorRiesgo);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cAbreviatura)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.cDescFactorRiesgo)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatFuenteContagio>(entity =>
        {
            entity.HasKey(e => e.iCveFuenteContagio);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescFuenteContagio)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatMedidasAccion>(entity =>
        {
            entity.HasKey(e => e.iCveMedidasAccion);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cAbreviatura)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.cDescMedidasAccion)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatMedidasInstrucciones>(entity =>
        {
            entity.HasKey(e => e.iCveMedidasInstrucciones);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescMedidasInstrucciones)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveMedidasAccionNavigation).WithMany(p => p.BR_CatMedidasInstrucciones)
                .HasForeignKey(d => d.iCveMedidasAccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BR_CatMedInstrucciones_BR_CatMedAccion_NEW");
        });

        modelBuilder.Entity<BR_CatMedioNotificacion>(entity =>
        {
            entity.HasKey(e => e.iCveMedioNotificacion);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescMedioNotificacion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatPatologia>(entity =>
        {
            entity.HasKey(e => e.iCvePatologia);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.bPatologiaResumida).HasDefaultValueSql("((0))");
            entity.Property(e => e.cDescPatologia)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatDiagnosticoUnificado>(entity =>
        {
            entity.HasKey(e => e.iCveDiagnosticoUnificado);
            entity.Property(e => e.cDescripcion).HasMaxLength(250).IsUnicode(false);
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<BR_CatSeccion>(entity =>
        {
            entity.HasKey(e => e.iCveSeccion);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescSeccion).HasMaxLength(200);
        });

        modelBuilder.Entity<BR_CatTipoManejo>(entity =>
        {
            entity.HasKey(e => e.iCveTipoManejo);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescTipoManejo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatTipoMuestra>(entity =>
        {
            entity.HasKey(e => e.iCveTipoMuestra);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescTipoMuestra)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_CatTipoObservador>(entity =>
        {
            entity.HasKey(e => e.iCveTipoObservador);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescTipoObservador)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatDiagnosticoUnificado>(entity =>
        {
            entity.HasKey(e => e.iCveDiagnosticoUnificado);
            entity.Property(e => e.cDescripcion).HasMaxLength(250).IsUnicode(false);
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<BR_CatTipoPersona>(entity =>
        {
            entity.HasKey(e => e.iCveTipoPersona);

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescTipoPersona)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BR_Censo>(entity =>
        {
            entity.HasKey(e => e.iCveCenso).HasName("PK_BR_Censo_1");

            entity.HasIndex(e => e.iCveBroteGeneral, "IX_BR_Censo_BroteGeneral");

            entity.HasIndex(e => e.iCveBroteGeneral, "IX_BR_Censo_iCveBroteGeneral");

            entity.HasIndex(e => e.iCveRegistroPersona, "IX_BR_Censo_iCveRegistroPersona");

            entity.Property(e => e.iCveCenso).ValueGeneratedNever();
            entity.Property(e => e.cDescPuesto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.cDiagnosticoFinal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cHospSecSalIMSS).HasMaxLength(200);
            entity.Property(e => e.cHospSecSalOtro).HasMaxLength(200);
            entity.Property(e => e.cHospSecSalPriv).HasMaxLength(200);
            entity.Property(e => e.cNSS)
                .HasMaxLength(18)
                .IsUnicode(false);
            entity.Property(e => e.cObservaciones)
                .HasMaxLength(4000)
                .IsUnicode(false);
            entity.Property(e => e.cOtraTipoMuestra)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cResultadoLaboratorio)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaAtencionMedica).HasColumnType("date");
            entity.Property(e => e.dFechaConfirmacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaDefuncion).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioSintomas).HasColumnType("date");
            entity.Property(e => e.dFechaMuestra).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaReingresoGuarderia).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.dHospFechaEgreso).HasColumnType("datetime");
            entity.Property(e => e.dHospFechaIngreso).HasColumnType("datetime");

            entity.HasOne(d => d.iCveBroteGeneralNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveBroteGeneral)
                .HasConstraintName("FK_BR_Censo_BR_Registro");

            entity.HasOne(d => d.iCveEstatusCensoNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveEstatusCenso)
                .HasConstraintName("FK_BR_Censo_BR_CatCensoEstatus");

            entity.HasOne(d => d.iCvePatologiaNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCvePatologia)
                .HasConstraintName("FK_BR_Censo_BR_CatPatologia");

            entity.HasOne(d => d.iCveRegistroPersonaNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveRegistroPersona)
                .HasConstraintName("FK_BR_Censo_Persona");

            entity.HasOne(d => d.iCveSalaNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveSala)
                .HasConstraintName("FK_BR_Censo_CatSalas");

            entity.HasOne(d => d.iCveTipoManejoNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveTipoManejo)
                .HasConstraintName("FK_BR_Censo_BR_CatTipoManejo");

            entity.HasOne(d => d.iCveTipoMuestraNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveTipoMuestra)
                .HasConstraintName("FK_BR_Censo_BR_CatTipoMuestra");

            entity.HasOne(d => d.iCveTipoPersonaNavigation).WithMany(p => p.BR_Censo)
                .HasForeignKey(d => d.iCveTipoPersona)
                .HasConstraintName("FK_BR_Censo_BR_CatTipoPersona");
        });

        modelBuilder.Entity<BR_FactoresIdentificados>(entity =>
        {
            entity.HasKey(e => e.iCveFactoresIdentidficados);

            entity.HasIndex(e => e.iCveBroteGeneral, "IX_BR_FactoresIdentificados_iCveBroteGeneral");

            entity.Property(e => e.iCveFactoresIdentidficados).ValueGeneratedNever();
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveBroteGeneralNavigation).WithMany(p => p.BR_FactoresIdentificados)
                .HasForeignKey(d => d.iCveBroteGeneral)
                .HasConstraintName("FK_BR_FactoresIdentificados_BR_Registro");

            entity.HasOne(d => d.iCveFactorNavigation).WithMany(p => p.BR_FactoresIdentificados)
                .HasForeignKey(d => d.iCveFactor)
                .HasConstraintName("FK_BR_FactoresIdentificados_BR_CatFactorRiesgo");
        });

        modelBuilder.Entity<BR_MedidasIdentificadasME>(entity =>
        {
            entity.HasKey(e => e.iCveIdentificadaME);

            entity.Property(e => e.iCveIdentificadaME).ValueGeneratedNever();
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveBroteGeneralNavigation).WithMany(p => p.BR_MedidasIdentificadasME)
                .HasForeignKey(d => d.iCveBroteGeneral)
                .HasConstraintName("FK_BR_MedidasIdentificadasME_BR_Registro");

            entity.HasOne(d => d.iCveMedidaNavigation).WithMany(p => p.BR_MedidasIdentificadasME)
                .HasForeignKey(d => d.iCveMedida)
                .HasConstraintName("FK_BR_MedIdentME_BR_CatMedidasAccion");
        });

        modelBuilder.Entity<BR_MedidasIdentificadasMG>(entity =>
        {
            entity.HasKey(e => e.iCveIdentificadaMG);

            entity.Property(e => e.iCveIdentificadaMG).ValueGeneratedNever();
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveBroteGeneralNavigation).WithMany(p => p.BR_MedidasIdentificadasMG)
                .HasForeignKey(d => d.iCveBroteGeneral)
                .HasConstraintName("FK_BR_MedidasIdentificadasMG_BR_Registro");

            entity.HasOne(d => d.iCveMedidaNavigation).WithMany(p => p.BR_MedidasIdentificadasMG)
                .HasForeignKey(d => d.iCveMedida)
                .HasConstraintName("FK_BR_MedIdentMG_BR_CatMedidasAccion");
        });

        modelBuilder.Entity<BR_MedidasSalaGrupo>(entity =>
        {
            entity.HasKey(e => e.iCveMedidasSalaGrupo);

            entity.Property(e => e.iCveMedidasSalaGrupo).ValueGeneratedNever();
            entity.Property(e => e.dAislamientoInicio).HasColumnType("datetime");
            entity.Property(e => e.dAislamientoTermino).HasColumnType("datetime");
            entity.Property(e => e.dCierreTemporalInicio).HasColumnType("datetime");
            entity.Property(e => e.dCierreTemporalTermino).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveBroteGeneralNavigation).WithMany(p => p.BR_MedidasSalaGrupo)
                .HasForeignKey(d => d.iCveBroteGeneral)
                .HasConstraintName("FK_BR_MedidasSalaGrupo_BR_Registro");

            entity.HasOne(d => d.iCveSalaNavigation).WithMany(p => p.BR_MedidasSalaGrupo)
                .HasForeignKey(d => d.iCveSala)
                .HasConstraintName("FK_BR_MedSalaGrupo_CatSalas");
        });

        modelBuilder.Entity<BR_Observaciones>(entity =>
        {
            entity.HasKey(e => e.iCveObservacion);

            entity.HasIndex(e => e.iCveBroteGeneral, "IX_BR_Observaciones_iCveBroteGeneral");

            entity.HasIndex(e => e.iCveCampo, "IX_BR_Observaciones_iCveCampo");

            entity.Property(e => e.iCveObservacion).ValueGeneratedNever();
            entity.Property(e => e.cObservacion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaObservacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveBroteGeneralNavigation).WithMany(p => p.BR_Observaciones)
                .HasForeignKey(d => d.iCveBroteGeneral)
                .HasConstraintName("FK_BR_Observaciones_BR_Registro");

            entity.HasOne(d => d.iCveCampoNavigation).WithMany(p => p.BR_Observaciones)
                .HasForeignKey(d => d.iCveCampo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BR_Observaciones_BR_CatCampos");

            entity.HasOne(d => d.iCveEstatusObservacionNavigation).WithMany(p => p.BR_Observaciones)
                .HasForeignKey(d => d.iCveEstatusObservacion)
                .HasConstraintName("FK_BR_Observaciones_BR_CatEstatusObservacion");

            entity.HasOne(d => d.iCveTipoObservadorNavigation).WithMany(p => p.BR_Observaciones)
                .HasForeignKey(d => d.iCveTipoObservador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BR_Observaciones_BR_CatTipoObservador");
        });

        modelBuilder.Entity<BR_Registro>(entity =>
        {
            entity.HasKey(e => e.iCveBroteGeneral);

            entity.HasIndex(e => e.dFechaInicioBrote, "IX_BR_Registro_dFechaInicioBrote");

            entity.HasIndex(e => e.iCvePatologia, "IX_BR_Registro_iCvePatologia");

            entity.HasIndex(e => e.iCveUnica, "IX_BR_Registro_iCveUnica");

            entity.Property(e => e.bAislamientoSalas).HasDefaultValueSql("((0))");
            entity.Property(e => e.bCasoAislado).HasDefaultValueSql("((0))");
            entity.Property(e => e.bCierreGuarderia).HasDefaultValueSql("((0))");
            entity.Property(e => e.bCierreTempSalas).HasDefaultValueSql("((0))");
            entity.Property(e => e.bEnvioEvidencias).HasDefaultValueSql("((0))");
            entity.Property(e => e.bVisitaRVE).HasDefaultValueSql("((0))");
            entity.Property(e => e.cFirma)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cObservacionesAdicionales)
                .HasMaxLength(4000)
                .IsUnicode(false);
            entity.Property(e => e.cOtraFuenteContagio)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cOtraPatologia)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cOtroMedioNotificacionDG)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cOtroMedioNotificacionRVE)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dCierreGuarderiaInicio).HasColumnType("date");
            entity.Property(e => e.dCierreGuarderiaTermino).HasColumnType("date");
            entity.Property(e => e.dFechaCierreBrote).HasColumnType("date");
            entity.Property(e => e.dFechaInicioBrote).HasColumnType("date");
            entity.Property(e => e.dFechaInicioSintomasPrimerCaso).HasColumnType("date");
            entity.Property(e => e.dFechaNotificacionDG).HasColumnType("date");
            entity.Property(e => e.dFechaNotificacionUMF).HasColumnType("date");
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimoCaso).HasColumnType("date");
            entity.Property(e => e.dFechaVisitaRVE).HasColumnType("date");

            entity.HasOne(d => d.iCveCatEstatusNavigation).WithMany(p => p.BR_Registro)
                .HasForeignKey(d => d.iCveCatEstatus)
                .HasConstraintName("FK_BR_Registro_BR_CatEstatus");

            entity.HasOne(d => d.iCveFuenteContagioNavigation).WithMany(p => p.BR_Registro)
                .HasForeignKey(d => d.iCveFuenteContagio)
                .HasConstraintName("FK_BR_Registro_BR_CatFuenteContagio");

            entity.HasOne(d => d.iCveMedioNotificacionDGNavigation).WithMany(p => p.BR_RegistroiCveMedioNotificacionDGNavigation)
                .HasForeignKey(d => d.iCveMedioNotificacionDG)
                .HasConstraintName("FK_BR_Registro_BR_CatMedioNotif_DG");

            entity.HasOne(d => d.iCveMedioNotificacionRVENavigation).WithMany(p => p.BR_RegistroiCveMedioNotificacionRVENavigation)
                .HasForeignKey(d => d.iCveMedioNotificacionRVE)
                .HasConstraintName("FK_BR_Registro_BR_CatMedioNotif_RVE");
        });

        modelBuilder.Entity<BR_VW_Campos>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BR_VW_Campos");

            entity.Property(e => e.cControl).HasMaxLength(200);
            entity.Property(e => e.cDescCampo).HasMaxLength(200);
            entity.Property(e => e.cDescSeccion).HasMaxLength(200);
        });

        modelBuilder.Entity<CECIP_CatDireccionResponsable>(entity =>
        {
            entity.HasKey(e => e.iCveDireccionResponsable).HasName("PK_CECIP_CatDireccionResponsable_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescDireccionResponsable)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_CatDonTipoDonante>(entity =>
        {
            entity.HasKey(e => e.iCveDonTipoDonante).HasName("PK_CECIP_CatDonTipoDonante_NEW");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescDonTipoDonante).HasMaxLength(50);
        });

        modelBuilder.Entity<CECIP_CatEstatusObservacion>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusObservacion).HasName("PK_CECIP_CatEstatusObservacion_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_CatEstatusProyecto>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusProyecto).HasName("PK_CECIP_CatEstatusProyecto_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_CatEstatusTransicion>(entity =>
        {
            entity.HasKey(e => new { e.iCveCatEstatusTransicion, e.iCveEstatusDestino });

            entity.Property(e => e.bObligatorio).HasDefaultValueSql("((0))");
            entity.Property(e => e.iPorcentajeRequerido).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.iCveCatEstatusTransicionNavigation).WithMany(p => p.CECIP_CatEstatusTransicioniCveCatEstatusTransicionNavigation)
                .HasForeignKey(d => d.iCveCatEstatusTransicion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_EstTrans_EstatusOrigen");

            entity.HasOne(d => d.iCveEstatusDestinoNavigation).WithMany(p => p.CECIP_CatEstatusTransicioniCveEstatusDestinoNavigation)
                .HasForeignKey(d => d.iCveEstatusDestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_EstTrans_EstatusDestino");
        });

        modelBuilder.Entity<CECIP_CatFase>(entity =>
        {
            entity.HasKey(e => e.iCveFase).HasName("PK_CECIP_CatFase_NEW");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cColor)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
        });

        modelBuilder.Entity<CECIP_CatMeta>(entity =>
        {
            entity.HasKey(e => e.iCveMeta).HasName("PK_CECIP_CatMeta_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cEFE_KEY)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cMUN_KEY)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<CECIP_CatMetaAnual>(entity =>
        {
            entity.HasKey(e => new { e.iCveCatMetaAnual, e.iAnio }).HasName("PK_CECIP_CatMetaAnual_NEW");

            entity.Property(e => e.iCveCatMetaAnual).ValueGeneratedOnAdd();
            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCatMetaAnualNavigation).WithMany(p => p.CECIP_CatMetaAnual)
                .HasForeignKey(d => d.iCveCatMetaAnual)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_CatMetaAnual_Meta");
        });

        modelBuilder.Entity<CECIP_CatOpcionesRespuesta>(entity =>
        {
            entity.HasKey(e => e.iCveOpcionRespuesta).HasName("PK_CECIP_CatOpcionesRespuesta_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_CatPregunta>(entity =>
        {
            entity.HasKey(e => new { e.iCveCatPregunta, e.iCvePregunta }).HasName("PK_CECIP_CatPregunta_NEW");

            entity.Property(e => e.iCvePregunta).ValueGeneratedOnAdd();
            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cAbreviatura).HasMaxLength(50);
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionLarga).HasMaxLength(1000);
            entity.Property(e => e.cEjecuta).HasMaxLength(200);
            entity.Property(e => e.cEjecutaExterno).HasMaxLength(200);
            entity.Property(e => e.cTipo)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveDireccionResponsableNavigation).WithMany(p => p.CECIP_CatPregunta)
                .HasForeignKey(d => d.iCveDireccionResponsable)
                .HasConstraintName("FK_CECIP_CatPregunta_DirResp");
        });

        modelBuilder.Entity<CECIP_CatPrioridad>(entity =>
        {
            entity.HasKey(e => e.iCvePrioridad).HasName("PK_CECIP_CatPrioridad_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescPrioridad)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_CatSeccion>(entity =>
        {
            entity.HasKey(e => e.iCveSeccion).HasName("PK_CECIP_CatSeccion_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cAbreviatura).HasMaxLength(50);
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveFaseNavigation).WithMany(p => p.CECIP_CatSeccion)
                .HasForeignKey(d => d.iCveFase)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_CatSeccion_Fase");
        });

        modelBuilder.Entity<CECIP_CatTipoCECI>(entity =>
        {
            entity.HasKey(e => e.iCveTipoCECI).HasName("PK_CECIP_CatTipoCECI_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_CatTipoPropiedad>(entity =>
        {
            entity.HasKey(e => e.iCveTipoPropiedad).HasName("PK_CECIP_CatTipoPropiedad_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CECIP_HistorialEstatus>(entity =>
        {
            entity.HasKey(e => e.iCveHistorial);

            entity.Property(e => e.iCveHistorial).ValueGeneratedNever();
            entity.Property(e => e.cMotivo).HasMaxLength(500);
            entity.Property(e => e.dFechaCambio).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusAnteriorNavigation).WithMany(p => p.CECIP_HistorialEstatusiCveEstatusAnteriorNavigation)
                .HasForeignKey(d => d.iCveEstatusAnterior)
                .HasConstraintName("FK_CECIP_HistorialEstatus_EstatusAnterior");

            entity.HasOne(d => d.iCveEstatusNuevoNavigation).WithMany(p => p.CECIP_HistorialEstatusiCveEstatusNuevoNavigation)
                .HasForeignKey(d => d.iCveEstatusNuevo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_HistorialEstatus_EstatusNuevo");

            entity.HasOne(d => d.iCveProyectoNavigation).WithMany(p => p.CECIP_HistorialEstatus)
                .HasForeignKey(d => d.iCveProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_Historial_Proyecto");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuario)
                .HasConstraintName("FK_CECIP_HistorialEstatus_Usuario");
        });

        modelBuilder.Entity<CECIP_PreguntaTipoDonante>(entity =>
        {
            entity.HasKey(e => e.iCvePreguntaTipoDonante);

            entity.HasIndex(e => new { e.bActivo, e.iCvePregunta, e.iCveTipoDonante }, "IX_PregTipoDon_Activo");

            entity.Property(e => e.iCvePreguntaTipoDonante).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveTipoDonanteNavigation).WithMany(p => p.CECIP_PreguntaTipoDonante)
                .HasForeignKey(d => d.iCveTipoDonante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_PregTD_TipoDonante");
        });

        modelBuilder.Entity<CECIP_Proyecto>(entity =>
        {
            entity.HasKey(e => e.iCveProyecto);

            entity.HasIndex(e => new { e.cCveDelegacion, e.fLatitud, e.fLongitud }, "IX_CECIP_Proyecto_Delegacion_Coords");

            entity.HasIndex(e => new { e.cCveDelegacion, e.fLatitud, e.fLongitud }, "IX_Proyecto_LatLon_Del");

            entity.Property(e => e.iCveProyecto).ValueGeneratedNever();
            entity.Property(e => e.bRequiereSubdivision).HasDefaultValueSql("((0))");
            entity.Property(e => e.cAccionesARealizar).IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDireccion).HasMaxLength(3000);
            entity.Property(e => e.cEFE_KEY)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cLOC_KEY)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cMP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.cMUN_KEY)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cMedioIngreso).HasMaxLength(200);
            entity.Property(e => e.cMotivoCancelacion).HasMaxLength(4000);
            entity.Property(e => e.cNombreUnidadReserva).HasMaxLength(300);
            entity.Property(e => e.cRFI).HasMaxLength(300);
            entity.Property(e => e.cUnidad).HasMaxLength(1000);
            entity.Property(e => e.dFechaCancelacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaIngreso).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioProbableObra).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioProyecto).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.cCveDelegacionNavigation).WithMany()
                .HasForeignKey(d => d.cCveDelegacion)
                .HasConstraintName("FK_CECIP_Proyecto_CatDelegaciones");

            entity.HasOne(d => d.cEFE_KEYNavigation).WithMany(p => p.CECIP_Proyecto)
                .HasForeignKey(d => d.cEFE_KEY)
                .HasConstraintName("FK_CECIP_Proyecto_INEGI_Entidad");

            entity.HasOne(d => d.iCveEstatusProyectoNavigation).WithMany(p => p.CECIP_Proyecto)
                .HasForeignKey(d => d.iCveEstatusProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_Proyecto_Estatus");

            entity.HasOne(d => d.iCveTipoDonanteNavigation).WithMany(p => p.CECIP_Proyecto)
                .HasForeignKey(d => d.iCveTipoDonante)
                .HasConstraintName("FK_CECIP_Proyecto_TipoDonante");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_CECIP_Proyecto_UsuarioRegistro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_CECIP_Proyecto_UsuarioActualizacion");

            entity.HasOne(d => d.cCve).WithMany()
                .HasPrincipalKey(p => new { p.cCveDelegacion, p.cCveLocalidad })
                .HasForeignKey(d => new { d.cCveDelegacion, d.cCveLocalidad })
                .HasConstraintName("FK_CECIP_Proyecto_CatLocalidades");

            entity.HasOne(d => d.c).WithMany(p => p.CECIP_Proyecto)
                .HasForeignKey(d => new { d.cEFE_KEY, d.cMUN_KEY })
                .HasConstraintName("FK_CECIP_Proyecto_INEGI_Municipio");

            entity.HasOne(d => d.cNavigation).WithMany(p => p.CECIP_Proyecto)
                .HasForeignKey(d => new { d.cEFE_KEY, d.cMUN_KEY, d.cLOC_KEY })
                .HasConstraintName("FK_CECIP_Proyecto_INEGI_Localidad");
        });

        modelBuilder.Entity<CECIP_ProyectoDescartes>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.iCveRegistro).ValueGeneratedNever();
            entity.Property(e => e.cMotivoDescarte).HasMaxLength(500);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProyectoNavigation).WithMany(p => p.CECIP_ProyectoDescartes)
                .HasForeignKey(d => d.iCveProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyDesc_Proyecto");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_CECIP_ProyectoDescartes_UsuarioRegistro");
        });

        modelBuilder.Entity<CECIP_ProyectoImagen>(entity =>
        {
            entity.HasKey(e => e.iCveImagen);

            entity.Property(e => e.iCveImagen).ValueGeneratedNever();
            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cRutaImagen).HasMaxLength(500);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProyectoNavigation).WithMany(p => p.CECIP_ProyectoImagen)
                .HasForeignKey(d => d.iCveProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyImg_Proyecto");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_CECIP_ProyectoImagen_UsuarioRegistro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_CECIP_ProyectoImagen_UsuarioActualizacion");
        });

        modelBuilder.Entity<CECIP_ProyectoObservacion>(entity =>
        {
            entity.HasKey(e => e.iCveObservaciones);

            entity.HasIndex(e => e.iCveProyecto, "IX_ProjObs_Proyecto");

            entity.Property(e => e.iCveObservaciones).ValueGeneratedNever();
            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cObservacionGeneral).HasMaxLength(400);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusObservacionNavigation).WithMany(p => p.CECIP_ProyectoObservacion)
                .HasForeignKey(d => d.iCveEstatusObservacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyObs_EstatusObs");

            entity.HasOne(d => d.iCveProyectoNavigation).WithMany(p => p.CECIP_ProyectoObservacion)
                .HasForeignKey(d => d.iCveProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyObs_Proyecto");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_CECIP_ProyectoObservacion_UsuarioRegistro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_CECIP_ProyectoObservacion_UsuarioActualizacion");
        });

        modelBuilder.Entity<CECIP_ProyectoRespuesta>(entity =>
        {
            entity.HasKey(e => new { e.iCveProyecto, e.iCveSeccion, e.iCvePregunta });

            entity.HasIndex(e => new { e.iCveProyecto, e.iCvePregunta }, "IX_ProyRespuesta_Proyecto_Pregunta");

            entity.Property(e => e.dFechaCompromiso).HasColumnType("datetime");
            entity.Property(e => e.dFechaConcluido).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveOpcionRespuestaNavigation).WithMany(p => p.CECIP_ProyectoRespuesta)
                .HasForeignKey(d => d.iCveOpcionRespuesta)
                .HasConstraintName("FK_CECIP_ProyResp_Opcion");

            entity.HasOne(d => d.iCveProyectoNavigation).WithMany(p => p.CECIP_ProyectoRespuesta)
                .HasForeignKey(d => d.iCveProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyResp_Proyecto");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_CECIP_ProyectoRespuesta_UsuarioRegistro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_CECIP_ProyectoRespuesta_UsuarioActualizacion");

            entity.HasOne(d => d.iCve).WithMany(p => p.CECIP_ProyectoRespuesta)
                .HasForeignKey(d => new { d.iCveSeccion, d.iCvePregunta })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyResp_Pregunta");
        });

        modelBuilder.Entity<CECIP_ProyectoSeccionAvance>(entity =>
        {
            entity.HasKey(e => new { e.iCveProyecto, e.iCveSeccion });

            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.fPorcentaje).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.iCveProyectoNavigation).WithMany(p => p.CECIP_ProyectoSeccionAvance)
                .HasForeignKey(d => d.iCveProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_ProyAvance_Proyecto");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_CECIP_ProyectoSeccionAvance_UsuarioActualizacion");
        });

        modelBuilder.Entity<CECIP_RelEstatusFase>(entity =>
        {
            entity.HasKey(e => new { e.iCveEstatus, e.iCveFase });

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.CECIP_RelEstatusFase)
                .HasForeignKey(d => d.iCveEstatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_RelEstatusFase_Estatus");

            entity.HasOne(d => d.iCveFaseNavigation).WithMany(p => p.CECIP_RelEstatusFase)
                .HasForeignKey(d => d.iCveFase)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CECIP_RelEstatusFase_Fase");
        });

        modelBuilder.Entity<CVMS_AsignacionGuarderias>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CVMS_AsignacionGuarderias_Unidades");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CVMS_AsignacionGuarderias_Usuarios");
        });

        modelBuilder.Entity<CVMS_CatDocumentos>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cArchivo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveTipoDocumentoNavigation).WithMany(p => p.CVMS_CatDocumentos)
                .HasForeignKey(d => d.iCveTipoDocumento)
                .HasConstraintName("FK_CVMS_CatDocumentos_CVMS_CatTipoDocumento");
        });

        modelBuilder.Entity<CVMS_CatEstatus>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusCVMS);

            entity.Property(e => e.cDescEstatusCVMS)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CVMS_CatInstalacionGAS>(entity =>
        {
            entity.HasKey(e => e.iCveInstalacionGAS);

            entity.Property(e => e.cDescInstalacionGAS)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CVMS_CatPregunta>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroPregunta);

            entity.Property(e => e.cPregunta).HasMaxLength(500);

            entity.HasOne(d => d.iCveSubSeccionGeneralNavigation).WithMany(p => p.CVMS_CatPregunta)
                .HasForeignKey(d => d.iCveSubSeccionGeneral)
                .HasConstraintName("FK_CVMS_CatPregunta_CVMS_CatSubSeccion");
        });

        modelBuilder.Entity<CVMS_CatSeccion>(entity =>
        {
            entity.HasKey(e => e.iCveSeccion);

            entity.Property(e => e.cSeccionNumeral).HasMaxLength(50);
            entity.Property(e => e.cSeccionTitulo)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CVMS_CatSubSeccion>(entity =>
        {
            entity.HasKey(e => e.iCveSubSeccionGeneral);

            entity.Property(e => e.cSubSeccionPie)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cSubSeccionTitulo1)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cSubSeccionTitulo2)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveSeccionNavigation).WithMany(p => p.CVMS_CatSubSeccion)
                .HasForeignKey(d => d.iCveSeccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CVMS_CatSubSeccion_CVMS_CatSeccion");
        });

        modelBuilder.Entity<CVMS_CatTipoDocumento>(entity =>
        {
            entity.HasKey(e => e.iCveTipoDocumento).HasName("PK_CVMS_TipoDocumento");

            entity.Property(e => e.cDescTipoDocumento).HasMaxLength(500);
        });

        modelBuilder.Entity<CVMS_CatTipoRespuesta>(entity =>
        {
            entity.HasKey(e => e.iCveCatTipoRespuesta);

            entity.Property(e => e.cDescTipoRespuesta).HasMaxLength(500);
        });

        modelBuilder.Entity<CVMS_Notificacion>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.iCveUnica, "IX_Notificacion_CveUnica");

            entity.HasIndex(e => e.iCveVersion, "IX_Notificacion_CveVersion");

            entity.HasIndex(e => e.iCveEstatusCVMS, "IX_Notificacion_Estatus");

            entity.Property(e => e.dFechaAplicacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.iCveNotificacion).ValueGeneratedOnAdd();

            entity.HasOne(d => d.iCveEstatusCVMSNavigation).WithMany()
                .HasForeignKey(d => d.iCveEstatusCVMS)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificacion_NEW_CatEstatus");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificacion_NEW_Unidades");

            entity.HasOne(d => d.iCveVersionNavigation).WithMany()
                .HasForeignKey(d => d.iCveVersion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificacion_NEW_VersionCuestionario");
        });

        modelBuilder.Entity<CVMS_OpcionRespuesta>(entity =>
        {
            entity.HasKey(e => e.iCveOpcionRespuesta).HasName("PK_CVMS_OpcionRespuesta_NEW");

            entity.HasIndex(e => e.iCveCatTipoRespuesta, "IX_OpcionRespuesta_CveTipoRespuesta");

            entity.Property(e => e.bActiva)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescRespuesta).HasMaxLength(200);
        });

        modelBuilder.Entity<CVMS_Respuestas>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.dFechaRegistro, "IX_CVMS_Respuestas_dFechaRegistro");

            entity.HasIndex(e => e.iCveUnica, "IX_CVMS_Respuestas_iCveUnica");

            entity.HasIndex(e => e.iCveUnica, "IX_CVMS_Respuestas_iCveUnica2");

            entity.HasIndex(e => e.iCveVersion, "IX_CVMS_Respuestas_iCveVersion");

            entity.HasIndex(e => e.iCveVersion, "IX_CVMS_Respuestas_iCveVersion2");

            entity.HasIndex(e => e.iCveUnica, "IX_Respuestas_CveUnica");

            entity.HasIndex(e => e.iCveVersion, "IX_Respuestas_CveVersion");

            entity.HasIndex(e => e.iCveVersionPregunta, "IX_Respuestas_CveVersionPregunta");

            entity.HasIndex(e => e.dFechaRegistro, "IX_Respuestas_FechaRegistro");

            entity.Property(e => e.cRespuestaAbierta).HasMaxLength(1000);
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.iCveRegistroRespuesta).ValueGeneratedOnAdd();

            entity.HasOne(d => d.iCveOpcionRespuestaNavigation).WithMany()
                .HasForeignKey(d => d.iCveOpcionRespuesta)
                .HasConstraintName("FK_Respuestas_NEW_OpcionRespuesta");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Respuestas_NEW_Unidades");

            entity.HasOne(d => d.iCveVersionNavigation).WithMany()
                .HasForeignKey(d => d.iCveVersion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Respuestas_NEW_VersionCuestionario");

            entity.HasOne(d => d.iCveVersionPreguntaNavigation).WithMany()
                .HasForeignKey(d => d.iCveVersionPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Respuestas_NEW_VersionPregunta");
        });

        modelBuilder.Entity<CVMS_VersionCuestionario>(entity =>
        {
            entity.HasKey(e => e.iCveVersion).HasName("PK_CVMS_VersionCuestionario_NEW");

            entity.HasIndex(e => new { e.iSemestre, e.iAnio }, "IX_VersionCuestionario_SemestreAnio");

            entity.Property(e => e.bActiva)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescripcion).HasMaxLength(200);
            entity.Property(e => e.dFechaFinVigencia).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioVigencia).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<CVMS_VersionPregunta>(entity =>
        {
            entity.HasKey(e => e.iCveVersionPregunta).HasName("PK_CVMS_VersionPregunta_NEW");

            entity.HasIndex(e => e.iCveRegistroPregunta, "IX_VersionPregunta_CvePregunta");

            entity.HasIndex(e => e.iCveSubSeccionGeneral, "IX_VersionPregunta_CveSubSeccion");

            entity.HasIndex(e => e.iCveVersion, "IX_VersionPregunta_CveVersion");

            entity.Property(e => e.bActiva)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.bObligatoria)
                .IsRequired()
                .HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveCatTipoRespuestaNavigation).WithMany(p => p.CVMS_VersionPregunta)
                .HasForeignKey(d => d.iCveCatTipoRespuesta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VersionPregunta_NEW_CatTipoRespuesta");

            entity.HasOne(d => d.iCveRegistroPreguntaNavigation).WithMany(p => p.CVMS_VersionPregunta)
                .HasForeignKey(d => d.iCveRegistroPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VersionPregunta_NEW_CatPregunta");

            entity.HasOne(d => d.iCveSubSeccionGeneralNavigation).WithMany(p => p.CVMS_VersionPregunta)
                .HasForeignKey(d => d.iCveSubSeccionGeneral)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VersionPregunta_NEW_CatSubSeccion");
        });

        modelBuilder.Entity<CatDelegaciones>(entity =>
        {
            entity.HasKey(e => e.cCveDelegacion).HasName("PK_CatDelegaciones_NEW");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatEntidadFederativa>(entity =>
        {
            entity.HasKey(e => e.iCveEntidadFederativa).HasName("PK_CatEntidadFederativa_NEW");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEntidadFederativa)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatEsquema>(entity =>
        {
            entity.HasKey(e => e.cCveEsquema).HasName("PK_CatEsquema_NEW");

            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cEsquema)
                .HasMaxLength(250)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatEstatusNino>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusNino).HasName("PK_CatEstatusNino_NEW");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEstatusNino)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatEstatusPersonal>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusPersonal).HasName("PK_CatEstatusPersonal_NEW");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEstatusPersonal)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatPuesto>(entity =>
        {
            entity.HasKey(e => e.iCveCatPuesto);

            entity.ToTable("CatPuesto");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.Property(e => e.bPuestoCLIC).HasDefaultValueSql("((0))");
            entity.Property(e => e.cDescPuesto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });


        modelBuilder.Entity<CatEstatusUnidad>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusUnidad).HasName("PK_CatEstatusUnidad_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEstatusUnidad)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatEstatusUsuario>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusUsuario).HasName("PK_CatEstatusUsuario_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescEstatusUsuario)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatLocalidades>(entity =>
        {
            entity.HasKey(e => e.iCveLocalidad).HasName("PK_CatLocalidades_1");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDescLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<CatSalas>(entity =>
        {
            entity.HasKey(e => e.iCveSala);

            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionCorta)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Cat_INEGI_Entidades>(entity =>
        {
            entity.HasKey(e => e.cEFE_KEY).HasName("PK_CatINEGIEntidades");

            entity.Property(e => e.cEFE_KEY)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cNOMBRE_ENTIDAD).HasMaxLength(500);
        });

        modelBuilder.Entity<Cat_INEGI_Localidades>(entity =>
        {
            entity.HasKey(e => new { e.iCveCat_INEGI_Localidades, e.cMUN_KEY, e.cLOC_KEY }).HasName("PK_CatINEGILocalidades");

            entity.Property(e => e.iCveCat_INEGI_Localidades)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cMUN_KEY)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cLOC_KEY)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCVEGEO).HasMaxLength(500);
            entity.Property(e => e.cLOCALIDAD).HasMaxLength(500);
        });

        modelBuilder.Entity<Cat_INEGI_Municipios>(entity =>
        {
            entity.HasKey(e => new { e.iCveCat_INEGI_Municipios, e.cMUN_KEY }).HasName("PK_CatINEGIMunicipios");

            entity.HasIndex(e => new { e.iCveCat_INEGI_Municipios, e.cMUN_KEY }, "IX_INEGI_Municipios_Keys");

            entity.Property(e => e.iCveCat_INEGI_Municipios)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cMUN_KEY)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCVEGEO).HasMaxLength(500);
            entity.Property(e => e.cMUNICIPIO).HasMaxLength(500);
        });

        modelBuilder.Entity<MIG_CatHerramienta>(entity =>
        {
            entity.HasKey(e => e.iCveHerramienta).HasName("PK_MIG_CatHerramienta_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescHerramienta)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<MIG_CatPagina>(entity =>
        {
            entity.HasKey(e => e.iCvePagina).HasName("PK_MIG_CatPagina_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cRuta)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTextoMenu).HasMaxLength(200);
        });


        modelBuilder.Entity<MIG_CatRol>(entity =>
        {
            entity.HasKey(e => e.iCveRol).HasName("PK_MIG_CatRol_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescRol)
                .HasMaxLength(200)
                .IsUnicode(false);
        });


        modelBuilder.Entity<MIG_EstatusPage>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.dFechaAplicacion).HasColumnType("datetime");
            entity.Property(e => e.iCveRegistro).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<MIG_RolOperacion>(entity =>
        {
            entity.HasKey(e => e.iCveRolOperacion).HasName("PK_RolOperacion");

            entity.Property(e => e.iCveRolOperacion).ValueGeneratedNever();
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCvePaginaNavigation).WithMany()
                .HasForeignKey(d => d.iCvePagina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolOperacion_CatPagina");

            entity.HasOne(d => d.iCveRolNavigation).WithMany()
                .HasForeignKey(d => d.iCveRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolOperacion_CatRol");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_RolOperacion_UsuarioRegistro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_RolOperacion_UsuarioActualizacion");
        });

        modelBuilder.Entity<MIG_Usuarios>(entity =>
        {
            entity.HasKey(e => e.iCveUsuario).HasName("PK_MIG_Usuarios_NEW");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cCodigo2FA)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cEmail)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombrePersona).HasMaxLength(200);
            entity.Property(e => e.cPassword)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPasswordHash)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.cPasswordSalt)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.cUsuario)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dBloqueoHasta).HasColumnType("datetime");
            entity.Property(e => e.dFechaExpiracion2FA).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<MIG_UsuariosAcceso>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.dFechaUltimoAcceso).HasColumnType("datetime");
            entity.Property(e => e.iCveRegistro).ValueGeneratedOnAdd();
        });


        modelBuilder.Entity<MPS_Calendarizacion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.iCveRegistro).ValueGeneratedOnAdd();
            entity.Property(e => e.dFechaCalendario).HasColumnType("datetime");

            entity.HasOne(d => d.iCveRegistroNavigation).WithOne(p => p.MPS_Calendarizacion)
                .HasForeignKey<MPS_Calendarizacion>(d => d.iCveRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_Calendarizacion_VisitaGuarderia");
        });

        modelBuilder.Entity<MPS_CatEstatusVisita>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusVisita).HasName("PK_MPS_CatEstatus");

            entity.Property(e => e.iCveEstatusVisita).ValueGeneratedNever();
            entity.Property(e => e.cDescEstatusVisita)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<MPS_CatPregunta>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroPregunta).HasName("PK_MPS_catPregunta_1");

            entity.Property(e => e.cNota1)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cNota2)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cPregunta)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cPreguntaCorta)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.iNumeral)
                .HasMaxLength(3)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.iCveSeccionNavigation).WithMany(p => p.MPS_CatPregunta)
                .HasForeignKey(d => d.iCveSeccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_CatPregunta_MPS_CatSeccion");
        });

        modelBuilder.Entity<MPS_CatPreguntaActivas>(entity =>
        {
            entity.HasKey(e => e.iCvePreguntaActiva).HasName("PK_MPS_CatPreguntaActivas_1");

            entity.HasOne(d => d.iCveCuestionarioNavigation).WithMany(p => p.MPS_CatPreguntaActivas)
                .HasForeignKey(d => d.iCveCuestionario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_CatPreguntaActivas_MPS_Cuestionario");

            entity.HasOne(d => d.iCveRegistroPreguntaNavigation).WithMany(p => p.MPS_CatPreguntaActivas)
                .HasForeignKey(d => d.iCveRegistroPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_CatPreguntaActivas_MPS_CatPregunta");
        });

        modelBuilder.Entity<MPS_CatSeccion>(entity =>
        {
            entity.HasKey(e => e.iCveSeccion).HasName("PK_MPS_catSecciones");

            entity.Property(e => e.iCveSeccion).ValueGeneratedNever();
            entity.Property(e => e.cSeccionNumeral)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cSeccionTitulo)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<MPS_CatTipoRespuesta>(entity =>
        {
            entity.HasKey(e => e.iCveCatTipoRespuesta);

            entity.Property(e => e.iCveCatTipoRespuesta).ValueGeneratedNever();
            entity.Property(e => e.cDescTipoRespuesta)
                .HasMaxLength(500)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<MPS_CatTipoRespuestaActivas>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_MPS_CatTipoRespuestaActivas_1");

            entity.HasOne(d => d.iCveCuestionarioNavigation).WithMany(p => p.MPS_CatTipoRespuestaActivas)
                .HasForeignKey(d => d.iCveCuestionario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_CatTipoRespuestaActivas_MPS_Cuestionario");

            entity.HasOne(d => d.iCveRegistroPreguntaNavigation).WithMany(p => p.MPS_CatTipoRespuestaActivas)
                .HasForeignKey(d => d.iCveRegistroPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_CatTipoRespuestaActivas_MPS_CatPregunta");

            entity.HasOne(d => d.iCveTipoRespuestaNavigation).WithMany(p => p.MPS_CatTipoRespuestaActivas)
                .HasForeignKey(d => d.iCveTipoRespuesta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_CatTipoRespuestaActivas_MPS_CatTipoRespuesta");
        });

        modelBuilder.Entity<MPS_Cuestionario>(entity =>
        {
            entity.HasKey(e => e.iCveCuestionario);

            entity.Property(e => e.dFechaFin).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicia).HasColumnType("datetime");
        });

        modelBuilder.Entity<MPS_EstatusCalendarizacion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.iCveRegistro).ValueGeneratedOnAdd();

            entity.HasOne(d => d.iCveRegistroNavigation).WithOne(p => p.MPS_EstatusCalendarizacion)
                .HasForeignKey<MPS_EstatusCalendarizacion>(d => d.iCveRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_EstatusCalendarizacion_VisitaGuarderia");
        });

        modelBuilder.Entity<MPS_Respuestas>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroRespuesta).HasName("PK_MPS_Respuestas_1");

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCuestionarioNavigation).WithMany(p => p.MPS_Respuestas)
                .HasForeignKey(d => d.iCveCuestionario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_Respuestas_MPS_Cuestionario");

            entity.HasOne(d => d.iCveRegistroPreguntaNavigation).WithMany(p => p.MPS_Respuestas)
                .HasForeignKey(d => d.iCveRegistroPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_Respuestas_MPS_CatPregunta");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_Respuestas_Unidades");

            entity.HasOne(d => d.iCveVisitaNavigation).WithMany(p => p.MPS_Respuestas)
                .HasForeignKey(d => d.iCveVisita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_Respuestas_MPS_VisitaGuarderia");
        });

        modelBuilder.Entity<MPS_TipoRespuesta>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDescRespuesta)
                .HasMaxLength(500)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.iCveCatTipoRespuestaNavigation).WithMany(p => p.MPS_TipoRespuesta)
                .HasForeignKey(d => d.iCveCatTipoRespuesta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_TipoRespuesta_MPS_CatTipoRespuesta");
        });

        modelBuilder.Entity<MPS_VisitaGuarderia>(entity =>
        {
            entity.HasKey(e => e.iCveVisita);

            entity.HasIndex(e => new { e.iAnio, e.iCveEstatusVisita }, "IX_MPS_VisitaGuarderia_Anio_Estatus");

            entity.Property(e => e.dFechaProgramacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRealizada).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusVisitaNavigation).WithMany(p => p.MPS_VisitaGuarderia)
                .HasForeignKey(d => d.iCveEstatusVisita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitaGuarderia_MPS_CatEstatus");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitaGuarderia_Unidades");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitaGuarderia_Usuario");
        });

        modelBuilder.Entity<MPS_VisitaHistorial>(entity =>
        {
            entity.HasKey(e => e.iCveHistorial);

            entity.Property(e => e.cMotivo)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cTipoMovimiento)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaCambio).HasColumnType("datetime");
            entity.Property(e => e.dFechaCancelacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaReprogramacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusVisitaAnteriorNavigation).WithMany(p => p.MPS_VisitaHistorialiCveEstatusVisitaAnteriorNavigation)
                .HasForeignKey(d => d.iCveEstatusVisitaAnterior)
                .HasConstraintName("FK_MPS_VisitaHistorial_EstatusAnterior");

            entity.HasOne(d => d.iCveEstatusVisitaNuevoNavigation).WithMany(p => p.MPS_VisitaHistorialiCveEstatusVisitaNuevoNavigation)
                .HasForeignKey(d => d.iCveEstatusVisitaNuevo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitaHistorial_EstatusNuevo");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitaHistorial_Usuario");

            entity.HasOne(d => d.iCveVisitaNavigation).WithMany(p => p.MPS_VisitaHistorial)
                .HasForeignKey(d => d.iCveVisita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitaHistorial_Visita");
        });

        modelBuilder.Entity<MPS_VisitasCancelaciones>(entity =>
        {
            entity.HasKey(e => e.iCveCancelacion);

            entity.Property(e => e.cMotivo)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaProgramacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveVisitaNavigation).WithMany(p => p.MPS_VisitasCancelaciones)
                .HasForeignKey(d => d.iCveVisita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitasCancelaciones_MPS_VisitaGuarderia");
        });

        modelBuilder.Entity<MPS_VisitasReprogramaciones>(entity =>
        {
            entity.HasKey(e => e.iCveReprogramacion).HasName("PK_MPS_AsignacionGuarderias");

            entity.Property(e => e.cMotivo)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaReprogramacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveVisitaNavigation).WithMany(p => p.MPS_VisitasReprogramaciones)
                .HasForeignKey(d => d.iCveVisita)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MPS_VisitasReprogramaciones_MPS_VisitaGuarderia");
        });

        modelBuilder.Entity<Migracion_Columna>(entity =>
        {
            entity.HasKey(e => e.iCveColumna).HasName("PK__Migracio__C4B741805CFE98B0");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cColumnaDestino)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cColumnaOrigen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cExpresion).IsUnicode(false);
            entity.Property(e => e.cTipoTransformacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("('DIRECT')");
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveTablaNavigation).WithMany(p => p.Migracion_Columna)
                .HasForeignKey(d => d.iCveTabla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Migracion__iCveT__03275C9C");
        });

        modelBuilder.Entity<Migracion_Sistema>(entity =>
        {
            entity.HasKey(e => e.iCveSistema).HasName("PK__Migracio__CA0FE4BE9B5FDD06");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cBaseOrigen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cServidorOrigen)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cSistema)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Migracion_Tabla>(entity =>
        {
            entity.HasKey(e => e.iCveTabla).HasName("PK__Migracio__6B3977431DFC67BF");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cColumnaPK)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cCondicion).IsUnicode(false);
            entity.Property(e => e.cPostMigracion).IsUnicode(false);
            entity.Property(e => e.cPreMigracion).IsUnicode(false);
            entity.Property(e => e.cTablaDestino)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cTablaOrigen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveSistemaNavigation).WithMany(p => p.Migracion_Tabla)
                .HasForeignKey(d => d.iCveSistema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Migracion__iCveS__7E62A77F");
        });

        modelBuilder.Entity<NinosUnidades>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => e.iCveRegistroPersona, "IX_NinosUnidades_iCveRegistroPersona");

            entity.Property(e => e.iCveRegistro).ValueGeneratedNever();
            entity.Property(e => e.cDiagnosticoIngreso)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaIngreso).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCatEstatusNinoNavigation).WithMany()
                .HasForeignKey(d => d.iCveCatEstatusNino)
                .HasConstraintName("FK_NinosUnidades_CatEstatusNino");

            entity.HasOne(d => d.iCveRegistroPersonaNavigation).WithMany()
                .HasForeignKey(d => d.iCveRegistroPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NinosUnidades_Persona");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NinosUnidades_Unidades");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroPersona).HasName("PK_Persona_NEW");

            entity.HasIndex(e => e.cCURP, "IX_Persona_CURP");

            entity.HasIndex(e => e.cCURP, "IX_Persona_cCURP");

            entity.HasIndex(e => e.cCURP, "IX_Persona_cCURP2");

            entity.HasIndex(e => e.cPrimerApellido, "IX_Persona_cPrimerApellido");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });


        modelBuilder.Entity<PersonalUnidades>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.iCveRegistro).ValueGeneratedNever();
            entity.Property(e => e.iCveCatPuesto).HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCatEstatusPersonalNavigation).WithMany()
                .HasForeignKey(d => d.iCveCatEstatusPersonal)
                .HasConstraintName("FK_PersonalUnidades_CatEstatusPersonal");

            entity.HasOne(d => d.iCveCatPuestoNavigation).WithMany(p => p.PersonalUnidades)
                .HasForeignKey(d => d.iCveCatPuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PersonalUnidades_CatPuesto");

            entity.HasOne(d => d.iCveRegistroPersonaNavigation).WithMany()
                .HasForeignKey(d => d.iCveRegistroPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PersonalUnidades_Persona");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PersonalUnidades_Unidades");
        });

        modelBuilder.Entity<RAU_AlarmasGuard>(entity =>
        {
            entity.HasKey(e => e.iCveAlarma);

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .HasConstraintName("FK_RAU_AlarmasGuard_Unidades");
        });

        modelBuilder.Entity<RAU_AlarmasOOAD>(entity =>
        {
            entity.HasKey(e => e.iCveAlarma);

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.cCveDelegacionNavigation).WithMany()
                .HasForeignKey(d => d.cCveDelegacion)
                .HasConstraintName("FK_RAU_AlarmasOOAD_CatDelegaciones");
        });

        modelBuilder.Entity<RAU_CatActividad>(entity =>
        {
            entity.HasKey(e => e.iCveActividad);

            entity.Property(e => e.iCveActividad).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatAgente>(entity =>
        {
            entity.HasKey(e => e.iCveAgente);

            entity.Property(e => e.iCveAgente).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatAgresor>(entity =>
        {
            entity.HasKey(e => e.iCveAgresor);

            entity.Property(e => e.iCveAgresor).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatCalificaciones>(entity =>
        {
            entity.HasKey(e => e.iCveCalificacion).HasName("PK_RAU_Cat_Calificaciones");

            entity.Property(e => e.iCveCalificacion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveClasificacionAtencionNavigation).WithMany(p => p.RAU_CatCalificaciones)
                .HasForeignKey(d => d.iCveClasificacionAtencion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CatCalificaciones_ClasificacionAtencion");
        });

        modelBuilder.Entity<RAU_CatCampos>(entity =>
        {
            entity.HasKey(e => e.iCveCampo);

            entity.Property(e => e.iCveCampo).ValueGeneratedNever();
            entity.Property(e => e.cControl)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescCampo)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.iCveSeccionNavigation).WithMany(p => p.RAU_CatCampos)
                .HasForeignKey(d => d.iCveSeccion)
                .HasConstraintName("FK_RAU_CatCampos_CatSeccion");
        });

        modelBuilder.Entity<RAU_CatClasificacion>(entity =>
        {
            entity.HasKey(e => e.iCveClasificacion);

            entity.Property(e => e.iCveClasificacion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPregunta)
                .HasMaxLength(2000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatClasificacionAtencion>(entity =>
        {
            entity.HasKey(e => e.iCveClasificacionAtencion).HasName("PK_RAU_Cat_ClasificacionAtencion");

            entity.Property(e => e.iCveClasificacionAtencion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatComplicacion>(entity =>
        {
            entity.HasKey(e => e.iCveComplicacion);

            entity.Property(e => e.iCveComplicacion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatConsecuencia>(entity =>
        {
            entity.HasKey(e => e.iCveConsecuencia);

            entity.Property(e => e.iCveConsecuencia).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatEstatus>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus);

            entity.Property(e => e.iCveEstatus).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatEstatusObservacion>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusObservacion);

            entity.Property(e => e.iCveEstatusObservacion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatFormaOcurrio>(entity =>
        {
            entity.HasKey(e => e.iCveFormaOcurrio);

            entity.Property(e => e.iCveFormaOcurrio).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatLugarEvento>(entity =>
        {
            entity.HasKey(e => e.iCveLugarEvento);

            entity.Property(e => e.iCveLugarEvento).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatNivelAtencion>(entity =>
        {
            entity.HasKey(e => e.iCveNivelAtencion);

            entity.Property(e => e.iCveNivelAtencion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatProfesionalSalud>(entity =>
        {
            entity.HasKey(e => e.iCveProfesionalSalud);

            entity.Property(e => e.iCveProfesionalSalud).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatProfesionalSaludIndico>(entity =>
        {
            entity.HasKey(e => e.iCveProfesionalSaludIndico);

            entity.Property(e => e.iCveProfesionalSaludIndico).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatSeccion>(entity =>
        {
            entity.HasKey(e => e.iCveSeccion);

            entity.Property(e => e.iCveSeccion).ValueGeneratedNever();
            entity.Property(e => e.cDescSeccion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatSectorSalud>(entity =>
        {
            entity.HasKey(e => e.iCveSectorSalud);

            entity.Property(e => e.iCveSectorSalud).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatSignosSintomas>(entity =>
        {
            entity.HasKey(e => e.iCveSignosSintomas);

            entity.Property(e => e.iCveSignosSintomas).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatSitioAnatomico>(entity =>
        {
            entity.HasKey(e => e.iCveSitioAnatomico);

            entity.Property(e => e.iCveSitioAnatomico).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatTipoLesion>(entity =>
        {
            entity.HasKey(e => e.iCveTipoLesion);

            entity.Property(e => e.iCveTipoLesion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_CatTipoObservador>(entity =>
        {
            entity.HasKey(e => e.iCveTipoObservador);

            entity.Property(e => e.iCveTipoObservador).ValueGeneratedNever();
            entity.Property(e => e.cDescCatTipoObservador)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RAU_Notificacion>(entity =>
        {
            entity.HasKey(e => e.iCveRAUNotificacion);

            entity.HasIndex(e => new { e.iCveEstatus, e.dFechaIdentificacion }, "IX_RAU_Notificacion_Estatus_Fecha");

            entity.Property(e => e.cFirma).HasMaxLength(500);
            entity.Property(e => e.cHoraIdentificacion)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.cMotivo5Dias)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.cObservacionAdicional)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.cRelatoCircuntanciado)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.dFechaCancelacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveActividadNavigation).WithMany(p => p.RAU_Notificacion)
                .HasForeignKey(d => d.iCveActividad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Notificacion_CatActividad");

            entity.HasOne(d => d.iCveClasificacionNavigation).WithMany(p => p.RAU_Notificacion)
                .HasForeignKey(d => d.iCveClasificacion)
                .HasConstraintName("FK_RAU_Notificacion_CatClasificacion");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.RAU_Notificacion)
                .HasForeignKey(d => d.iCveEstatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Notificacion_CatEstatus");

            entity.HasOne(d => d.iCveLugarEventoNavigation).WithMany(p => p.RAU_Notificacion)
                .HasForeignKey(d => d.iCveLugarEvento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Notificacion_CatLugarEvento");

            entity.HasOne(d => d.iCveRegistroPersonaNavigation).WithMany()
                .HasForeignKey(d => d.iCveRegistroPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Notificacion_Persona");

            entity.HasOne(d => d.iCveSalaNavigation).WithMany(p => p.RAU_Notificacion)
                .HasForeignKey(d => d.iCveSala)
                .HasConstraintName("FK_RAU_Notificacion_CatSalas");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Notificacion_Unidades");
        });

        modelBuilder.Entity<RAU_Observaciones>(entity =>
        {
            entity.HasKey(e => e.iCveObservacion);

            entity.Property(e => e.cObservacion)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.dFechaObservacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveCampoNavigation).WithMany(p => p.RAU_Observaciones)
                .HasForeignKey(d => d.iCveCampo)
                .HasConstraintName("FK_RAU_Observaciones_CatCampos");

            entity.HasOne(d => d.iCveEstatusObservacionNavigation).WithMany(p => p.RAU_Observaciones)
                .HasForeignKey(d => d.iCveEstatusObservacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Observaciones_CatEstatusObservacion");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_Observaciones)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Observaciones_Notificacion");

            entity.HasOne(d => d.iCveSeccionNavigation).WithMany(p => p.RAU_Observaciones)
                .HasForeignKey(d => d.iCveSeccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Observaciones_CatSeccion");

            entity.HasOne(d => d.iCveTipoObservadorNavigation).WithMany(p => p.RAU_Observaciones)
                .HasForeignKey(d => d.iCveTipoObservador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_Observaciones_CatTipoObservador");
        });

        modelBuilder.Entity<RAU_ReporteAccAgente>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveAgenteNavigation).WithMany(p => p.RAU_ReporteAccAgente)
                .HasForeignKey(d => d.iCveAgente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccAgente_CatAgente");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAccAgente)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccAgente_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteAccComoOcurrio>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveFormaOcurrioNavigation).WithMany(p => p.RAU_ReporteAccComoOcurrio)
                .HasForeignKey(d => d.iCveFormaOcurrio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccComoOcurrio_CatFormaOcurrio");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAccComoOcurrio)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccComoOcurrio_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteAccConsecuencia>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveConsecuenciaNavigation).WithMany(p => p.RAU_ReporteAccConsecuencia)
                .HasForeignKey(d => d.iCveConsecuencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccConsecuencia_CatConsecuencia");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAccConsecuencia)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccConsecuencia_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteAccSitAnatLes>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAccSitAnatLes)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccSitAnatLes_Notificacion");

            entity.HasOne(d => d.iCveSitioAnatomicoNavigation).WithMany(p => p.RAU_ReporteAccSitAnatLes)
                .HasForeignKey(d => d.iCveSitioAnatomico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAccSitAnatLes_CatSitioAnatomico");
        });

        modelBuilder.Entity<RAU_ReporteAtnMedica>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cCuidadosAcciones)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.cDiagnosticoUrgencias)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.cHoraAtencionUrgencias)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cRevisionEspecialistaDetalle)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaAtencionUrgencias).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAtnMedica)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedica_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteAtnMedicaIndicaciones>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalle).HasMaxLength(1300);
            entity.Property(e => e.dFechaHospitalEgreso).HasColumnType("datetime");
            entity.Property(e => e.dFechaHospitalIngreso).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaSuspensionInicio).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProfesionalSaludIndicoNavigation).WithMany(p => p.RAU_ReporteAtnMedicaIndicaciones)
                .HasForeignKey(d => d.iCveProfesionalSaludIndico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaIndicaciones_CatProfSaludIndico");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAtnMedicaIndicaciones)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaIndicaciones_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteAtnMedicaProfSalud>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleEspecialistaOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProfesionalSaludNavigation).WithMany(p => p.RAU_ReporteAtnMedicaProfSalud)
                .HasForeignKey(d => d.iCveProfesionalSalud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaProfSalud_CatProfSalud");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAtnMedicaProfSalud)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaProfSalud_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteAtnMedicaSecSalud>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleNivelAtencion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveNivelAtencionNavigation).WithMany(p => p.RAU_ReporteAtnMedicaSecSalud)
                .HasForeignKey(d => d.iCveNivelAtencion)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaSecSalud_CatNivelAtencion");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteAtnMedicaSecSalud)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaSecSalud_Notificacion");

            entity.HasOne(d => d.iCveSectorSaludNavigation).WithMany(p => p.RAU_ReporteAtnMedicaSecSalud)
                .HasForeignKey(d => d.iCveSectorSalud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteAtnMedicaSecSalud_CatSectorSalud");
        });

        modelBuilder.Entity<RAU_ReporteCierre>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cMotivoNoReincorporacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaCierre).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaReincorporacionGuarderia).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteCierre)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteCierre_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteCierreComplicacion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDenunciaDependencia)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDenunciaPersona)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDictamenCausaFallecimiento)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDictamenDenuncia)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cFolioMO)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaDefuncion).HasColumnType("datetime");
            entity.Property(e => e.dFechaDenuncia).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveComplicacionNavigation).WithMany(p => p.RAU_ReporteCierreComplicacion)
                .HasForeignKey(d => d.iCveComplicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteCierreComplicacion_CatComplicacion");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteCierreComplicacion)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteCierreComplicacion_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteSeguimientos>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleEspecialistaOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDiagnostico)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaSeguimiento).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProfesionalSaludNavigation).WithMany(p => p.RAU_ReporteSeguimientos)
                .HasForeignKey(d => d.iCveProfesionalSalud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSeguimientos_CatProfSalud");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteSeguimientos)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSeguimientos_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteSignosSintomas>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteSignosSintomas)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSignosSintomas_Notificacion");

            entity.HasOne(d => d.iCveSignosSintomasNavigation).WithMany(p => p.RAU_ReporteSignosSintomas)
                .HasForeignKey(d => d.iCveSignosSintomas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSignosSintomas_CatSignosSintomas");
        });

        modelBuilder.Entity<RAU_ReporteSospMaltrato>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cSospMaltratoDescripcionClinica)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteSospMaltrato)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltrato_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteSospMaltratoAgresor>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveAgresorNavigation).WithMany(p => p.RAU_ReporteSospMaltratoAgresor)
                .HasForeignKey(d => d.iCveAgresor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltratoAgresor_CatAgresor");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteSospMaltratoAgresor)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltratoAgresor_Notificacion");
        });

        modelBuilder.Entity<RAU_ReporteSospMaltratoSitAnatLes>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteSospMaltratoSitAnatLes)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltratoSitAnatLes_Notificacion");

            entity.HasOne(d => d.iCveSitioAnatomicoNavigation).WithMany(p => p.RAU_ReporteSospMaltratoSitAnatLes)
                .HasForeignKey(d => d.iCveSitioAnatomico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltratoSitAnatLes_CatSitioAnatomico");
        });

        modelBuilder.Entity<RAU_ReporteSospMaltratoTipoLesion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDetalleOtro)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveRAUNotificacionNavigation).WithMany(p => p.RAU_ReporteSospMaltratoTipoLesion)
                .HasForeignKey(d => d.iCveRAUNotificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltratoTipoLesion_Notificacion");

            entity.HasOne(d => d.iCveTipoLesionNavigation).WithMany(p => p.RAU_ReporteSospMaltratoTipoLesion)
                .HasForeignKey(d => d.iCveTipoLesion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAU_ReporteSospMaltratoTipoLesion_CatTipoLesion");
        });

        modelBuilder.Entity<RUN_CapacidadxSala>(entity =>
        {
            entity.HasKey(e => new { e.iCveUnica, e.cCveDelegacion, e.cCveLocalidad, e.cCveEsquema, e.cCveNumeroUnidad, e.cCveTurno, e.iCveSala });

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveTurno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveSalaNavigation).WithMany(p => p.RUN_CapacidadxSala)
                .HasForeignKey(d => d.iCveSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RUN_CapacidadxSala_CatSalas");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RUN_CapacidadxSala_Unidades");
        });

        modelBuilder.Entity<RUN_MigraCapacidad>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<SIMS_AlarmasGuard>(entity =>
        {
            entity.HasKey(e => e.iCveAlarma);

            entity.Property(e => e.iCveAlarma).ValueGeneratedNever();

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .HasConstraintName("FK_SIMS_AlarmasGuard_Unidades");
        });

        modelBuilder.Entity<SIMS_AlarmasOOAD>(entity =>
        {
            entity.HasKey(e => e.iCveAlarma);

            entity.Property(e => e.iCveAlarma).ValueGeneratedNever();
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.cCveDelegacionNavigation).WithMany()
                .HasForeignKey(d => d.cCveDelegacion)
                .HasConstraintName("FK_SIMS_AlarmasOOAD_CatDelegaciones");
        });

        modelBuilder.Entity<SIMS_CatBrigadas>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatBrigadas);

            entity.Property(e => e.iCveSIMS_CatBrigadas).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatCalificacionEvaluacionGeneral>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CalificacionEvaluacionGeneral).HasName("PK_SIMS_CatCalifEvalGral");

            entity.Property(e => e.iCveSIMS_CalificacionEvaluacionGeneral).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(10)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatEquipoUtilizado>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatEquipoUtlizado);

            entity.Property(e => e.iCveSIMS_CatEquipoUtlizado).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatEvaluacionGeneral>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatEvaluacionGeneral);

            entity.Property(e => e.iCveSIMS_CatEvaluacionGeneral).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(500)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatHipotesisPlanteada>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatHipotesisPlanteada);

            entity.Property(e => e.iCveSIMS_CatHipotesisPlanteada).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatInstitucionApoyo>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatInstitucionApoyo);

            entity.Property(e => e.iCveSIMS_CatInstitucionApoyo).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatMotivoSinSimulacro>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatMotivoSinSimulacro);

            entity.Property(e => e.iCveSIMS_CatMotivoSinSimulacro).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatParticipantesAutoridades>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatParticipantesAutoridades);

            entity.Property(e => e.iCveSIMS_CatParticipantesAutoridades).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatPersonalEvacuado>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatPersonalEvacuado);

            entity.Property(e => e.iCveSIMS_CatPersonalEvacuado).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatSIAlertamiento>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatSIAlertamiento);

            entity.Property(e => e.iCveSIMS_CatSIAlertamiento).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatSimulacroGabinete>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatSimulacroGabinete);

            entity.Property(e => e.iCveSIMS_CatSimulacroGabinete).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_CatTipoEvacuacion>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatTipoEvacuacion);

            entity.Property(e => e.iCveSIMS_CatTipoEvacuacion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cDescrpcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("date");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("date");
        });

        modelBuilder.Entity<SIMS_CatTipoParticipacion>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_CatTipoParticipacion);

            entity.Property(e => e.iCveSIMS_CatTipoParticipacion).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIMS_DatosSimulacro>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_DatoSimilacro);

            entity.Property(e => e.iCveSIMS_DatoSimilacro).ValueGeneratedNever();
            entity.Property(e => e.cOtroMotivoSinSimulacro)
                .HasMaxLength(400)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaReprogramacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveSIMS_CatMotivoSinSimulacroNavigation).WithMany(p => p.SIMS_DatosSimulacro)
                .HasForeignKey(d => d.iCveSIMS_CatMotivoSinSimulacro)
                .HasConstraintName("FK_SIMS_DatosSimulacro_CatMotivoSinSimulacro");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_DatosSimulacro)
                .HasForeignKey(d => d.iCveSIMS_General)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIMS_DatosSimulacro_General");
        });

        modelBuilder.Entity<SIMS_DatosSimulacroGabinete>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_DatosSimulacroGabinete);

            entity.Property(e => e.iCveSIMS_DatosSimulacroGabinete).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatSimulacroGabineteNavigation).WithMany(p => p.SIMS_DatosSimulacroGabinete)
                .HasForeignKey(d => d.iCveSIMS_CatSimulacroGabinete)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIMS_DatosSimulacroGabinete_CatSimulacroGabinete");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_DatosSimulacroGabinete)
                .HasForeignKey(d => d.iCveSIMS_General)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIMS_DatosSimulacroGabinete_General");
        });

        modelBuilder.Entity<SIMS_Ejecucion>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_Ejecucion);

            entity.Property(e => e.iCveSIMS_Ejecucion).ValueGeneratedNever();
            entity.Property(e => e.cBrigadaEspecial).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cDuracionTotal)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cHoraInicio)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cHoraTermino)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cObservacionGeneral).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cOtraHipotesisPlanteada).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cOtraInstitucionApoyo).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cOtroEquipoUtilizado).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cOtroSIAlertamiento).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cTiempoEvacuacion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveSIMS_CatHipotesisPlanteadaNavigation).WithMany(p => p.SIMS_Ejecucion)
                .HasForeignKey(d => d.iCveSIMS_CatHipotesisPlanteada)
                .HasConstraintName("FK_SIMS_Ejecucion_CatHipotesisPlanteada");

            entity.HasOne(d => d.iCveSIMS_CatTipoEvacuacionNavigation).WithMany(p => p.SIMS_Ejecucion)
                .HasForeignKey(d => d.iCveSIMS_CatTipoEvacuacion)
                .HasConstraintName("FK_SIMS_Ejecucion_CatTipoEvacuacion");

            entity.HasOne(d => d.iCveSIMS_CatTipoParticipacionNavigation).WithMany(p => p.SIMS_Ejecucion)
                .HasForeignKey(d => d.iCveSIMS_CatTipoParticipacion)
                .HasConstraintName("FK_SIMS_Ejecucion_CatTipoParticipacion");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_Ejecucion)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_Ejecucion_General");
        });

        modelBuilder.Entity<SIMS_EjecucionBrigadasParticiparon>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionBrigadasParticiparon).HasName("PK_SIMS_EjecBrigadasParticiparon");

            entity.Property(e => e.iCveSIMS_EjecucionBrigadasParticiparon).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatBrigadasNavigation).WithMany(p => p.SIMS_EjecucionBrigadasParticiparon)
                .HasForeignKey(d => d.iCveSIMS_CatBrigadas)
                .HasConstraintName("FK_SIMS_EjecBrigadas_CatBrigadas");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionBrigadasParticiparon)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecBrigadas_General");
        });

        modelBuilder.Entity<SIMS_EjecucionEquipoInstalado_Senalizado>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionEquipoInstalado_Senalizado).HasName("PK_SIMS_EjecEquipoInstSenalizado");

            entity.Property(e => e.iCveSIMS_EjecucionEquipoInstalado_Senalizado).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatEquipoUtlizadoNavigation).WithMany(p => p.SIMS_EjecucionEquipoInstalado_Senalizado)
                .HasForeignKey(d => d.iCveSIMS_CatEquipoUtlizado)
                .HasConstraintName("FK_SIMS_EjecEquipoInstSen_CatEquipoUtilizado");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionEquipoInstalado_Senalizado)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecEquipoInstSen_General");
        });

        modelBuilder.Entity<SIMS_EjecucionEquipoUsado>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionEquipoUsado).HasName("PK_SIMS_EjecEquipoUsado");

            entity.Property(e => e.iCveSIMS_EjecucionEquipoUsado).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatEquipoUtlizadoNavigation).WithMany(p => p.SIMS_EjecucionEquipoUsado)
                .HasForeignKey(d => d.iCveSIMS_CatEquipoUtlizado)
                .HasConstraintName("FK_SIMS_EjecEquipoUsado_CatEquipoUtilizado");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionEquipoUsado)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecEquipoUsado_General");
        });

        modelBuilder.Entity<SIMS_EjecucionInstitucionApoyo>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionInstitucionApoyo).HasName("PK_SIMS_EjecInstitucionApoyo");

            entity.Property(e => e.iCveSIMS_EjecucionInstitucionApoyo).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatInstitucionApoyoNavigation).WithMany(p => p.SIMS_EjecucionInstitucionApoyo)
                .HasForeignKey(d => d.iCveSIMS_CatInstitucionApoyo)
                .HasConstraintName("FK_SIMS_EjecInstitucionApoyo_CatInstitucionApoyo");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionInstitucionApoyo)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecInstitucionApoyo_General");
        });

        modelBuilder.Entity<SIMS_EjecucionParticipantesAutoridades>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionParticipantesAutoridades).HasName("PK_SIMS_EjecPartAutoridades");

            entity.Property(e => e.iCveSIMS_EjecucionParticipantesAutoridades).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatParticipantesAutoridadesNavigation).WithMany(p => p.SIMS_EjecucionParticipantesAutoridades)
                .HasForeignKey(d => d.iCveSIMS_CatParticipantesAutoridades)
                .HasConstraintName("FK_SIMS_EjecPartAutoridades_CatParticipantesAutoridades");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionParticipantesAutoridades)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecPartAutoridades_General");
        });

        modelBuilder.Entity<SIMS_EjecucionPersonalEvacuado>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionPersonalEvacuado).HasName("PK_SIMS_EjecPersonalEvacuado");

            entity.Property(e => e.iCveSIMS_EjecucionPersonalEvacuado).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatPersonalEvacuadoNavigation).WithMany(p => p.SIMS_EjecucionPersonalEvacuado)
                .HasForeignKey(d => d.iCveSIMS_CatPersonalEvacuado)
                .HasConstraintName("FK_SIMS_EjecPersonalEvacuado_CatPersonalEvacuado");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionPersonalEvacuado)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecPersonalEvacuado_General");
        });

        modelBuilder.Entity<SIMS_EjecucionSIAlertamiento>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EjecucionSIAlertamiento).HasName("PK_SIMS_EjecSIAlertamiento");

            entity.Property(e => e.iCveSIMS_EjecucionSIAlertamiento).ValueGeneratedNever();

            entity.HasOne(d => d.iCveSIMS_CatSIAlertamientoNavigation).WithMany(p => p.SIMS_EjecucionSIAlertamiento)
                .HasForeignKey(d => d.iCveSIMS_CatSIAlertamiento)
                .HasConstraintName("FK_SIMS_EjecSIAlertamiento_CatSIAlertamiento");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EjecucionSIAlertamiento)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EjecSIAlertamiento_General");
        });

        modelBuilder.Entity<SIMS_EvaluacionGeneral>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_EvaluacionGeneral);

            entity.Property(e => e.iCveSIMS_EvaluacionGeneral).ValueGeneratedOnAdd();

            entity.HasOne(d => d.iCveSIMS_CatCalificacionEvaluacionGeneralNavigation).WithMany(p => p.SIMS_EvaluacionGeneral)
                .HasForeignKey(d => d.iCveSIMS_CatCalificacionEvaluacionGeneral)
                .HasConstraintName("FK_SIMS_EvaluacionGeneral_CatCalificacion");

            entity.HasOne(d => d.iCveSIMS_CatEvaluacionGeneralNavigation).WithMany(p => p.SIMS_EvaluacionGeneral)
                .HasForeignKey(d => d.iCveSIMS_CatEvaluacionGeneral)
                .HasConstraintName("FK_SIMS_EvaluacionGeneral_CatEvaluacion");

            entity.HasOne(d => d.iCveSIMS_GeneralNavigation).WithMany(p => p.SIMS_EvaluacionGeneral)
                .HasForeignKey(d => d.iCveSIMS_General)
                .HasConstraintName("FK_SIMS_EvaluacionGeneral_General");
        });

        modelBuilder.Entity<SIMS_General>(entity =>
        {
            entity.HasKey(e => e.iCveSIMS_General);

            entity.HasIndex(e => e.iCveUnica, "IX_SIMS_General_iCveUnica");

            entity.Property(e => e.iCveSIMS_General).ValueGeneratedNever();
            entity.Property(e => e.cOtrosParticipantesAutoridades)
                .HasMaxLength(200)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaSimulacro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .HasConstraintName("FK_SIMS_General_Unidades");
        });

        modelBuilder.Entity<SIRE_CatEstatusFirma>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus);

            entity.Property(e => e.iCveEstatus).ValueGeneratedNever();
            entity.Property(e => e.cDescEstatusFirma)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SIRE_CatEstatusGeneral>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus);

            entity.Property(e => e.iCveEstatus).ValueGeneratedNever();
            entity.Property(e => e.cDescEstatusGeneral)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SIRE_CatEstatusRegistro>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus);

            entity.Property(e => e.iCveEstatus).ValueGeneratedNever();
            entity.Property(e => e.cDescLocal)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SIRE_CatPeriodosProgramacion>(entity =>
        {
            entity.HasKey(e => e.iCveCatPeriodosProgramacion);

            entity.Property(e => e.iCveCatPeriodosProgramacion).ValueGeneratedNever();
            entity.Property(e => e.dFechaExtension).HasColumnType("datetime");
            entity.Property(e => e.dFechaFin).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicio).HasColumnType("datetime");
        });

        modelBuilder.Entity<SIRE_CatTipoObservador>(entity =>
        {
            entity.HasKey(e => e.iCveCatTipoObservador);

            entity.Property(e => e.iCveCatTipoObservador).ValueGeneratedNever();
            entity.Property(e => e.cDescCatTipoObservador)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SIRE_CatTipoRegistroRiesgo>(entity =>
        {
            entity.HasKey(e => e.iCveTipoRegistroRiesgo);

            entity.Property(e => e.iCveTipoRegistroRiesgo).ValueGeneratedNever();
            entity.Property(e => e.cDescTipoRegistroRiesgo)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SIRE_CatTipoRiesgo>(entity =>
        {
            entity.HasKey(e => e.iCveCatTipoRiesgo);

            entity.Property(e => e.iCveCatTipoRiesgo).ValueGeneratedNever();
            entity.Property(e => e.cDescTipoRiesgo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cImagen)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SIRE_CorreosNotificacion>(entity =>
        {
            entity.HasKey(e => e.iCveCorreosNotificacion);

            entity.Property(e => e.cCorreo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.cCveDelegacionNavigation).WithMany()
                .HasForeignKey(d => d.cCveDelegacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_CorreosNotificacion_CatDelegaciones");
        });

        modelBuilder.Entity<SIRE_Observaciones>(entity =>
        {
            entity.HasKey(e => e.iCveObservaciones);

            entity.Property(e => e.iCveObservaciones).ValueGeneratedNever();
            entity.Property(e => e.cObservacion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveTipoObservadorNavigation).WithMany(p => p.SIRE_Observaciones)
                .HasForeignKey(d => d.iCveTipoObservador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_Observaciones_CatTipoObservador");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_Observaciones_Unidades");
        });

        modelBuilder.Entity<SIRE_Registro>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.cDescLocal)
                .HasMaxLength(5000)
                .IsUnicode(false);
            entity.Property(e => e.cLatitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cLongitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCatTipoRiesgoNavigation).WithMany(p => p.SIRE_Registro)
                .HasForeignKey(d => d.iCveCatTipoRiesgo)
                .HasConstraintName("FK_SIRE_Registro_CatTipoRiesgo");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.SIRE_Registro)
                .HasForeignKey(d => d.iCveEstatus)
                .HasConstraintName("FK_SIRE_Registro_CatEstatusRegistro");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .HasConstraintName("FK_SIRE_Registro_Unidades");
        });

        modelBuilder.Entity<SIRE_RegistroEliminado>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.iCveRegistro).ValueGeneratedNever();
            entity.Property(e => e.SolicitadoPor)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescLocal)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cLatitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cLongitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.dFechaEliminacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCatTipoRiesgoNavigation).WithMany(p => p.SIRE_RegistroEliminado)
                .HasForeignKey(d => d.iCveCatTipoRiesgo)
                .HasConstraintName("FK_SIRE_RegistroEliminado_CatTipoRiesgo");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.SIRE_RegistroEliminado)
                .HasForeignKey(d => d.iCveEstatus)
                .HasConstraintName("FK_SIRE_RegistroEliminado_CatEstatusRegistro");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .HasConstraintName("FK_SIRE_RegistroEliminado_Unidades");
        });

        modelBuilder.Entity<SIRE_RegistroFirma>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroFirma);

            entity.Property(e => e.cDescLocal)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaFirma).HasColumnType("datetime");
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.SIRE_RegistroFirma)
                .HasForeignKey(d => d.iCveEstatus)
                .HasConstraintName("FK_SIRE_RegistroFirma_CatEstatusRegistro");

            entity.HasOne(d => d.iCveEstatusFirmaNavigation).WithMany(p => p.SIRE_RegistroFirma)
                .HasForeignKey(d => d.iCveEstatusFirma)
                .HasConstraintName("FK_SIRE_RegistroFirma_CatEstatusFirma");

            entity.HasOne(d => d.iCvePeriodoNavigation).WithMany(p => p.SIRE_RegistroFirma)
                .HasForeignKey(d => d.iCvePeriodo)
                .HasConstraintName("FK_SIRE_RegistroFirma_CatPeriodos");

            entity.HasOne(d => d.iCvePersonaFirmaNavigation).WithMany()
                .HasForeignKey(d => d.iCvePersonaFirma)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegistroFirma_Persona");

            entity.HasOne(d => d.iCveRegistroNavigation).WithMany(p => p.SIRE_RegistroFirma)
                .HasForeignKey(d => d.iCveRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegistroFirma_SIRE_Registro");

            entity.HasOne(d => d.iCveTipoRegistroRiesgoNavigation).WithMany(p => p.SIRE_RegistroFirma)
                .HasForeignKey(d => d.iCveTipoRegistroRiesgo)
                .HasConstraintName("FK_SIRE_RegistroFirma_CatTipoRegistroRiesgo");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegistroFirma_Unidades");
        });

        modelBuilder.Entity<SIRE_RegistroFirmaEliminados>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroFirma);

            entity.Property(e => e.iCveRegistroFirma).ValueGeneratedNever();
            entity.Property(e => e.SolicitadoPor)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescLocal)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaEliminacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaFirma).HasColumnType("datetime");
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.SIRE_RegistroFirmaEliminados)
                .HasForeignKey(d => d.iCveEstatus)
                .HasConstraintName("FK_SIRE_RegFirmaElim_CatEstatusRegistro");

            entity.HasOne(d => d.iCveEstatusFirmaNavigation).WithMany(p => p.SIRE_RegistroFirmaEliminados)
                .HasForeignKey(d => d.iCveEstatusFirma)
                .HasConstraintName("FK_SIRE_RegFirmaElim_CatEstatusFirma");

            entity.HasOne(d => d.iCvePeriodoNavigation).WithMany(p => p.SIRE_RegistroFirmaEliminados)
                .HasForeignKey(d => d.iCvePeriodo)
                .HasConstraintName("FK_SIRE_RegFirmaElim_CatPeriodos");

            entity.HasOne(d => d.iCveRegistroNavigation).WithMany(p => p.SIRE_RegistroFirmaEliminados)
                .HasForeignKey(d => d.iCveRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegFirmaElim_SIRE_Registro");

            entity.HasOne(d => d.iCveTipoRegistroRiesgoNavigation).WithMany(p => p.SIRE_RegistroFirmaEliminados)
                .HasForeignKey(d => d.iCveTipoRegistroRiesgo)
                .HasConstraintName("FK_SIRE_RegFirmaElim_CatTipoRegistroRiesgo");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegFirmaElim_Unidades");
        });

        modelBuilder.Entity<SIRE_RegistroFirmaOOAD>(entity =>
        {
            entity.HasKey(e => e.iCveRegistroFirmaOOAD);

            entity.Property(e => e.cFirma).HasMaxLength(500);
            entity.Property(e => e.dFechaFirmaOOAD).HasColumnType("datetime");

            entity.HasOne(d => d.iCvePersonaFirmaOOADNavigation).WithMany()
                .HasForeignKey(d => d.iCvePersonaFirmaOOAD)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegistroFirmaOOAD_Persona");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegFirmaOOAD_Unidades");
        });

        modelBuilder.Entity<SIRE_RegistroGeneral>(entity =>
        {
            entity.HasKey(e => e.iCveUnica);

            entity.Property(e => e.iCveUnica).ValueGeneratedNever();
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.SIRE_RegistroGeneral)
                .HasForeignKey(d => d.iCveEstatus)
                .HasConstraintName("FK_SIRE_RegGeneral_CatEstatusRegistro");

            entity.HasOne(d => d.iCveUnicaNavigation).WithOne()
                .HasForeignKey<SIRE_RegistroGeneral>(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIRE_RegGeneral_Unidades");
        });

        modelBuilder.Entity<UnidadDomicilio>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => new { e.iCveUnica, e.bActivo }, "IX_UnidadDomicilio_Activo").HasFilter("([bActivo]=(1))");

            entity.HasIndex(e => e.iCveUnica, "IX_UnidadDomicilio_iCveUnica");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cCalle)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cCodigoPostal)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.cCodigoPostalSEPOMEX)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.cColonia)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cEntreCalle)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cEsquina)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cMunicipio_Demarcacion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNumeroExterior)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cNumeroTelefonico)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.cYCalle)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany()
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_UnidadDomicilio_CatEntidadFederativa");

            entity.HasOne(d => d.iCveUnicaNavigation).WithMany()
                .HasForeignKey(d => d.iCveUnica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UnidadDomicilio_Unidades");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_UnidadDomicilio_UsuarioRegistro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany()
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_UnidadDomicilio_UsuarioActualizacion");
        });

        modelBuilder.Entity<Unidades>(entity =>
        {
            entity.HasKey(e => e.iCveUnica).HasName("PK_Unidades_NEW");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveTurno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cRazonSocial)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaFinOperacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioOperacion).HasColumnType("datetime");
        });


        modelBuilder.Entity<VAC_CatEnfermedades>(entity =>
        {
            entity.HasKey(e => e.iCveEnfermedad).HasName("PK_CatEnfermedades");

            entity.Property(e => e.iCveEnfermedad).ValueGeneratedNever();
            entity.Property(e => e.cDescEnfermedad)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAC_CatMotivosJustificaciones>(entity =>
        {
            entity.HasKey(e => e.iCveMotivo).HasName("PK_CatMotivosJustificaciones");

            entity.Property(e => e.iCveMotivo).ValueGeneratedNever();
            entity.Property(e => e.cMotivo)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAC_CatPeriodoInvernal>(entity =>
        {
            entity.HasKey(e => e.iCvePeriodo).HasName("PK_CatPeriodoInvernal");

            entity.Property(e => e.iCvePeriodo).ValueGeneratedNever();
            entity.Property(e => e.cObservaciones)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.dFechaFin).HasColumnType("date");
            entity.Property(e => e.dFechaInicio).HasColumnType("date");
        });

        modelBuilder.Entity<VAC_CatReactivo>(entity =>
        {
            entity.HasKey(e => e.iCveReactivo).HasName("PK_CatReactivo");

            entity.Property(e => e.iCveReactivo).ValueGeneratedNever();
            entity.Property(e => e.cDescripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAC_JustificacionNoVacuna>(entity =>
        {
            entity.HasKey(e => e.iCveJustificacion).HasName("PK_JustificacionNoVacuna");

            entity.Property(e => e.iCveJustificacion).ValueGeneratedNever();
            entity.Property(e => e.cMotivoOtro)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEnfermedadNavigation).WithMany(p => p.VAC_JustificacionNoVacuna)
                .HasForeignKey(d => d.iCveEnfermedad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VAC_Justificacion_Enfermedad");

            entity.HasOne(d => d.iCveMotivoNavigation).WithMany(p => p.VAC_JustificacionNoVacuna)
                .HasForeignKey(d => d.iCveMotivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VAC_Justificacion_Motivo");

            entity.HasOne(d => d.iCvePersonaNavigation).WithMany()
                .HasForeignKey(d => d.iCvePersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VAC_Justificacion_Persona");
        });

        modelBuilder.Entity<VAC_VacunaAplicada>(entity =>
        {
            entity.HasKey(e => e.iCveVacuna).HasName("PK_VacunaAplicada");

            entity.HasIndex(e => e.iCvePersona, "IX_VAC_VacunaAplicada_iCveRegistroPersona");

            entity.Property(e => e.iCveVacuna).ValueGeneratedNever();
            entity.Property(e => e.cObservaciones)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.dFechaAplicacion).HasColumnType("date");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEnfermedadNavigation).WithMany(p => p.VAC_VacunaAplicada)
                .HasForeignKey(d => d.iCveEnfermedad)
                .HasConstraintName("FK_VAC_Vacuna_Enfermedad");

            entity.HasOne(d => d.iCvePersonaNavigation).WithMany()
                .HasForeignKey(d => d.iCvePersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VAC_Vacuna_Persona");

            entity.HasOne(d => d.iCveReactivoNavigation).WithMany(p => p.VAC_VacunaAplicada)
                .HasForeignKey(d => d.iCveReactivo)
                .HasConstraintName("FK_VAC_Vacuna_Reactivo");
        });

        modelBuilder.Entity<VW_BR_BrotesResumen>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_BR_BrotesResumen");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cEstatus)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cPatologia)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.dFechaCierreBrote).HasColumnType("date");
            entity.Property(e => e.dFechaInicioBrote).HasColumnType("date");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_BR_CensoPersonas>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_BR_CensoPersonas");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cEstatusCenso)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTipoPersona)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.dFechaInicioSintomas).HasColumnType("date");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_CECIP_ProyectoResumen>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_CECIP_ProyectoResumen");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cEstatusProyecto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cMP)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.cTipoCECI)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cTipoDonante).HasMaxLength(50);
            entity.Property(e => e.cTipoPropiedad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cUnidad).HasMaxLength(1000);
            entity.Property(e => e.dFechaInicioProbableObra).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioProyecto).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.fPorcentajeAvance).HasColumnType("decimal(38, 6)");
        });

        modelBuilder.Entity<VW_CVMS_Calificaciones>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_CVMS_Calificaciones");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionVersion).HasMaxLength(200);
            entity.Property(e => e.cEstatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreActualizador).HasMaxLength(200);
            entity.Property(e => e.cNombreCapturista).HasMaxLength(200);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaAplicacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_CVMS_Respuestas>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_CVMS_Respuestas");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescTipoRespuesta).HasMaxLength(500);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cOpcionSeleccionada).HasMaxLength(200);
            entity.Property(e => e.cPregunta).HasMaxLength(500);
            entity.Property(e => e.cRespuestaAbierta).HasMaxLength(1000);
            entity.Property(e => e.cSeccionNumeral).HasMaxLength(50);
            entity.Property(e => e.cSeccionTitulo)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cSubSeccionTitulo1)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cSubSeccionTitulo2)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_Dashboard_KPIs>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_Dashboard_KPIs");

            entity.Property(e => e.dFechaConsulta).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_MIG_Menu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_MIG_Menu");

            entity.Property(e => e.cDescHerramienta)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cRuta)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTextoMenu).HasMaxLength(200);
        });

        modelBuilder.Entity<VW_MIG_RolesPermisos>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_MIG_RolesPermisos");

            entity.Property(e => e.cDescHerramienta)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescRol)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cRuta)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTextoMenu).HasMaxLength(200);
        });

        modelBuilder.Entity<VW_MPS_Respuestas>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_MPS_Respuestas");

            entity.Property(e => e.cDescRespuesta)
                .HasMaxLength(500)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cPregunta)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cPreguntaCorta)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cSeccionNumeral)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cSeccionTitulo)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.iNumeral)
                .HasMaxLength(3)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<VW_MPS_Visitas>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_MPS_Visitas");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusVisita)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cNombreSupervisor).HasMaxLength(200);
            entity.Property(e => e.cUsuarioSupervisor)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaProgramacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRealizada).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_NinosUnidades>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_NinosUnidades");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusNino)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDiagnosticoIngreso)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreCompleto)
                .HasMaxLength(603)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaIngreso).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_PersonalUnidades>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_PersonalUnidades");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusPersonal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescPuesto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreCompleto)
                .HasMaxLength(603)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_RAU_Eventos>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_RAU_Eventos");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionActividad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionClasificacion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionEstatus)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionLugarEvento)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionSala)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cFirma).HasMaxLength(500);
            entity.Property(e => e.cHoraIdentificacion)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreCompleto)
                .HasMaxLength(603)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cObservacionAdicional)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cRelatoCircuntanciado)
                .HasMaxLength(650)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_RAU_Observaciones>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_RAU_Observaciones");

            entity.Property(e => e.cControl)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescCampo)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatus)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescSeccion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescTipoObservador)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cObservacion)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.dFechaObservacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_RandomNum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_RandomNum");
        });

        modelBuilder.Entity<VW_SIMS_Simulacros>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_SIMS_Simulacros");

            entity.Property(e => e.cCalificacionEvaluacion)
                .HasMaxLength(10)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDuracionTotal)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cEvaluacionGeneral)
                .HasMaxLength(500)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cHoraInicio)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cHoraTermino)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cMotivoSinSimulacro)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cTiempoEvacuacion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaReprogramacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaSimulacro).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_SIRE_RegistroFirmas>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_SIRE_RegistroFirmas");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusFirma)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusRegistro)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cDescTipoRegistroRiesgo)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionLocal)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cNombrePersonaFirma)
                .HasMaxLength(603)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaExtension).HasColumnType("datetime");
            entity.Property(e => e.dFechaFinPeriodo).HasColumnType("datetime");
            entity.Property(e => e.dFechaFirma).HasColumnType("datetime");
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioPeriodo).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_SIRE_RegistroGeneral>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_SIRE_RegistroGeneral");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusGeneral)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusUnidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_SIRE_Registros>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_SIRE_Registros");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatus)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cDescTipoRiesgo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cDescripcionRiesgo)
                .HasMaxLength(5000)
                .IsUnicode(false);
            entity.Property(e => e.cImagenTipoRiesgo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cLatitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cLongitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.dFechaIdentificacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_Unidades>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_Unidades");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveEsquema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveLocalidad)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveTurno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEsquema)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatusUnidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cRazonSocial)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaFinOperacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioOperacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_UnidadesDomicilio>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_UnidadesDomicilio");

            entity.Property(e => e.cCalle)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cCodigoPostal)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.cColonia)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEntidadFederativa)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDomicilioCompleto)
                .HasMaxLength(620)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cNumeroExterior)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cNumeroTelefonico)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.cRazonSocial)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VW_Usuarios>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_Usuarios");

            entity.Property(e => e.cCveDelegacion)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCveNumeroUnidad)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDelegacion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cDescEstatus)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescRol)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cEmail)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreGuarderia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.cNombrePersona).HasMaxLength(200);
            entity.Property(e => e.cUsuario)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_VAC_JustificacionesNoVacuna>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_VAC_JustificacionesNoVacuna");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescEnfermedad)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cMotivo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cMotivoOtro)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreCompleto)
                .HasMaxLength(603)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
        });

        modelBuilder.Entity<VW_VAC_VacunasAplicadas>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_VAC_VacunasAplicadas");

            entity.Property(e => e.cCURP)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cDescEnfermedad)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cDescReactivo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cNombreCompleto)
                .HasMaxLength(603)
                .IsUnicode(false);
            entity.Property(e => e.cNombreReactivo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.cObservaciones)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaAplicacion).HasColumnType("date");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
        });

        modelBuilder.Entity<V_MPS_CatPregunta>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_MPS_CatPregunta");

            entity.Property(e => e.cNota1)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cNota2)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cPregunta)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cSeccionNumeral)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.cSeccionTitulo)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.iNumeral)
                .HasMaxLength(3)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
