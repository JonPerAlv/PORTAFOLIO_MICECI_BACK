CREATE OR ALTER PROCEDURE dbo.RAU_LeerAlarmaOOAD @cCveDelegacion char(2)=NULL
AS
BEGIN
  SET NOCOUNT ON;
  IF @cCveDelegacion IN ('','09') SET @cCveDelegacion=NULL;
  DECLARE @limite date=DATEADD(DAY,-60,CONVERT(date,GETDATE()));
  SELECT 0 AS iCveAlarma,ISNULL(@cCveDelegacion,'09') AS cCveDelegacion,
    ISNULL((SELECT SUM(a.iAlarmaPrioridad) FROM dbo.RAU_AlarmasOOAD a WHERE a.cCveDelegacion=@cCveDelegacion OR (@cCveDelegacion IS NULL AND a.cCveDelegacion IS NULL)),0) AS iAlarmaPrioridad,
    COUNT(CASE WHEN n.iCveEstatus NOT IN (10,14) THEN 1 END) AS iAlarmaActivos,
    COUNT(CASE WHEN n.iCveEstatus=5 THEN 1 END) AS iAlarmaRevisionOOAD,
    COUNT(CASE WHEN n.iCveEstatus=6 THEN 1 END) AS iAlarmaObservacionesOOAD,
    COUNT(CASE WHEN n.iCveEstatus=7 THEN 1 END) AS iAlarmaRevisionNC,
    COUNT(CASE WHEN n.iCveEstatus=12 THEN 1 END) AS iAlarmaObservacionesNC,
    COUNT(CASE WHEN n.iCveEstatus=9 THEN 1 END) AS iAlarmaCierreSolicitado,
    COUNT(CASE WHEN n.iCveEstatus=13 THEN 1 END) AS iAlarmaCierreAprobado,
    COUNT(CASE WHEN n.iCveEstatus NOT IN (10,14) AND n.dFechaIdentificacion<@limite THEN 1 END) AS iAlarmaSinCierre60Dias
  FROM dbo.RAU_Notificacion n INNER JOIN dbo.Unidades u ON u.iCveUnica=n.iCveUnica
  WHERE @cCveDelegacion IS NULL OR u.cCveDelegacion=@cCveDelegacion
  OPTION (RECOMPILE);
END
GO
