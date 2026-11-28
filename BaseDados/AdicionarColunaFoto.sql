-- ============================================================
--  Adiciona a coluna Foto (imagem do animal) à tabela Animais.
--  A imagem é guardada DENTRO da base de dados (VARBINARY).
--  Correr UMA vez sobre a base de dados ClinicaVeterinaria já existente.
-- ============================================================

USE ClinicaVeterinaria;
GO

IF COL_LENGTH('Animais', 'Foto') IS NULL
BEGIN
    ALTER TABLE Animais ADD Foto VARBINARY(MAX) NULL;
END
GO
