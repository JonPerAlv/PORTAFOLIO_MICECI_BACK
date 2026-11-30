CREATE OR ALTER PROCEDURE dbo.SIMS_Dashboard_Resumen
    @cCveDelegacion varchar(2) = NULL, @iCveUnica int = NULL, @iAnio int = NULL, @iMes int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @cCveDelegacion IN ('', '09') SET @cCveDelegacion = NULL;
    SET @iAnio=ISNULL(@iAnio,YEAR(GETDATE()));
    SET @iMes=ISNULL(@iMes,MONTH(GETDATE()));
    DECLARE @inicio date=DATEFROMPARTS(@iAnio,1,1), @fin date=DATEFROMPARTS(@iAnio+1,1,1);
    -- Conserva las reglas de los contadores del dashboard existente.
    WITH Cumplimiento AS (
      SELECT u.iCveUnica,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=1 THEN 1 ELSE 0 END) AS m1,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=2 THEN 1 ELSE 0 END) AS m2,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=3 THEN 1 ELSE 0 END) AS m3,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=4 THEN 1 ELSE 0 END) AS m4,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=5 THEN 1 ELSE 0 END) AS m5,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=6 THEN 1 ELSE 0 END) AS m6,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=7 THEN 1 ELSE 0 END) AS m7,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=8 THEN 1 ELSE 0 END) AS m8,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=9 THEN 1 ELSE 0 END) AS m9,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=10 THEN 1 ELSE 0 END) AS m10,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=11 THEN 1 ELSE 0 END) AS m11,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro)=12 THEN 1 ELSE 0 END) AS m12,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro) BETWEEN 1 AND 3 AND e.iCveSIMS_CatHipotesisPlanteada=5 AND e.bHoraSuenio=1 THEN 1 ELSE 0 END) AS t1,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro) BETWEEN 4 AND 6 AND e.iCveSIMS_CatHipotesisPlanteada=5 AND e.bHoraSuenio=1 THEN 1 ELSE 0 END) AS t2,
        SUM(CASE WHEN MONTH(g.dFechaSimulacro) BETWEEN 7 AND 9 AND e.iCveSIMS_CatHipotesisPlanteada=5 AND e.bHoraSuenio=1 THEN 1 ELSE 0 END) AS t3
      FROM dbo.VW_Unidades u
      LEFT JOIN dbo.SIMS_General g ON g.iCveUnica=u.iCveUnica AND g.dFechaSimulacro>=@inicio AND g.dFechaSimulacro<@fin
      LEFT JOIN dbo.SIMS_Ejecucion e ON e.iCveSIMS_General=g.iCveSIMS_General
      WHERE u.cDescEstatusUnidad='Activa'
        AND (@cCveDelegacion IS NULL OR u.cCveDelegacion=@cCveDelegacion)
        AND (@iCveUnica IS NULL OR u.iCveUnica=@iCveUnica)
      GROUP BY u.iCveUnica
    )
    SELECT COUNT(CASE WHEN m1+m2+m3+m4+m5+m6+m7+m8+m9+m10+m11+m12<@iMes THEN 1 END) AS iAlarmaIncompletosAnual,
      COUNT(CASE WHEN (@iMes>=1 AND m1=0) OR (@iMes>=2 AND m2=0) OR (@iMes>=3 AND m3=0) OR (@iMes>=4 AND m4=0) OR (@iMes>=5 AND m5=0) OR (@iMes>=6 AND m6=0) OR (@iMes>=7 AND m7=0) OR (@iMes>=8 AND m8=0) OR (@iMes>=9 AND m9=0) OR (@iMes>=10 AND m10=0) OR (@iMes>=11 AND m11=0) OR (@iMes>=12 AND m12=0) THEN 1 END) AS iAlarmaIncompletosMensual,
      COUNT(CASE WHEN (@iMes>3 AND t1=0) OR (@iMes>6 AND t2=0) OR (@iMes>9 AND t3=0) THEN 1 END) AS iAlarmaIncompletosTrimestral
    FROM Cumplimiento OPTION (RECOMPILE);
END
GO
