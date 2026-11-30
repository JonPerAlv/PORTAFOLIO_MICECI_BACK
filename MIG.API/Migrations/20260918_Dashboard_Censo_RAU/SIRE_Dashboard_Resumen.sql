CREATE OR ALTER PROCEDURE [dbo].[SIRE_Dashboard_Resumen]
    @cCveDelegacion CHAR(2) = NULL, @iCveUnica int = NULL, @iAnio int = NULL, @iMes int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@cCveDelegacion = '' OR @cCveDelegacion = '00' OR @cCveDelegacion = '09')
        SET @cCveDelegacion = NULL;

    DECLARE @AnioActual INT = ISNULL(@iAnio,YEAR(GETDATE()));
    DECLARE @InicioSem1 DATETIME = DATETIMEFROMPARTS(@AnioActual, 1, 1, 0, 0, 0, 0);
    DECLARE @FinSem1 DATETIME = DATETIMEFROMPARTS(@AnioActual, 6, 30, 23, 59, 59, 0);
    DECLARE @InicioSem2 DATETIME = DATETIMEFROMPARTS(@AnioActual, 7, 1, 0, 0, 0, 0);
    DECLARE @FinSem2 DATETIME = DATETIMEFROMPARTS(@AnioActual, 12, 31, 23, 59, 59, 0);

    WITH FirmasAgrupadas AS (
        SELECT 
            rf.iCveUnica,
            SUM(CASE WHEN rf.dFechaFirma BETWEEN @InicioSem1 AND @FinSem1 THEN 1 ELSE 0 END) AS Semestre1_Firmado,
            SUM(CASE WHEN rf.dFechaFirma BETWEEN @InicioSem2 AND @FinSem2 THEN 1 ELSE 0 END) AS Semestre2_Firmado
        FROM SIRE_RegistroFirma rf
        WHERE rf.iCveEstatusFirma = 1
          AND rf.dFechaFirma >= @InicioSem1 AND rf.dFechaFirma <= @FinSem2
        GROUP BY rf.iCveUnica
    )
    SELECT
        COUNT(CASE WHEN ISNULL(f.Semestre1_Firmado,0)>0 THEN 1 END) AS iEnviadoSemestre1,
        COUNT(CASE WHEN ISNULL(f.Semestre1_Firmado,0)=0 THEN 1 END) AS iNoEnviadoSemestre1,
        COUNT(CASE WHEN ISNULL(f.Semestre2_Firmado,0)>0 THEN 1 END) AS iEnviadoSemestre2,
        COUNT(CASE WHEN ISNULL(f.Semestre2_Firmado,0)=0 THEN 1 END) AS iNoEnviadoSemestre2
    FROM Unidades u
    LEFT JOIN FirmasAgrupadas f ON u.iCveUnica = f.iCveUnica
    WHERE (@cCveDelegacion IS NULL OR u.cCveDelegacion = @cCveDelegacion)
      AND u.iCveEstatusUnidad = 1
      AND (@iCveUnica IS NULL OR u.iCveUnica=@iCveUnica) OPTION (RECOMPILE);
END;
GO
