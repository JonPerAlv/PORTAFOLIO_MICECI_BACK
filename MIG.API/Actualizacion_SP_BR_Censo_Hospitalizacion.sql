-- ============================================================================
-- SCRIPT DE ACTUALIZACIÓN DE STORED PROCEDURES DE CENSO DE BROTES (BR)
-- Módulo: Vigilancia Epidemiológica / Brotes (BR)
-- Descripción: Garantiza la persistencia y lectura de los campos de hospitalización:
--              dHospFechaIngreso, dHospFechaEgreso, bHospSecSalIMSS, cHospSecSalIMSS,
--              bHospSecSalPriv, cHospSecSalPriv, bHospSecSalOtro, cHospSecSalOtro.
-- Fecha: 2026-09-08
-- ============================================================================

USE [MIG_DB] -- Ajustar según el nombre exacto de la BD en producción/QA
GO

-- 1. ACTUALIZAR BR_Censo_Actualizar
IF OBJECT_ID('dbo.BR_Censo_Actualizar', 'P') IS NOT NULL
BEGIN
    EXEC('
    ALTER PROCEDURE [dbo].[BR_Censo_Actualizar]
        @p_iCveCenso INT,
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
        @p_iCvePatologia INT = NULL,
        @p_bHospSecSalIMSS BIT = NULL,
        @p_cHospSecSalIMSS VARCHAR(255) = NULL,
        @p_bHospSecSalPriv BIT = NULL,
        @p_cHospSecSalPriv VARCHAR(255) = NULL,
        @p_bHospSecSalOtro BIT = NULL,
        @p_cHospSecSalOtro VARCHAR(255) = NULL,
        @p_dHospFechaIngreso DATETIME = NULL,
        @p_dHospFechaEgreso DATETIME = NULL
    AS
    BEGIN
        SET NOCOUNT ON;

        UPDATE dbo.BR_Censo
        SET 
            iCveRegistroPersona = ISNULL(@p_iCveRegistroPersona, iCveRegistroPersona),
            cCURP = ISNULL(@p_cCURP, cCURP),
            iCveTipoPersona = ISNULL(@p_iCveTipoPersona, iCveTipoPersona),
            iCveSala = @p_iCveSala,
            iCveTipoManejo = @p_iCveTipoManejo,
            iCveTipoMuestra = @p_iCveTipoMuestra,
            iAniosAlCenso = @p_iAniosAlCenso,
            iMesesAlCenso = @p_iMesesAlCenso,
            cNSS = @p_cNSS,
            cDescPuesto = @p_cDescPuesto,
            cOtraTipoMuestra = @p_cOtraTipoMuestra,
            cResultadoLaboratorio = @p_cResultadoLaboratorio,
            cDiagnosticoFinal = @p_cDiagnosticoFinal,
            cObservaciones = @p_cObservaciones,
            dFechaInicioSintomas = @p_dFechaInicioSintomas,
            dFechaAtencionMedica = @p_dFechaAtencionMedica,
            bTomoMuestra = ISNULL(@p_bTomoMuestra, 0),
            dFechaMuestra = @p_dFechaMuestra,
            bReingresoGuarderia = ISNULL(@p_bReingresoGuarderia, 0),
            dFechaReingresoGuarderia = @p_dFechaReingresoGuarderia,
            bDefuncion = ISNULL(@p_bDefuncion, 0),
            dFechaDefuncion = @p_dFechaDefuncion,
            iCveEstatusCenso = ISNULL(@p_iCveEstatusCenso, iCveEstatusCenso),
            bHospSecSalIMSS = ISNULL(@p_bHospSecSalIMSS, 0),
            cHospSecSalIMSS = @p_cHospSecSalIMSS,
            bHospSecSalPriv = ISNULL(@p_bHospSecSalPriv, 0),
            cHospSecSalPriv = @p_cHospSecSalPriv,
            bHospSecSalOtro = ISNULL(@p_bHospSecSalOtro, 0),
            cHospSecSalOtro = @p_cHospSecSalOtro,
            dHospFechaIngreso = @p_dHospFechaIngreso,
            dHospFechaEgreso = @p_dHospFechaEgreso,
            dFechaUltimaActualizacion = GETDATE()
        WHERE iCveCenso = @p_iCveCenso;
    END
    ');
END
GO

-- 2. ACTUALIZAR BR_Censo_Insertar
IF OBJECT_ID('dbo.BR_Censo_Insertar', 'P') IS NOT NULL
BEGIN
    EXEC('
    ALTER PROCEDURE [dbo].[BR_Censo_Insertar]
        @p_iCveBroteGeneral INT,
        @p_iCveRegistroPersona INT,
        @p_cCURP VARCHAR(18) = NULL,
        @p_iCveTipoPersona INT = 1,
        @p_iCveSala INT = NULL,
        @p_iCveTipoManejo INT = NULL,
        @p_iCveTipoMuestra INT = NULL,
        @p_iAniosAlCenso INT = 0,
        @p_iMesesAlCenso INT = 0,
        @p_cNSS VARCHAR(11) = NULL,
        @p_cDescPuesto VARCHAR(100) = NULL,
        @p_cOtraTipoMuestra VARCHAR(100) = NULL,
        @p_cResultadoLaboratorio VARCHAR(255) = NULL,
        @p_cDiagnosticoFinal VARCHAR(500) = NULL,
        @p_cObservaciones VARCHAR(MAX) = NULL,
        @p_dFechaInicioSintomas DATETIME = NULL,
        @p_dFechaAtencionMedica DATETIME = NULL,
        @p_bTomoMuestra BIT = 0,
        @p_dFechaMuestra DATETIME = NULL,
        @p_bReingresoGuarderia BIT = 0,
        @p_dFechaReingresoGuarderia DATETIME = NULL,
        @p_bDefuncion BIT = 0,
        @p_dFechaDefuncion DATETIME = NULL,
        @p_iCveEstatusCenso INT = 1,
        @p_iCvePatologia INT = NULL,
        @p_bHospSecSalIMSS BIT = 0,
        @p_cHospSecSalIMSS VARCHAR(255) = NULL,
        @p_bHospSecSalPriv BIT = 0,
        @p_cHospSecSalPriv VARCHAR(255) = NULL,
        @p_bHospSecSalOtro BIT = 0,
        @p_cHospSecSalOtro VARCHAR(255) = NULL,
        @p_dHospFechaIngreso DATETIME = NULL,
        @p_dHospFechaEgreso DATETIME = NULL
    AS
    BEGIN
        SET NOCOUNT ON;

        INSERT INTO dbo.BR_Censo (
            iCveBroteGeneral,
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
            dFechaRegistro
        )
        VALUES (
            @p_iCveBroteGeneral,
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
            GETDATE()
        );
    END
    ');
END
GO

-- 3. ACTUALIZAR BR_Censo_ConsultarDetalle
IF OBJECT_ID('dbo.BR_Censo_ConsultarDetalle', 'P') IS NOT NULL
BEGIN
    EXEC('
    ALTER PROCEDURE [dbo].[BR_Censo_ConsultarDetalle]
        @p_iCveCenso INT
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT 
            c.iCveCenso,
            c.iCveUnica,
            c.iCveBroteGuarderia,
            c.iCveTipoPersona,
            tp.cDescTipoPersona,
            c.iCveSala,
            c.iCveTipoManejo,
            c.iCveTipoMuestra,
            c.iAniosAlCenso,
            c.iMesesAlCenso,
            c.iCveRegistroPersona,
            c.cCURP,
            p.cNombre,
            p.cPrimerApellido,
            p.cSegundoApellido,
            (ISNULL(p.cNombre, '''') + '' '' + ISNULL(p.cPrimerApellido, '''') + '' '' + ISNULL(p.cSegundoApellido, '''')) AS cNombreCompleto,
            c.cNSS,
            c.cDescPuesto,
            c.cOtraTipoMuestra,
            c.cResultadoLaboratorio,
            c.cDiagnosticoFinal,
            c.cObservaciones,
            c.dFechaInicioSintomas,
            c.dFechaAtencionMedica,
            c.dFechaMuestra,
            c.dFechaReingresoGuarderia,
            c.dFechaDefuncion,
            c.bTomoMuestra,
            c.bReingresoGuarderia,
            c.bDefuncion,
            c.bHospSecSalIMSS,
            c.cHospSecSalIMSS,
            c.bHospSecSalPriv,
            c.cHospSecSalPriv,
            c.bHospSecSalOtro,
            c.cHospSecSalOtro,
            c.dHospFechaIngreso,
            c.dHospFechaEgreso,
            c.dFechaRegistro,
            c.dFechaUltimaActualizacion,
            c.iCveEstatusCenso AS iCveEstatus
        FROM dbo.BR_Censo c WITH (NOLOCK)
        LEFT JOIN dbo.Persona p WITH (NOLOCK) ON c.iCveRegistroPersona = p.iCveRegistroPersona
        LEFT JOIN dbo.BR_CatTipoPersona tp WITH (NOLOCK) ON c.iCveTipoPersona = tp.iCveTipoPersona
        WHERE c.iCveCenso = @p_iCveCenso;
    END
    ');
END
GO
