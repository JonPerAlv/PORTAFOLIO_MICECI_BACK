CREATE OR ALTER PROCEDURE [dbo].[BR_Censo_Insertar]
    @p_iCveBroteGeneral INT,
    @p_iCveRegistroPersona INT = NULL,
    @p_cCURP VARCHAR(18) = NULL,
    @p_iCveTipoPersona INT = NULL,
    @p_iCveSala INT = NULL,
    @p_iCveTipoManejo INT = NULL,
    @p_iCveTipoMuestra INT = NULL,
    @p_iAniosAlCenso INT = NULL,
    @p_iMesesAlCenso INT = NULL,
    @p_cNSS VARCHAR(11) = NULL,
    @p_cDescPuesto VARCHAR(100) = NULL,
    @p_cOtraTipoMuestra VARCHAR(100) = NULL,
    @p_cResultadoLaboratorio VARCHAR(255) = NULL,
    @p_cDiagnosticoFinal VARCHAR(500) = NULL,
    @p_cObservaciones VARCHAR(MAX) = NULL,
    @p_dFechaInicioSintomas DATETIME = NULL,
    @p_dFechaAtencionMedica DATETIME = NULL,
    @p_bTomoMuestra BIT = NULL,
    @p_dFechaMuestra DATETIME = NULL,
    @p_bReingresoGuarderia BIT = NULL,
    @p_dFechaReingresoGuarderia DATETIME = NULL,
    @p_bDefuncion BIT = NULL,
    @p_dFechaDefuncion DATETIME = NULL,
    @p_iCveEstatusCenso INT = NULL,
    @p_bHospSecSalIMSS BIT = NULL,
    @p_cHospSecSalIMSS VARCHAR(255) = NULL,
    @p_bHospSecSalPriv BIT = NULL,
    @p_cHospSecSalPriv VARCHAR(255) = NULL,
    @p_bHospSecSalOtro BIT = NULL,
    @p_cHospSecSalOtro VARCHAR(255) = NULL,
    @p_dHospFechaIngreso DATETIME = NULL,
    @p_dHospFechaEgreso DATETIME = NULL,
    @p_iCveDiagnosticoUnificado INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @p_iCveEstatusCenso IS NULL OR NOT EXISTS (
        SELECT 1 FROM dbo.BR_CatCensoEstatus WHERE iCveEstatusCenso=@p_iCveEstatusCenso)
        THROW 50001, 'El Estatus Diagnóstico es obligatorio y debe existir en el catálogo.', 1;


    DECLARE @v_iCveUnica INT, @v_iCveBroteGuarderia INT;
    SELECT @v_iCveUnica = iCveUnica, @v_iCveBroteGuarderia = iCveBroteGuarderia 
    FROM dbo.BR_Registro WHERE iCveBroteGeneral = @p_iCveBroteGeneral;

    IF @p_iCveRegistroPersona IS NULL AND @p_cCURP IS NOT NULL
    BEGIN
        SELECT TOP 1 @p_iCveRegistroPersona = iCveRegistroPersona FROM dbo.Persona WHERE cCURP = @p_cCURP;
    END

    IF @p_iCveRegistroPersona IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.BR_Censo WHERE iCveBroteGeneral = @p_iCveBroteGeneral AND iCveRegistroPersona = @p_iCveRegistroPersona)
    BEGIN
        SELECT -1 AS ScopeIdentity, 'La persona ya existe registrada en el censo de este brote.' AS Mensaje;
        RETURN;
    END

    INSERT INTO dbo.BR_Censo (
        iCveBroteGeneral,
        iCveUnica,
        iCveBroteGuarderia,
        iCveRegistroPersona,
        cCURP,
        iCveTipoPersona,
        iCveSala,
        iCveTipoManejo,
        iCveTipoMuestra,
        iAniosAlCenso,
        iMesesAlCenso,
        cNSS,
        cDescPuesto,
        cOtraTipoMuestra,
        cResultadoLaboratorio,
        cDiagnosticoFinal,
        cObservaciones,
        dFechaInicioSintomas,
        dFechaAtencionMedica,
        bTomoMuestra,
        dFechaMuestra,
        bReingresoGuarderia,
        dFechaReingresoGuarderia,
        bDefuncion,
        dFechaDefuncion,
        iCveEstatusCenso,
        bHospSecSalIMSS,
        cHospSecSalIMSS,
        bHospSecSalPriv,
        cHospSecSalPriv,
        bHospSecSalOtro,
        cHospSecSalOtro,
        dHospFechaIngreso,
        dHospFechaEgreso,
        iCveDiagnosticoUnificado,
        dFechaRegistro
    )
    VALUES (
        @p_iCveBroteGeneral,
        @v_iCveUnica,
        @v_iCveBroteGuarderia,
        @p_iCveRegistroPersona,
        @p_cCURP,
        @p_iCveTipoPersona,
        @p_iCveSala,
        @p_iCveTipoManejo,
        @p_iCveTipoMuestra,
        @p_iAniosAlCenso,
        @p_iMesesAlCenso,
        @p_cNSS,
        @p_cDescPuesto,
        @p_cOtraTipoMuestra,
        @p_cResultadoLaboratorio,
        @p_cDiagnosticoFinal,
        @p_cObservaciones,
        @p_dFechaInicioSintomas,
        @p_dFechaAtencionMedica,
        ISNULL(@p_bTomoMuestra, 0),
        @p_dFechaMuestra,
        ISNULL(@p_bReingresoGuarderia, 0),
        @p_dFechaReingresoGuarderia,
        ISNULL(@p_bDefuncion, 0),
        @p_dFechaDefuncion,
        ISNULL(@p_iCveEstatusCenso, 1),
        ISNULL(@p_bHospSecSalIMSS, 0),
        @p_cHospSecSalIMSS,
        ISNULL(@p_bHospSecSalPriv, 0),
        @p_cHospSecSalPriv,
        ISNULL(@p_bHospSecSalOtro, 0),
        @p_cHospSecSalOtro,
        @p_dHospFechaIngreso,
        @p_dHospFechaEgreso,
        @p_iCveDiagnosticoUnificado,
        GETDATE()
    );
END
GO
