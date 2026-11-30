-- Proposed reports for CECIP (operational / managerial / executive)
-- File: MIG.DAL/Reports/proposed_reports.sql
-- Generated: 2026-01-27
-- NOTES:
-- * These procedures assume existence of tables: CECIP_Predio, CECIP_Proyecto, CECIP_PredioEvaluacion (or similar),
--   CECIP_ProyectoRespuesta, and the meta table CECIP_CatMeta. Adjust field names as needed.
-- * Because questions/answers can be dynamic, reporting on specific questions should use parameterized SPs
--   that accept a question identifier (iCvePregunta / cClavePregunta) or pre-aggregated summary tables.
-- * Recommendation: create nightly summary tables (denormalized) with counts by entidad/municipio/fecha,
--   and refresh them via a scheduled job. This improves dashboard performance and simplifies dynamic queries.

-- =====================================================
-- OPERATIONAL REPORTS (close to daily operations)
-- 1) New predios / proyectos by day and by entidad
-- 2) Predios awaiting approval (pending) by inspector/region
-- 3) Evaluations per inspector (workload)
-- =====================================================

IF OBJECT_ID('dbo.sp_Operational_NewPredios_ByDateRange','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Operational_NewPredios_ByDateRange;
GO
CREATE PROCEDURE dbo.sp_Operational_NewPredios_ByDateRange
    @dDesde DATE,
    @dHasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    -- required columns: CECIP_Predio.dFechaRegistro, cEFE_KEY, cMUN_KEY, iCvePredio
    SELECT
        CAST(dFechaRegistro AS DATE) AS Fecha,
        cEFE_KEY,
        cMUN_KEY,
        COUNT(*) AS NumPredios
    FROM CECIP_Predio
    WHERE CAST(dFechaRegistro AS DATE) BETWEEN @dDesde AND @dHasta
    GROUP BY CAST(dFechaRegistro AS DATE), cEFE_KEY, cMUN_KEY
    ORDER BY Fecha, cEFE_KEY, cMUN_KEY;
END
GO

IF OBJECT_ID('dbo.sp_Operational_Predios_PendingApproval','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Operational_Predios_PendingApproval;
GO
CREATE PROCEDURE dbo.sp_Operational_Predios_PendingApproval
    @cEFE_KEY CHAR(2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Assumes a status column (e.g., iCveEstatusPredio or bAprobado) exists. Adjust predicate accordingly.
        SELECT p.iCvePredio, p.cClavePredio, p.cPropietario, p.cEFE_KEY, p.cMUN_KEY, p.dFechaRegistro,
           p.iCveUsuarioRegistro
    FROM CECIP_Predio p
        WHERE (p.iCveEstatusPredio IS NULL OR p.iCveEstatusPredio <> 2) -- not approved
            AND (@cEFE_KEY IS NULL OR p.cEFE_KEY = @cEFE_KEY)
        ORDER BY p.dFechaRegistro DESC;
END
GO

IF OBJECT_ID('dbo.sp_Operational_Evaluations_ByInspector','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Operational_Evaluations_ByInspector;
GO
CREATE PROCEDURE dbo.sp_Operational_Evaluations_ByInspector
    @dDesde DATE = NULL,
    @dHasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Assumes CECIP_PredioEvaluacion table with iCveUsuarioEvaluador and dFechaEvaluacion
    SELECT ev.iCveUsuarioEvaluador AS InspectorId,
           u.cNombre AS InspectorNombre,
           COUNT(*) AS NumEvaluaciones,
           MIN(ev.dFechaEvaluacion) AS PrimeraEvaluacion,
           MAX(ev.dFechaEvaluacion) AS UltimaEvaluacion
    FROM CECIP_PredioEvaluacion ev
    LEFT JOIN Usuarios u ON u.iCveUsuario = ev.iCveUsuarioEvaluador -- adjust user table
    WHERE (@dDesde IS NULL OR CAST(ev.dFechaEvaluacion AS DATE) >= @dDesde)
      AND (@dHasta IS NULL OR CAST(ev.dFechaEvaluacion AS DATE) <= @dHasta)
    GROUP BY ev.iCveUsuarioEvaluador, u.cNombre
    ORDER BY NumEvaluaciones DESC;
END
GO

-- =====================================================
-- MANAGERIAL REPORTS (weekly / monthly summaries)
-- 1) Cumplimiento de metas por entidad (usa tabla CECIP_CatMeta y resumen SP)
-- 2) Gap analysis: faltaMeta = Meta - Aprobados
-- =====================================================

IF OBJECT_ID('dbo.sp_Managerial_MetaCumplimientoPorEntidad','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Managerial_MetaCumplimientoPorEntidad;
GO
CREATE PROCEDURE dbo.sp_Managerial_MetaCumplimientoPorEntidad
    @anio INT = NULL,
    @mes INT = NULL,
    @iCveEstatusAprobado INT = 4 -- Default: 4 = Operación (configurable)
AS
BEGIN
    SET NOCOUNT ON;
    -- This SP expects two sources:
    --  - CECIP_CatMeta (cEFE_KEY, iMeta)
    --  - A resumen of registros evaluados/aprobados by entidad (we will call CECIP_Resumen_RegistrosEvaluados if exists)

    -- Temporary aggregated resumen: try to call existing resumen SP if available
    IF OBJECT_ID('dbo.CECIP_LeerResumenRegistrosEvaluados','P') IS NOT NULL
    BEGIN
        -- If the resumen SP supports filters, alter call accordingly. Here we assume it returns entidad-level rows with
        -- cEFE_KEY,cMUN_KEY,registrosEvaluados,aprobados,faltaMeta
        SELECT * INTO #resumen FROM dbo.CECIP_LeerResumenRegistrosEvaluados();
    END
    ELSE
    BEGIN
        -- Fallback: aggregate from CECIP_Proyecto
                SELECT
                        p.EFE_KEY AS cEFE_KEY,
                        COUNT(*) AS registrosEvaluados,
                        SUM(CASE WHEN p.iCveEstatusProyecto = ISNULL(@iCveEstatusAprobado,4) THEN 1 ELSE 0 END) AS aprobados
                INTO #resumen
                FROM CECIP_Proyecto p
                WHERE (@anio IS NULL OR YEAR(p.dFechaRegistro) = @anio)
                    AND (@mes IS NULL OR MONTH(p.dFechaRegistro) = @mes)
                GROUP BY p.EFE_KEY;
    END

    SELECT
        m.cEFE_KEY,
        m.iMeta AS Meta,
        ISNULL(r.registrosEvaluados,0) AS RegistrosEvaluados,
        ISNULL(r.aprobados,0) AS Aprobados,
        CASE WHEN m.iMeta IS NULL THEN NULL ELSE (m.iMeta - ISNULL(r.aprobados,0)) END AS FaltaMeta,
        CASE WHEN m.iMeta IS NULL OR m.iMeta = 0 THEN NULL
             ELSE ROUND(100.0 * ISNULL(r.aprobados,0) / m.iMeta,2) END AS PorcentajeCumplimiento
    FROM CECIP_CatMeta m
    LEFT JOIN #resumen r ON r.cEFE_KEY = m.cEFE_KEY
    ORDER BY m.cEFE_KEY;
END
GO

IF OBJECT_ID('dbo.sp_Managerial_GapPorEntidad','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Managerial_GapPorEntidad;
GO
CREATE PROCEDURE dbo.sp_Managerial_GapPorEntidad
    @anio INT = NULL,
    @mes INT = NULL,
    @iCveEstatusAprobado INT = 4
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.sp_Managerial_MetaCumplimientoPorEntidad @anio=@anio, @mes=@mes, @iCveEstatusAprobado=@iCveEstatusAprobado;
END
GO

-- =====================================================
-- EXECUTIVE REPORTS (high-level KPIs and trends)
-- 1) Dashboard summary: totals, aprobados %, metas globales
-- 2) Trend lines: monthly proyectos / aprobados
-- 3) Heatmap data for visualization (geospatial clustering)
-- =====================================================

IF OBJECT_ID('dbo.sp_Executive_DashboardSummary','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Executive_DashboardSummary;
GO
CREATE PROCEDURE dbo.sp_Executive_DashboardSummary
    @dDesde DATE = NULL,
    @dHasta DATE = NULL,
    @iCveEstatusAprobado INT = 4
AS
BEGIN
    SET NOCOUNT ON;
    -- Required fields: CECIP_Proyecto.dFechaRegistro, iCveEstatusProyecto, approval date in historial
    SELECT
        COUNT(*) AS TotalProyectos,
        SUM(CASE WHEN p.iCveEstatusProyecto = ISNULL(@iCveEstatusAprobado,4) THEN 1 ELSE 0 END) AS ProyectosAprobados,
        ROUND(100.0 * SUM(CASE WHEN p.iCveEstatusProyecto = ISNULL(@iCveEstatusAprobado,4) THEN 1 ELSE 0 END) / NULLIF(COUNT(*),0),2) AS PorcentajeAprobados,
        AVG(DATEDIFF(day, p.dFechaRegistro, hs.dFechaCambio)) AS PromedioDiasAprobacion
    FROM CECIP_Proyecto p
    LEFT JOIN (
        SELECT iCveProyecto, MIN(dFechaCambio) AS dFechaCambio
        FROM CECIP_HistorialEstatus
        WHERE iCveEstatusNuevo = ISNULL(@iCveEstatusAprobado,4)
        GROUP BY iCveProyecto
    ) hs ON hs.iCveProyecto = p.iCveProyecto
    WHERE (@dDesde IS NULL OR CAST(p.dFechaRegistro AS DATE) >= @dDesde)
      AND (@dHasta IS NULL OR CAST(p.dFechaRegistro AS DATE) <= @dHasta);
END
GO

IF OBJECT_ID('dbo.sp_Executive_Trends_ByMonth','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Executive_Trends_ByMonth;
GO
CREATE PROCEDURE dbo.sp_Executive_Trends_ByMonth
    @Meses INT = 12,
    @iCveEstatusAprobado INT = 4
AS
BEGIN
    SET NOCOUNT ON;
    WITH months AS (
        SELECT TOP(@Meses) DATEADD(month, - (ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) -1), CONVERT(date, GETDATE())) AS Mes
        FROM sys.all_objects
    )
    SELECT
        CONVERT(VARCHAR(7), m.Mes, 120) AS Mes,
        COUNT(p.iCveProyecto) AS ProyectosCreados,
        SUM(CASE WHEN p.iCveEstatusProyecto = ISNULL(@iCveEstatusAprobado,4) THEN 1 ELSE 0 END) AS ProyectosAprobados
    FROM months m
    LEFT JOIN CECIP_Proyecto p ON CONVERT(VARCHAR(7), p.dFechaRegistro, 120) = CONVERT(VARCHAR(7), m.Mes, 120)
    GROUP BY m.Mes
    ORDER BY m.Mes;
END
GO

IF OBJECT_ID('dbo.sp_Geospatial_PrediosHeatmap','P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Geospatial_PrediosHeatmap;
GO
CREATE PROCEDURE dbo.sp_Geospatial_PrediosHeatmap
    @cEFE_KEY CHAR(2) = NULL,
    @precision INT = 3 -- decimal places to round lat/lon for clustering
AS
BEGIN
    SET NOCOUNT ON;
    -- Rounding lat/lon to group nearby points. Requires fLatitud, fLongitud in CECIP_Predio or CECIP_Proyecto.
    SELECT
        ROUND(fLatitud, @precision) AS lat_grp,
        ROUND(fLongitud, @precision) AS lon_grp,
        COUNT(*) AS NumPredios,
        MIN(fLatitud) AS lat_min,
        MIN(fLongitud) AS lon_min
    FROM CECIP_Predio p
    WHERE p.fLatitud IS NOT NULL AND p.fLongitud IS NOT NULL
      AND (@cEFE_KEY IS NULL OR p.cEFE_KEY = @cEFE_KEY)
    GROUP BY ROUND(fLatitud, @precision), ROUND(fLongitud, @precision)
    ORDER BY NumPredios DESC;
END
GO

-- =====================================================
-- FEASIBILITY NOTES (summary):
-- 1) Dynamic questions: If the questionnaire changes often, avoid hard-coding question columns in reports.
--    - Option A: Use a question-response table (EAV) and build SPs that accept a question id.
--    - Option B: Create nightly pivoted summary tables that compute for each key question the counts/percentages.
-- 2) Performance: For executive dashboards, prefer pre-aggregated tables refreshed nightly (ETL) rather than live joins.
    CECIP_Proyecto(dFechaRegistro,iCveEstatusProyecto), CECIP_Proyecto(EFE_KEY), CECIP_Proyecto(iCvePredio).
-- =====================================================
-- END FILE
GO
