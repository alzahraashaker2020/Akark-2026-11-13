SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 IF DB_NAME() <> N'AkarakDB250221' THROW 51000,'Unexpected database.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.DocumentTypes WHERE Name=N'البطاقة الشخصية' OR NameEn=N'National ID')
  INSERT dbo.DocumentTypes(Name,NameEn,State) VALUES(N'البطاقة الشخصية',N'National ID',1);
 IF NOT EXISTS(SELECT 1 FROM dbo.DocumentTypes WHERE Name=N'السجل التجاري' OR NameEn=N'Commercial Registration')
  INSERT dbo.DocumentTypes(Name,NameEn,State) VALUES(N'السجل التجاري',N'Commercial Registration',1);
 IF NOT EXISTS(SELECT 1 FROM dbo.DocumentTypes WHERE Name=N'البطاقة الضريبية' OR NameEn=N'Tax Card')
  INSERT dbo.DocumentTypes(Name,NameEn,State) VALUES(N'البطاقة الضريبية',N'Tax Card',1);
 COMMIT;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT > 0 ROLLBACK;
 THROW;
END CATCH;