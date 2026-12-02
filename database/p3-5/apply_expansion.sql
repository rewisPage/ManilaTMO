-- Internal include: caller supplies #P35Catalog and @P35Inserted in a transaction.
-- No UPDATE, DELETE, MERGE, identity reseed or permanent schema changes.
IF @@TRANCOUNT = 0 OR XACT_STATE() <> 1
    THROW 51350, 'P3.5 requires an active committable transaction.', 1;
IF DB_NAME() COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO',N'ManilaTMO_P1A_Verification')
    THROW 51351, 'P3.5 database is not allowlisted.', 1;
IF (SELECT COUNT(*) FROM #P35Catalog) <> 47
    THROW 51352, 'P3.5 requires exactly 47 approved expansion records.', 1;
IF EXISTS (
    SELECT 1 FROM #P35Catalog
    WHERE ViolationCode IS NULL OR ViolationName IS NULL OR ViolationDescription IS NULL
       OR Category IS NULL OR FineAmount IS NULL
       OR DATALENGTH(ViolationCode) NOT BETWEEN 2 AND 40
       OR DATALENGTH(ViolationName) NOT BETWEEN 2 AND 300
       OR DATALENGTH(ViolationDescription) NOT BETWEEN 2 AND 1000
       OR DATALENGTH(Category) NOT BETWEEN 2 AND 120
       OR ViolationCode COLLATE Latin1_General_100_BIN2 LIKE N'%[^A-Z0-9-]%'
       OR LEN(LTRIM(RTRIM(ViolationName)))=0 OR LEN(LTRIM(RTRIM(ViolationDescription)))=0
       OR Category COLLATE Latin1_General_100_BIN2 NOT IN
          (N'Licensing and Permits',N'Traffic Signs and Signals',N'Driving Behavior',N'Vehicle Condition',N'Parking and Road Use')
       OR FineAmount <= 0 OR FineAmount > 9999999999.99 OR FineAmount <> ROUND(FineAmount,2)
       OR DATALENGTH(ViolationCode) <> DATALENGTH(LTRIM(RTRIM(ViolationCode)))
       OR DATALENGTH(ViolationName) <> DATALENGTH(LTRIM(RTRIM(ViolationName)))
       OR DATALENGTH(ViolationDescription) <> DATALENGTH(LTRIM(RTRIM(ViolationDescription)))
       OR DATALENGTH(Category) <> DATALENGTH(LTRIM(RTRIM(Category)))
)
    THROW 51353, 'P3.5 field length, category, code or currency validation failed.', 1;
IF EXISTS (SELECT ViolationCode COLLATE Latin1_General_100_CI_AS_SC FROM #P35Catalog
           GROUP BY ViolationCode COLLATE Latin1_General_100_CI_AS_SC HAVING COUNT(*)>1)
    THROW 51354, 'P3.5 duplicate input code.', 1;

-- Lock candidate keys and gaps until the caller commits or rolls back. Compare
-- exact bytes: case/spacing changes must not silently count as matching reruns.
IF EXISTS (
    SELECT 1 FROM #P35Catalog AS p JOIN dbo.Violations AS v WITH (UPDLOCK,HOLDLOCK)
        ON v.ViolationCode=p.ViolationCode COLLATE Latin1_General_100_CI_AS_SC
    WHERE CONVERT(varbinary(max),CONVERT(nvarchar(max),v.ViolationCode))<>CONVERT(varbinary(max),p.ViolationCode)
       OR CONVERT(varbinary(max),v.ViolationName)<>CONVERT(varbinary(max),p.ViolationName)
       OR CONVERT(varbinary(max),v.ViolationDescription)<>CONVERT(varbinary(max),p.ViolationDescription)
       OR CONVERT(varbinary(max),v.Category)<>CONVERT(varbinary(max),p.Category)
       OR v.FineAmount<>p.FineAmount OR v.IsActive<>1
)
    THROW 51355, 'P3.5 existing code has different data or is inactive; nothing overwritten.', 1;

INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
SELECT CONVERT(varchar(20),p.ViolationCode),p.ViolationName,p.ViolationDescription,p.Category,CONVERT(decimal(12,2),p.FineAmount)
FROM #P35Catalog AS p
WHERE NOT EXISTS (SELECT 1 FROM dbo.Violations AS v WITH (UPDLOCK,HOLDLOCK)
                  WHERE v.ViolationCode=p.ViolationCode COLLATE Latin1_General_100_CI_AS_SC);
SET @P35Inserted=@@ROWCOUNT;

IF (SELECT COUNT(*) FROM #P35Catalog p JOIN dbo.Violations v
    ON v.ViolationCode=p.ViolationCode COLLATE Latin1_General_100_CI_AS_SC)<>47
    THROW 51356, 'P3.5 post-insertion count failed.', 1;
