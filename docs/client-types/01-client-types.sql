-- Apply only this migration, not all historical pending migrations.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF DB_NAME() <> N'AkarakDB250221'
        THROW 51000, 'Unexpected database. Select AkarakDB250221 first.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261101120000_ClientTypes')
    BEGIN
        IF OBJECT_ID(N'dbo.ClientTypes') IS NOT NULL
            THROW 51001, 'ClientTypes already exists without this migration. Inspect before applying.', 1;
        CREATE TABLE dbo.ClientTypes (
            Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientTypes PRIMARY KEY,
            Name nvarchar(100) NOT NULL,
            NameEn nvarchar(100) NOT NULL,
            State bit NOT NULL,
            CONSTRAINT CK_ClientTypes_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0),
            CONSTRAINT CK_ClientTypes_NameEn CHECK (LEN(LTRIM(RTRIM(NameEn))) > 0)
        );
        CREATE UNIQUE INDEX IX_ClientTypes_Name ON dbo.ClientTypes(Name);
        CREATE UNIQUE INDEX IX_ClientTypes_NameEn ON dbo.ClientTypes(NameEn);
        INSERT dbo.__EFMigrationsHistory(MigrationId, ProductVersion)
        VALUES(N'20261101120000_ClientTypes', N'5.0.3');
    END;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
