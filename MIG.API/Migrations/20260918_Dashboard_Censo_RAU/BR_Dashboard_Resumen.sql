CREATE OR ALTER PROCEDURE dbo.BR_Dashboard_Resumen
    @cCveDelegacion varchar(2) = NULL, @iCveUnica int = NULL, @iAnio int = NULL, @iMes int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @cCveDelegacion IN ('', '09') SET @cCveDelegacion = NULL;
    IF @iCveUnica = 0 SET @iCveUnica = NULL;
    SELECT COUNT(CASE WHEN r.iCveCatEstatus NOT IN (9,10) THEN 1 END) AS iAlarmaActivos,
        COUNT(CASE WHEN r.iCveCatEstatus IN (2,6) THEN 1 END) AS iAlarmaRevisionOOAD,
        COUNT(CASE WHEN r.iCveCatEstatus = 3 THEN 1 END) AS iAlarmaObservacionesOOAD,
        COUNT(CASE WHEN r.iCveCatEstatus = 4 THEN 1 END) AS iAlarmaRevisionNC,
        COUNT(CASE WHEN r.iCveCatEstatus = 5 THEN 1 END) AS iAlarmaObservacionesNC,
        COUNT(CASE WHEN r.iCveCatEstatus = 11 THEN 1 END) AS iAlarmaCierreSolicitado,
        COUNT(CASE WHEN r.iCveCatEstatus = 7 THEN 1 END) AS iAlarmaCierreAutorizado,
        COUNT(CASE WHEN r.iCveCatEstatus NOT IN (9,10) AND r.dFechaInicioBrote < DATEADD(DAY,-60,GETDATE()) THEN 1 END) AS iAlarmaMas60
    FROM dbo.BR_Registro r INNER JOIN dbo.Unidades u ON u.iCveUnica=r.iCveUnica
    WHERE (@cCveDelegacion IS NULL OR u.cCveDelegacion=@cCveDelegacion)
      AND (@iCveUnica IS NULL OR r.iCveUnica=@iCveUnica)
    OPTION (RECOMPILE);
END
GO
