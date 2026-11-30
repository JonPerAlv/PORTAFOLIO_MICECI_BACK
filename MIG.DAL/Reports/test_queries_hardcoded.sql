

DECLARE @TEST_ENTIDAD CHAR(2) = '08';  -- Example: 09 (Mexico City)
DECLARE @TEST_MUNICIPIO CHAR(3) = '001'; -- Example municipio
DECLARE @TEST_YEAR INT = 2025;
DECLARE @PRECISION INT = 4; -- lat/lon rounding
-- Define which status(s) count as 'aprobado' for reporting. Defaults to 4 = Operación.
DECLARE @APROBADO_STATUS INT = 4;

-- Optional: enable these during interactive profiling
-- SET STATISTICS IO ON;
-- SET STATISTICS TIME ON;

/* 1) Predios registrados por entidad (hardcoded entidad) */
SELECT
    E.cEFE_KEY,
    E.cNOMBRE_ENTIDAD,
    COUNT(P.iCvePredio) AS NumPrediosRegistrados,
    MIN(P.dFechaRegistro) AS FechaPrimerRegistro,
    MAX(P.dFechaRegistro) AS FechaUltimoRegistro
FROM CECIP_Predio P
LEFT JOIN dbo.Cat_INEGI_Entidades E ON RTRIM(LTRIM(P.cEFE_KEY)) = RTRIM(LTRIM(E.cEFE_KEY))
WHERE P.cEFE_KEY = @TEST_ENTIDAD
GROUP BY E.cEFE_KEY, E.cNOMBRE_ENTIDAD;



/* 2) Proyectos por municipio (hardcoded entidad+municipio) */
SELECT
    E.cEFE_KEY,
    E.cNOMBRE_ENTIDAD,
    M.cMUN_KEY AS cMUN_KEY,
    M.cMUNICIPIO AS MunicipioNombre,
    COUNT(P.iCveProyecto) AS NumProyectos,
    SUM(CASE WHEN P.iCveEstatusProyecto = @APROBADO_STATUS THEN 1 ELSE 0 END) AS NumAprobados,
    ROUND(100.0 * SUM(CASE WHEN P.iCveEstatusProyecto = @APROBADO_STATUS THEN 1 ELSE 0 END) / NULLIF(COUNT(P.iCveProyecto),0),2) AS PorcentajeAprobados
FROM CECIP_Proyecto P
LEFT JOIN dbo.Cat_INEGI_Entidades E ON RTRIM(LTRIM(P.EFE_KEY)) = RTRIM(LTRIM(E.cEFE_KEY))
LEFT JOIN dbo.Cat_INEGI_Municipios M ON RTRIM(LTRIM(P.EFE_KEY)) = RTRIM(LTRIM(M.cEFE_KEY)) AND RTRIM(LTRIM(P.MUN_KEY)) = RTRIM(LTRIM(M.cMUN_KEY))
WHERE P.EFE_KEY = @TEST_ENTIDAD
    AND P.MUN_KEY = @TEST_MUNICIPIO
GROUP BY E.cEFE_KEY, E.cNOMBRE_ENTIDAD, M.cMUN_KEY, M.cMUNICIPIO;



/* 3) Cumplimiento de meta por entidad (hardcoded entidad+year) */
SELECT
    M.cEFE_KEY,
    EF.cNOMBRE_ENTIDAD,
    M.iTotal AS Meta,
    ISNULL(R.aprobados,0) AS AprobadosEnPeriodo,
    CASE WHEN M.iTotal IS NULL THEN NULL ELSE (M.iTotal - ISNULL(R.aprobados,0)) END AS FaltaMeta,
    CASE WHEN M.iTotal IS NULL OR M.iTotal = 0 THEN NULL ELSE ROUND(100.0 * ISNULL(R.aprobados,0) / M.iTotal,2) END AS PorcentajeCumplimiento
FROM dbo.CECIP_CatMeta M
LEFT JOIN dbo.Cat_INEGI_Entidades EF ON RTRIM(LTRIM(M.cEFE_KEY)) = RTRIM(LTRIM(EF.cEFE_KEY))
LEFT JOIN (
        SELECT p.EFE_KEY AS cEFE_KEY, COUNT(*) AS aprobados
        FROM CECIP_Proyecto p
            WHERE p.iCveEstatusProyecto = @APROBADO_STATUS
                AND YEAR(p.dFechaRegistro) = @TEST_YEAR
        GROUP BY p.EFE_KEY
) R ON R.cEFE_KEY = M.cEFE_KEY
WHERE M.cEFE_KEY = @TEST_ENTIDAD;



/* 4) Top 10 municipios por número de aprobados dentro la entidad (hardcoded entidad+year) */
SELECT TOP(10)
    M.cEFE_KEY,
    EF.cNOMBRE_ENTIDAD,
    M.cMUN_KEY,
    M.cMUNICIPIO,
    COUNT(P.iCveProyecto) AS ProyectosTotales,
    SUM(CASE WHEN P.iCveEstatusProyecto = @APROBADO_STATUS THEN 1 ELSE 0 END) AS ProyectosAprobados
FROM CECIP_Proyecto P
LEFT JOIN dbo.Cat_INEGI_Entidades EF ON RTRIM(LTRIM(P.EFE_KEY)) = RTRIM(LTRIM(EF.cEFE_KEY))
LEFT JOIN dbo.Cat_INEGI_Municipios M ON RTRIM(LTRIM(P.EFE_KEY)) = RTRIM(LTRIM(M.cEFE_KEY)) AND RTRIM(LTRIM(P.MUN_KEY)) = RTRIM(LTRIM(M.cMUN_KEY))
WHERE P.EFE_KEY = @TEST_ENTIDAD
    AND YEAR(P.dFechaRegistro) = @TEST_YEAR
GROUP BY M.cEFE_KEY, EF.cNOMBRE_ENTIDAD, M.cMUN_KEY, M.cMUNICIPIO
ORDER BY ProyectosAprobados DESC;



/* 5) Heatmap sample (rounded coords) for the entidad */
SELECT
    ROUND(p.fLatitud, @PRECISION) AS lat_grp,
    ROUND(p.fLongitud, @PRECISION) AS lon_grp,
    COUNT(*) AS NumPredios,
    MIN(p.fLatitud) AS lat_min,
    MIN(p.fLongitud) AS lon_min
FROM CECIP_Predio p
WHERE p.fLatitud IS NOT NULL AND p.fLongitud IS NOT NULL
  AND p.cEFE_KEY = @TEST_ENTIDAD
GROUP BY ROUND(p.fLatitud, @PRECISION), ROUND(p.fLongitud, @PRECISION)
ORDER BY NumPredios DESC;



/* 6) Quick performance diagnostics: show estimates for the query plan (if using SSMS you can include actual execution plans) */



