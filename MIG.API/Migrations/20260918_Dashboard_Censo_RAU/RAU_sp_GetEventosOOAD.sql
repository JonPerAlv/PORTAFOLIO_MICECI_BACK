CREATE OR ALTER PROCEDURE [dbo].[RAU_sp_GetEventosOOAD]
    @cCveDelegacion   CHAR(2)   = NULL,
    @cCveLocalidad    CHAR(2)   = NULL,
    @cCveEsquema      CHAR(1)   = NULL,
    @cCveNumeroUnidad VARCHAR(10) = NULL,
    @cNombreGuarderia VARCHAR(200) = NULL,
    @cCURP            VARCHAR(18) = NULL,
    @dFechaIdentificacion DATETIME = NULL,
    @iCveClasificacion INT       = NULL,
    @iConsecutivoGuarderia INT   = NULL,
    @iAnio            INT        = NULL,
    @iConsecutivoGuarderiaXAnio INT = NULL,
    @iCveSala         INT        = NULL,
    @iCveEstatus      INT        = NULL,
    @bMas60Dias       BIT        = 0,
    @iPage            INT        = 0,
    @iPageSize        INT        = 100,
    @cSortColumn varchar(50) = NULL,
    @cSortDirection varchar(4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @cCveDelegacion IN ('09','') SET @cCveDelegacion=NULL;
    IF @iCveClasificacion=0 SET @iCveClasificacion=NULL;
    SET @iPage=CASE WHEN ISNULL(@iPage,0)<0 THEN 0 ELSE ISNULL(@iPage,0) END;
    SET @iPageSize=CASE WHEN ISNULL(@iPageSize,100)<1 THEN 100 WHEN @iPageSize>10000 THEN 10000 ELSE ISNULL(@iPageSize,100) END;
    SET @bMas60Dias=ISNULL(@bMas60Dias,0);
    DECLARE @limite date=DATEADD(DAY,-60,CONVERT(date,GETDATE()));
    DECLARE @orden nvarchar(100)=CASE @cSortColumn
      WHEN 'iCveRAUNotificacion' THEN 'n.iCveRAUNotificacion'
      WHEN 'cDelegacion' THEN 'd.cDelegacion'
      WHEN 'cLocalidad' THEN 'l.cLocalidad'
      WHEN 'cCveEsquema' THEN 'u.cCveEsquema'
      WHEN 'cCveNumeroUnidad' THEN 'u.cCveNumeroUnidad'
      WHEN 'cNombreGuarderia' THEN 'u.cNombreGuarderia'
      WHEN 'cCURP' THEN 'p.cCURP'
      WHEN 'cPrimerApellido' THEN 'p.cPrimerApellido'
      WHEN 'cSegundoApellido' THEN 'p.cSegundoApellido'
      WHEN 'cNombre' THEN 'p.cNombre'
      WHEN 'iConsecutivoNino' THEN 'n.iConsecutivoNino'
      WHEN 'cDescripcionClasificacion' THEN 'c.cDescripcion'
      WHEN 'cDescripcionSala' THEN 's.cDescripcionCorta'
      WHEN 'iAnio' THEN 'n.iAnio'
      WHEN 'dFechaIdentificacion' THEN 'n.dFechaIdentificacion'
      WHEN 'dFechaUltimaActualizacion' THEN 'n.dFechaUltimaActualizacion'
      WHEN 'iConsecutivoGuarderia' THEN 'n.iConsecutivoGuarderia'
      WHEN 'iConsecutivoGuarderiaXAnio' THEN 'n.iConsecutivoGuarderiaXAnio'
      WHEN 'cDescripcionEstatus' THEN 'e.cDescripcion'
      ELSE 'n.dFechaIdentificacion' END;
    DECLARE @direccion nvarchar(4)=CASE WHEN LOWER(@cSortDirection)='asc' THEN 'ASC' ELSE 'DESC' END;
    DECLARE @sql nvarchar(max)=N'
    SELECT
        n.iCveRAUNotificacion,
        n.iCveUnica,
        u.cCveDelegacion,
        ISNULL(d.cDelegacion, '''') AS cDelegacion,
        u.cCveLocalidad,
        ISNULL(l.cLocalidad, '''') AS cLocalidad,
        u.cCveEsquema,
        u.cCveNumeroUnidad,
        ISNULL(u.cNombreGuarderia, '''') AS cNombreGuarderia,
        p.cCURP,
        p.cNombre,
        p.cPrimerApellido,
        p.cSegundoApellido,
        p.cPrimerApellido + '' '' + ISNULL(p.cSegundoApellido, '''') + '' '' + ISNULL(p.cNombre, '''') AS cNombreCompleto,
        n.dFechaIdentificacion,
        n.dFechaUltimaActualizacion,
        DATEDIFF(DAY, n.dFechaIdentificacion, GETDATE()) AS iDiasTranscurridos,
        n.iCveClasificacion,
        c.cDescripcion AS cDescClasificacion,
        c.cDescripcion AS cDescripcionClasificacion,
        n.iCveEstatus,
        e.cDescripcion AS cDescripcionEstatus,
        n.iConsecutivoGuarderia,
        n.iAnio,
        n.iConsecutivoGuarderiaXAnio,
        n.iConsecutivoNino,
        n.iCveSala,
        s.cDescripcionCorta AS cDescSala,
        s.cDescripcionCorta AS cDescripcionSala,
        CASE
            WHEN EXISTS(SELECT 1 FROM RAU_ReporteAtnMedica WHERE iCveRAUNotificacion = n.iCveRAUNotificacion) THEN 1
            ELSE 0
        END AS bRequiereAtencion,
        COUNT(*) OVER() AS iTotalRegistros
    FROM RAU_Notificacion n
    INNER JOIN Unidades u         ON n.iCveUnica = u.iCveUnica
    LEFT  JOIN Persona p          ON n.iCveRegistroPersona = p.iCveRegistroPersona
    LEFT  JOIN CatDelegaciones d  ON u.cCveDelegacion = d.cCveDelegacion
    LEFT  JOIN CatLocalidades l   ON u.cCveDelegacion = l.cCveDelegacion AND u.cCveLocalidad = l.cCveLocalidad
    LEFT  JOIN RAU_CatClasificacion c ON n.iCveClasificacion = c.iCveClasificacion
    LEFT  JOIN RAU_CatEstatus e   ON n.iCveEstatus = e.iCveEstatus
    LEFT  JOIN CatSalas s         ON n.iCveSala = s.iCveSala
    WHERE
        (@cCveDelegacion IS NULL OR u.cCveDelegacion = @cCveDelegacion)
        AND (@cCveLocalidad IS NULL OR u.cCveLocalidad = @cCveLocalidad)
        AND (@cCveEsquema IS NULL OR u.cCveEsquema = @cCveEsquema)
        AND (@cCveNumeroUnidad IS NULL OR u.cCveNumeroUnidad LIKE ''%'' + @cCveNumeroUnidad + ''%'')
        AND (@cNombreGuarderia IS NULL OR u.cNombreGuarderia LIKE ''%'' + @cNombreGuarderia + ''%'')
        AND (@cCURP IS NULL OR p.cCURP LIKE ''%'' + @cCURP + ''%'')
        AND (@dFechaIdentificacion IS NULL OR (n.dFechaIdentificacion >= CAST(@dFechaIdentificacion AS DATE) AND n.dFechaIdentificacion < DATEADD(DAY, 1, CAST(@dFechaIdentificacion AS DATE))))
        AND (@iCveClasificacion IS NULL OR n.iCveClasificacion = @iCveClasificacion)
        AND (@iConsecutivoGuarderia IS NULL OR n.iConsecutivoGuarderia = @iConsecutivoGuarderia)
        AND (@iAnio IS NULL OR n.iAnio = @iAnio)
        AND (@iConsecutivoGuarderiaXAnio IS NULL OR n.iConsecutivoGuarderiaXAnio = @iConsecutivoGuarderiaXAnio)
        AND (@iCveSala IS NULL OR n.iCveSala = @iCveSala)
        AND (
            @iCveEstatus IS NULL
            OR (@iCveEstatus = -1 AND n.iCveEstatus NOT IN (10, 14))
            OR n.iCveEstatus = @iCveEstatus
        )
        AND (
            @bMas60Dias = 0
            OR (
                @bMas60Dias = 1
                AND n.iCveEstatus NOT IN (10, 14)
                AND n.dFechaIdentificacion < @limite
            )
        )
    ORDER BY ' + @orden + N' ' + @direccion + CASE WHEN @orden=N'n.iCveRAUNotificacion' THEN N'' ELSE N', n.iCveRAUNotificacion DESC' END + N'
    OFFSET @iPage * @iPageSize ROWS FETCH NEXT @iPageSize ROWS ONLY OPTION (RECOMPILE);';
    EXEC sys.sp_executesql @sql,
      N'@cCveDelegacion char(2),@cCveLocalidad char(2),@cCveEsquema char(1),@cCveNumeroUnidad varchar(10),@cNombreGuarderia varchar(200),@cCURP varchar(18),@dFechaIdentificacion datetime,@iCveClasificacion int,@iConsecutivoGuarderia int,@iAnio int,@iConsecutivoGuarderiaXAnio int,@iCveSala int,@iCveEstatus int,@bMas60Dias bit,@iPage int,@iPageSize int,@limite date',
      @cCveDelegacion,@cCveLocalidad,@cCveEsquema,@cCveNumeroUnidad,@cNombreGuarderia,@cCURP,@dFechaIdentificacion,@iCveClasificacion,@iConsecutivoGuarderia,@iAnio,@iConsecutivoGuarderiaXAnio,@iCveSala,@iCveEstatus,@bMas60Dias,@iPage,@iPageSize,@limite;
END
GO
