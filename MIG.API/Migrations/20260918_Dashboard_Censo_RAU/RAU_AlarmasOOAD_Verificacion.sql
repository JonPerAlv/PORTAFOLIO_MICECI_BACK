CREATE OR ALTER PROCEDURE [dbo].[RAU_AlarmasOOAD_Verificacion]
    @cCveDelegacion CHAR(2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @cCveDelegacion IN ('','09') SET @cCveDelegacion=NULL;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    DECLARE @iAlarmaActivos INT = 0,
            @iAlarmaRevisionOOAD INT = 0,
            @iAlarmaRevisionNC INT = 0,
            @iAlarmaCierreSolicitado INT = 0,
            @iAlarmaCierreAprobado INT = 0,
            @iAlarmaObservacionesOOAD INT = 0,
            @iAlarmaObservacionesNC INT = 0,
            @iAlarmaPrioridad INT = 0,
            @iAlarmaSinCierre60Dias INT = 0;

    SELECT
        @iAlarmaActivos = COUNT(CASE WHEN R.iCveEstatus NOT IN (10, 14) THEN 1 END),
        @iAlarmaRevisionOOAD = COUNT(CASE WHEN R.iCveEstatus = 5 THEN 1 END),
        @iAlarmaObservacionesOOAD = COUNT(CASE WHEN R.iCveEstatus = 6 THEN 1 END),
        @iAlarmaRevisionNC = COUNT(CASE WHEN R.iCveEstatus = 7 THEN 1 END),
        @iAlarmaObservacionesNC = COUNT(CASE WHEN R.iCveEstatus = 12 THEN 1 END),
        @iAlarmaCierreAprobado = COUNT(CASE WHEN R.iCveEstatus = 13 THEN 1 END),
        @iAlarmaCierreSolicitado = COUNT(CASE WHEN R.iCveEstatus = 9 THEN 1 END),
        @iAlarmaSinCierre60Dias = COUNT(CASE WHEN R.iCveEstatus NOT IN (14, 10) AND R.dFechaIdentificacion < DATEADD(DAY, -60, CONVERT(date, GETDATE())) THEN 1 END)
    FROM [dbo].[RAU_Notificacion] R WITH (NOLOCK)
    LEFT JOIN Unidades U WITH (NOLOCK) ON R.iCveUnica = U.iCveUnica
    WHERE U.cCveDelegacion = ISNULL(@cCveDelegacion, U.cCveDelegacion);

    SELECT @iAlarmaPrioridad = COUNT(0)
    FROM [dbo].[V_RAU_ListaEventos] V WITH (NOLOCK)
    INNER JOIN [dbo].[Unidades] U WITH (NOLOCK) ON V.iCveUnica = U.iCveUnica
    WHERE ISNULL(dbo.RAU_VCveAtencion(V.iCveRAUNotificacion), 1) IN (1, 2)
      AND V.iCveEstatus NOT IN (14, 10)
      AND U.cCveDelegacion = ISNULL(@cCveDelegacion, U.cCveDelegacion);

    IF @cCveDelegacion IS NOT NULL
    BEGIN
        MERGE [dbo].[RAU_AlarmasOOAD] AS Target
        USING (VALUES (@cCveDelegacion)) AS Source (cCveDelegacion)
        ON Target.cCveDelegacion = Source.cCveDelegacion
        WHEN MATCHED THEN
            UPDATE SET
                iAlarmaPrioridad = @iAlarmaPrioridad,
                iAlarmaRevisionOOAD = @iAlarmaRevisionOOAD,
                iAlarmaRevisionNC = @iAlarmaRevisionNC,
                iAlarmaObservacionesOOAD = @iAlarmaObservacionesOOAD,
                iAlarmaObservacionesNC = @iAlarmaObservacionesNC,
                iAlarmaCierreSolicitado = @iAlarmaCierreSolicitado,
                iAlarmaCierreAprobado = @iAlarmaCierreAprobado,
                iAlarmaSinCierre60Dias = @iAlarmaSinCierre60Dias,
                iAlarmaActivos = @iAlarmaActivos
        WHEN NOT MATCHED BY TARGET THEN
            INSERT (
                cCveDelegacion,
                iAlarmaPrioridad,
                iAlarmaRevisionOOAD,
                iAlarmaRevisionNC,
                iAlarmaObservacionesOOAD,
                iAlarmaObservacionesNC,
                iAlarmaCierreSolicitado,
                iAlarmaCierreAprobado,
                iAlarmaSinCierre60Dias,
                iAlarmaActivos
            )
            VALUES (
                Source.cCveDelegacion,
                @iAlarmaPrioridad,
                @iAlarmaRevisionOOAD,
                @iAlarmaRevisionNC,
                @iAlarmaObservacionesOOAD,
                @iAlarmaObservacionesNC,
                @iAlarmaCierreSolicitado,
                @iAlarmaCierreAprobado,
                @iAlarmaSinCierre60Dias,
                @iAlarmaActivos
            );
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM [dbo].[RAU_AlarmasOOAD] WITH (NOLOCK) WHERE cCveDelegacion IS NULL)
        BEGIN
            INSERT INTO [dbo].[RAU_AlarmasOOAD] (
                cCveDelegacion,
                iAlarmaPrioridad,
                iAlarmaRevisionOOAD,
                iAlarmaRevisionNC,
                iAlarmaObservacionesOOAD,
                iAlarmaObservacionesNC,
                iAlarmaCierreSolicitado,
                iAlarmaCierreAprobado,
                iAlarmaSinCierre60Dias,
                iAlarmaActivos
            )
            VALUES (
                NULL,
                @iAlarmaPrioridad,
                @iAlarmaRevisionOOAD,
                @iAlarmaRevisionNC,
                @iAlarmaObservacionesOOAD,
                @iAlarmaObservacionesNC,
                @iAlarmaCierreSolicitado,
                @iAlarmaCierreAprobado,
                @iAlarmaSinCierre60Dias,
                @iAlarmaActivos
            );
        END
        ELSE
        BEGIN
            UPDATE [dbo].[RAU_AlarmasOOAD]
            SET
                iAlarmaPrioridad = @iAlarmaPrioridad,
                iAlarmaRevisionOOAD = @iAlarmaRevisionOOAD,
                iAlarmaRevisionNC = @iAlarmaRevisionNC,
                iAlarmaObservacionesOOAD = @iAlarmaObservacionesOOAD,
                iAlarmaObservacionesNC = @iAlarmaObservacionesNC,
                iAlarmaCierreSolicitado = @iAlarmaCierreSolicitado,
                iAlarmaCierreAprobado = @iAlarmaCierreAprobado,
                iAlarmaSinCierre60Dias = @iAlarmaSinCierre60Dias,
                iAlarmaActivos = @iAlarmaActivos
            WHERE cCveDelegacion IS NULL;
        END
    END

    SELECT * FROM [dbo].[RAU_AlarmasOOAD] WITH (NOLOCK);
END
GO
