IF DB_ID(N'Stagiaire_project') IS NULL
BEGIN
    CREATE DATABASE [Stagiaire_project];
END;
GO

USE [Stagiaire_project];
GO

IF OBJECT_ID(N'dbo.stagiaire1', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.stagiaire1
    (
        idstg INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_stagiaire1 PRIMARY KEY,
        nom NVARCHAR(150) NOT NULL,
        prenom NVARCHAR(150) NOT NULL,
        daten DATE NULL,
        groupe NVARCHAR(100) NOT NULL,
        moyenne DECIMAL(6,2) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.matiere1', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.matiere1
    (
        idmat INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_matiere1 PRIMARY KEY,
        libelle NVARCHAR(150) NOT NULL,
        coeff DECIMAL(6,2) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.note1', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.note1
    (
        idstg INT NOT NULL,
        idmat INT NOT NULL,
        note DECIMAL(6,2) NOT NULL,
        CONSTRAINT PK_note1 PRIMARY KEY (idstg, idmat),
        CONSTRAINT FK_note1_stagiaire FOREIGN KEY (idstg)
            REFERENCES dbo.stagiaire1(idstg) ON DELETE CASCADE,
        CONSTRAINT FK_note1_matiere FOREIGN KEY (idmat)
            REFERENCES dbo.matiere1(idmat) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.stage_status', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.stage_status
    (
        idstg INT NOT NULL CONSTRAINT PK_stage_status PRIMARY KEY,
        statut NVARCHAR(50) NOT NULL
            CONSTRAINT DF_stage_status_statut DEFAULT N'Recherche de stage',
        date_debut DATE NULL,
        date_fin DATE NULL,
        tuteur NVARCHAR(150) NULL,
        enseignant_encadrant NVARCHAR(150) NULL,
        maitre_stage NVARCHAR(150) NULL,
        encadrant_entreprise NVARCHAR(150) NULL,
        maitre_ecole NVARCHAR(150) NULL,
        lieu_stage NVARCHAR(255) NULL,
        attestation_path NVARCHAR(MAX) NULL,
        CONSTRAINT FK_stage_status_stagiaire FOREIGN KEY (idstg)
            REFERENCES dbo.stagiaire1(idstg) ON DELETE CASCADE
    );
END;
GO
