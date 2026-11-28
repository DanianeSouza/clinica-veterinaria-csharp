-- ============================================================
--  CLÍNICA VETERINÁRIA — SQL Server
--  Compatível com arquitetura 3 camadas em C#
--  InterfaceLayer | BusinessLayer | DataLayer
--  CRUD e lógica feitos exclusivamente em C# (DataLayer)
--  A base de dados contém apenas estrutura básica e dados.
-- ============================================================

USE master;
GO

-- Recria a base de dados se já existir
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'ClinicaVeterinaria')
BEGIN
    ALTER DATABASE ClinicaVeterinaria SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ClinicaVeterinaria;
END
GO

CREATE DATABASE ClinicaVeterinaria
    COLLATE Latin1_General_CI_AI;
GO

USE ClinicaVeterinaria;
GO

-- ============================================================
--  TABELAS
-- ============================================================

-- 1. DONOS
CREATE TABLE Donos (
    NIF        CHAR(9)       NOT NULL,
    Nome       NVARCHAR(100) NOT NULL,
    Contacto   CHAR(9)       NOT NULL,
    CONSTRAINT PK_Donos           PRIMARY KEY (NIF),
    CONSTRAINT CHK_Donos_NIF      CHECK (NIF      LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CONSTRAINT CHK_Donos_Contacto CHECK (Contacto LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
);
GO

-- 2. ANIMAIS
--    ON DELETE NO ACTION: um dono com animais NÃO pode ser eliminado.
--    Requisito do enunciado: "apenas se não tiver animais associados".
CREATE TABLE Animais (
    AnimalID   INT           NOT NULL IDENTITY(1,1),
    Nome       NVARCHAR(100) NOT NULL,
    Especie    NVARCHAR(50)  NOT NULL,
    Raca       NVARCHAR(100)     NULL,
    Peso       DECIMAL(7,2)      NULL,
    DonoNIF    CHAR(9)       NOT NULL,
    Foto       VARBINARY(MAX)    NULL,
    CONSTRAINT PK_Animais      PRIMARY KEY (AnimalID),
    CONSTRAINT FK_Animais_Dono FOREIGN KEY (DonoNIF)
        REFERENCES Donos (NIF)
        ON UPDATE CASCADE
        ON DELETE NO ACTION,
    CONSTRAINT CHK_Animais_Peso CHECK (Peso > 0)
);
GO

-- 3. CONSULTAS
CREATE TABLE Consultas (
    ConsultaID INT           NOT NULL IDENTITY(1,1),
    AnimalID   INT           NOT NULL,
    Data       DATE          NOT NULL,
    Motivo     NVARCHAR(200)     NULL,
    Valor      DECIMAL(8,2)  NOT NULL,
    CONSTRAINT PK_Consultas        PRIMARY KEY (ConsultaID),
    CONSTRAINT FK_Consultas_Animal FOREIGN KEY (AnimalID)
        REFERENCES Animais (AnimalID)
        ON UPDATE CASCADE
        ON DELETE CASCADE,
    CONSTRAINT CHK_Consultas_Valor CHECK (Valor >= 0)
);
GO

-- 4. OBSERVAÇÕES CLÍNICAS
CREATE TABLE ObservacoesClincias (
    ObservacaoID INT           NOT NULL IDENTITY(1,1),
    ConsultaID   INT           NOT NULL,
    Descricao    NVARCHAR(MAX) NOT NULL,
    DataRegisto  DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Obs          PRIMARY KEY (ObservacaoID),
    CONSTRAINT FK_Obs_Consulta FOREIGN KEY (ConsultaID)
        REFERENCES Consultas (ConsultaID)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
GO

-- ============================================================
--  ÍNDICES
-- ============================================================
CREATE NONCLUSTERED INDEX IX_Animais_DonoNIF  ON Animais  (DonoNIF);
CREATE NONCLUSTERED INDEX IX_Consultas_Animal ON Consultas (AnimalID);
CREATE NONCLUSTERED INDEX IX_Consultas_Data   ON Consultas (Data);
GO

-- ============================================================
--  INSERTS — DONOS  (10 registos)
-- ============================================================
INSERT INTO Donos (NIF, Nome, Contacto) VALUES
('123456789', N'João Silva',        '912345678'),
('987654321', N'Maria Santos',      '965432109'),
('456789123', N'Carlos Oliveira',   '934567890'),
('321654987', N'Ana Costa',         '961234567'),
('654321789', N'Pedro Ferreira',    '913456789'),
('741852963', N'Sofia Martins',     '926543210'),
('852963741', N'Rui Pereira',       '937654321'),
('963741852', N'Beatriz Rodrigues', '918765432'),
('159357486', N'Miguel Gomes',      '929876543'),
('357486159', N'Inês Almeida',      '941987654');
GO

-- ============================================================
--  INSERTS — ANIMAIS  (12 registos)
-- ============================================================
INSERT INTO Animais (Nome, Especie, Raca, Peso, DonoNIF) VALUES
(N'Rex',       N'Cão',       N'Labrador',              30.00, '123456789'),
(N'Mimi',      N'Gato',      N'Persa',                  4.00, '987654321'),
(N'Bolt',      N'Cão',       N'Pastor Alemão',          35.00, '456789123'),
(N'Pirocopto', N'Periquito', N'Periquito Australiano',   0.04, '987654321'),
(N'Luna',      N'Gato',      N'Siamês',                  3.50, '321654987'),
(N'Thor',      N'Cão',       N'Golden Retriever',       28.00, '654321789'),
(N'Nemo',      N'Peixe',     N'Peixe-palhaço',           0.01, '741852963'),
(N'Lola',      N'Cão',       N'Beagle',                 12.00, '852963741'),
(N'Simba',     N'Gato',      N'Maine Coon',              6.00, '963741852'),
(N'Tweety',    N'Canário',   N'Canário Belga',           0.02, '159357486'),
(N'Max',       N'Cão',       N'Bulldog Francês',         9.50, '357486159'),
(N'Nina',      N'Coelho',    N'Anão Holandês',           1.20, '123456789');
GO

-- ============================================================
--  INSERTS — CONSULTAS  (13 registos)
--  Rex (AnimalID=1) tem 3 consultas → mais consultas
-- ============================================================
INSERT INTO Consultas (AnimalID, Data, Motivo, Valor) VALUES
(1,  '2026-03-15', N'Vacinação anual',      45.00),
(1,  '2026-01-10', N'Exame de rotina',      30.00),
(1,  '2025-11-22', N'Tratamento de ferida', 30.00),
(2,  '2026-03-18', N'Check-up',             35.00),
(2,  '2025-12-05', N'Castração',           150.00),
(3,  '2026-03-20', N'Desparasitação',       25.00),
(3,  '2026-02-14', N'Vacinação múltipla',   55.00),
(4,  '2026-04-01', N'Controlo de peso',     20.00),
(5,  '2026-03-28', N'Vacinação anual',      40.00),
(6,  '2026-04-05', N'Exame ocular',         50.00),
(8,  '2026-04-10', N'Limpeza de dentes',    60.00),
(9,  '2026-04-12', N'Check-up geral',       35.00),
(11, '2026-04-15', N'Dermatite alérgica',   75.00);
GO

-- ============================================================
--  INSERTS — OBSERVAÇÕES CLÍNICAS  (10 registos)
-- ============================================================
INSERT INTO ObservacoesClincias (ConsultaID, Descricao) VALUES
(1,  N'Animal apresentou reação leve à vacina. Observar 24h.'),
(2,  N'Exame sem alterações. Peso dentro do parâmetro ideal.'),
(3,  N'Ferida limpa e suturada. Antibiótico prescrito por 7 dias.'),
(4,  N'Pelagem em bom estado. Sem parasitas detetados.'),
(5,  N'Cirurgia bem sucedida. Repouso de 10 dias recomendado.'),
(6,  N'Desparasitação interna e externa realizada com sucesso.'),
(7,  N'Vacinas em dia. Próxima vacinação agendada para 2027.'),
(8,  N'Peso estável. Dieta equilibrada mantida pelo dono.'),
(9,  N'Sem alterações detetadas. Animal saudável.'),
(10, N'Cristalino com ligeira opacidade. Monitorizar trimestralmente.');
GO

-- ============================================================
--  VERIFICAÇÃO FINAL
-- ============================================================
SELECT 'Donos'               AS Tabela, COUNT(*) AS Total FROM Donos               UNION ALL
SELECT 'Animais',                        COUNT(*)          FROM Animais             UNION ALL
SELECT 'Consultas',                      COUNT(*)          FROM Consultas           UNION ALL
SELECT 'ObservacoesClincias',            COUNT(*)          FROM ObservacoesClincias;
GO
