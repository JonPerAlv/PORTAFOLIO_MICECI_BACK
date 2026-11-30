CREATE OR ALTER PROCEDURE dbo.VAC_Dashboard_Resumen
    @cCveDelegacion varchar(2)=NULL, @iCveUnica int=NULL, @iAnio int=NULL, @iMes int=NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @cCveDelegacion IN ('','09') SET @cCveDelegacion=NULL;
    SET @iAnio=ISNULL(@iAnio,YEAR(GETDATE()));
    DECLARE @inicio date=DATEFROMPARTS(@iAnio,1,1), @fin date=DATEFROMPARTS(@iAnio+1,1,1);

    -- Filtrar primero el personal. Cantidad conserva la ponderación del reporte
    -- anterior cuando una persona tiene varias adscripciones activas.
    SELECT u.cCveDelegacion,p.iCveRegistroPersona,COUNT(*) AS cantidad
    INTO #Personal
    FROM dbo.Persona p
    INNER JOIN dbo.PersonalUnidades pu ON pu.iCveRegistroPersona=p.iCveRegistroPersona
    INNER JOIN dbo.Unidades u ON u.iCveUnica=pu.iCveUnica
    WHERE p.bActivo=1 AND pu.iCveCatEstatusPersonal=3
      AND (@cCveDelegacion IS NULL OR u.cCveDelegacion=@cCveDelegacion)
      AND (@iCveUnica IS NULL OR u.iCveUnica=@iCveUnica)
    GROUP BY u.cCveDelegacion,p.iCveRegistroPersona
    OPTION (RECOMPILE);
    SELECT DISTINCT iCveRegistroPersona INTO #Personas FROM #Personal;
    CREATE UNIQUE CLUSTERED INDEX IX_Personas ON #Personas(iCveRegistroPersona);

    WITH Vacunas AS (
      SELECT v.iCvePersona,
        MAX(CASE WHEN v.iCveEnfermedad=1 AND v.dFechaAplicacion>=@inicio AND v.dFechaAplicacion<@fin THEN 1 ELSE 0 END) AS v1,
        MAX(CASE WHEN v.iCveEnfermedad=2 AND v.dFechaAplicacion>=@inicio AND v.dFechaAplicacion<@fin THEN 1 ELSE 0 END) AS v2,
        MAX(CASE WHEN v.iCveEnfermedad=3 THEN 1 ELSE 0 END) AS v3,
        MAX(CASE WHEN v.iCveEnfermedad=4 THEN 1 ELSE 0 END) AS v4
      FROM dbo.VAC_VacunaAplicada v INNER JOIN #Personas p ON p.iCveRegistroPersona=v.iCvePersona
      WHERE v.iCveEnfermedad IN (1,2,3,4)
      GROUP BY v.iCvePersona
    ), Justificaciones AS (
      SELECT j.iCvePersona,
        MAX(CASE WHEN j.iCveEnfermedad=1 THEN 1 ELSE 0 END) AS j1,
        MAX(CASE WHEN j.iCveEnfermedad=2 THEN 1 ELSE 0 END) AS j2,
        MAX(CASE WHEN j.iCveEnfermedad=3 THEN 1 ELSE 0 END) AS j3,
        MAX(CASE WHEN j.iCveEnfermedad=4 THEN 1 ELSE 0 END) AS j4
      FROM dbo.VAC_JustificacionNoVacuna j INNER JOIN #Personas p ON p.iCveRegistroPersona=j.iCvePersona
      WHERE j.iCveEnfermedad IN (1,2,3,4)
      GROUP BY j.iCvePersona
    )
    SELECT COUNT(*) AS iTotalPersonalActivo,
      COALESCE(SUM(CASE WHEN v.v1=1 OR j.j1=1 THEN p.cantidad ELSE 0 END),0) AS iTotalPersonalVacunado1,
      COALESCE(SUM(CASE WHEN v.v2=1 OR j.j2=1 THEN p.cantidad ELSE 0 END),0) AS iTotalPersonalVacunado2,
      COALESCE(SUM(CASE WHEN v.v3=1 OR j.j3=1 THEN p.cantidad ELSE 0 END),0) AS iTotalPersonalVacunado3,
      COALESCE(SUM(CASE WHEN v.v4=1 OR j.j4=1 THEN p.cantidad ELSE 0 END),0) AS iTotalPersonalVacunado4
    FROM #Personal p
    LEFT JOIN Vacunas v ON v.iCvePersona=p.iCveRegistroPersona
    LEFT JOIN Justificaciones j ON j.iCvePersona=p.iCveRegistroPersona;
END
GO
