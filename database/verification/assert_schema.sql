-- Include after expected_schema.sql and expected_indexes_and_guards.sql.
-- SchemaStage is BASE (base or complete, never partial) or COMPLETE.
-- Read-only catalog inspection plus session-local table variables; no schema or row changes.
IF N'$(SchemaStage)' NOT IN (N'BASE', N'COMPLETE')
    THROW 51010, 'Unknown metadata verification stage.', 1;
IF DB_ID() <= 4 OR DB_NAME() COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification')
    THROW 51011, 'Metadata verification refuses an unexpected database context.', 1;
IF CONVERT(sysname, DATABASEPROPERTYEX(DB_NAME(), 'Collation')) <> N'Latin1_General_100_CI_AS_SC'
    THROW 51012, 'Database collation mismatch.', 1;

DECLARE @ActualColumns TABLE
(
    TableName sysname, Ordinal int, ColumnName sysname, TypeDeclaration nvarchar(40),
    IsNullable bit, IsIdentity bit, CollationName sysname NULL
);
INSERT @ActualColumns
SELECT t.name, c.column_id, c.name,
    CASE WHEN ty.name IN (N'nvarchar', N'nchar') THEN ty.name + N'(' + CONVERT(nvarchar(10), c.max_length / 2) + N')'
         WHEN ty.name IN (N'varchar', N'char') THEN ty.name + N'(' + CONVERT(nvarchar(10), c.max_length) + N')'
         WHEN ty.name = N'decimal' THEN ty.name + N'(' + CONVERT(nvarchar(10), c.precision) + N',' + CONVERT(nvarchar(10), c.scale) + N')'
         WHEN ty.name = N'datetime2' THEN ty.name + N'(' + CONVERT(nvarchar(10), c.scale) + N')'
         ELSE ty.name END,
    c.is_nullable, c.is_identity, c.collation_name
FROM sys.tables AS t
JOIN sys.columns AS c ON c.object_id = t.object_id
JOIN sys.types AS ty ON ty.user_type_id = c.user_type_id
WHERE t.is_ms_shipped = 0;

IF EXISTS (SELECT * FROM @ExpectedColumns EXCEPT SELECT * FROM @ActualColumns)
 OR EXISTS (SELECT * FROM @ActualColumns EXCEPT SELECT * FROM @ExpectedColumns)
 OR (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) <> 10
 OR EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0 AND schema_id <> SCHEMA_ID(N'dbo'))
    THROW 51013, 'Tables or column definitions differ from the approved ten-table dictionary.', 1;
IF EXISTS
(
    SELECT 1 FROM sys.columns AS c JOIN sys.tables AS t ON t.object_id = c.object_id
    WHERE t.is_ms_shipped = 0
      AND (c.is_computed = 1 OR c.is_sparse = 1 OR c.is_rowguidcol = 1 OR c.is_filestream = 1
        OR c.generated_always_type <> 0 OR c.encryption_type IS NOT NULL
        OR c.user_type_id <> c.system_type_id)
)
 OR EXISTS
(
    SELECT 1 FROM sys.identity_columns AS c JOIN sys.tables AS t ON t.object_id = c.object_id
    WHERE t.is_ms_shipped = 0
      AND (CONVERT(bigint, c.seed_value) <> 1 OR CONVERT(bigint, c.increment_value) <> 1 OR c.is_not_for_replication = 1)
)
 OR EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0 AND (temporal_type <> 0 OR is_memory_optimized = 1))
    THROW 51014, 'Unexpected column, identity, temporal, or memory-optimized metadata.', 1;

DECLARE @ActualIndexKeys TABLE (ObjectID int, IndexID int, KeyColumns nvarchar(max));
INSERT @ActualIndexKeys
SELECT ic.object_id, ic.index_id,
    STRING_AGG(CONVERT(nvarchar(max), c.name + CASE WHEN ic.is_descending_key = 1 THEN N' DESC' ELSE N'' END), N',')
        WITHIN GROUP (ORDER BY ic.key_ordinal)
FROM sys.index_columns AS ic
JOIN sys.columns AS c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
JOIN sys.tables AS t ON t.object_id = ic.object_id
WHERE t.is_ms_shipped = 0 AND ic.key_ordinal > 0 AND ic.is_included_column = 0
GROUP BY ic.object_id, ic.index_id;

DECLARE @ActualKeys TABLE (TableName sysname, ConstraintName sysname, Kind char(2), KeyColumns nvarchar(200), IndexType tinyint);
INSERT @ActualKeys
SELECT t.name, kc.name, kc.type, k.KeyColumns, i.type
FROM sys.key_constraints AS kc
JOIN sys.tables AS t ON t.object_id = kc.parent_object_id
JOIN sys.indexes AS i ON i.object_id = t.object_id AND i.index_id = kc.unique_index_id
JOIN @ActualIndexKeys AS k ON k.ObjectID = i.object_id AND k.IndexID = i.index_id
WHERE t.is_ms_shipped = 0;
IF EXISTS (SELECT * FROM @ExpectedKeys EXCEPT SELECT * FROM @ActualKeys)
 OR EXISTS (SELECT * FROM @ActualKeys EXCEPT SELECT * FROM @ExpectedKeys)
    THROW 51015, 'Primary or unique key definitions differ from the contract (10 PKs / 11 UQs).', 1;
IF EXISTS
(
    SELECT 1 FROM sys.indexes AS i JOIN sys.tables AS t ON t.object_id = i.object_id
    WHERE t.is_ms_shipped = 0 AND
        (i.is_disabled = 1 OR i.is_hypothetical = 1 OR i.has_filter = 1 OR i.ignore_dup_key = 1
        OR i.type NOT IN (1,2) OR (i.is_primary_key = 0 AND i.is_unique_constraint = 0 AND i.is_unique = 1))
)
 OR EXISTS
(
    SELECT 1 FROM sys.index_columns AS ic JOIN sys.tables AS t ON t.object_id = ic.object_id
    WHERE t.is_ms_shipped = 0 AND ic.is_included_column = 1
)
    THROW 51016, 'Unexpected disabled, filtered, included-column, or unsupported index definition.', 1;

DECLARE @ActualForeignKeys TABLE (TableName sysname, ConstraintName sysname, ColumnName sysname, ReferencedTable sysname, ReferencedColumn sysname);
INSERT @ActualForeignKeys
SELECT t.name, fk.name, c.name, rt.name, rc.name
FROM sys.foreign_keys AS fk
JOIN sys.tables AS t ON t.object_id = fk.parent_object_id
JOIN sys.tables AS rt ON rt.object_id = fk.referenced_object_id
JOIN sys.foreign_key_columns AS fc ON fc.constraint_object_id = fk.object_id
JOIN sys.columns AS c ON c.object_id = fc.parent_object_id AND c.column_id = fc.parent_column_id
JOIN sys.columns AS rc ON rc.object_id = fc.referenced_object_id AND rc.column_id = fc.referenced_column_id
WHERE t.is_ms_shipped = 0;
IF EXISTS (SELECT * FROM @ExpectedForeignKeys EXCEPT SELECT * FROM @ActualForeignKeys)
 OR EXISTS (SELECT * FROM @ActualForeignKeys EXCEPT SELECT * FROM @ExpectedForeignKeys)
 OR (SELECT COUNT(*) FROM sys.foreign_keys AS fk JOIN sys.tables AS t ON t.object_id = fk.parent_object_id WHERE t.is_ms_shipped = 0) <> 13
 OR EXISTS
(
    SELECT 1 FROM sys.foreign_keys AS fk JOIN sys.tables AS t ON t.object_id = fk.parent_object_id
    WHERE t.is_ms_shipped = 0 AND
        (fk.is_disabled = 1 OR fk.is_not_trusted = 1 OR fk.is_not_for_replication = 1
        OR fk.delete_referential_action <> 0 OR fk.update_referential_action <> 0
        OR OBJECT_SCHEMA_NAME(fk.referenced_object_id) <> N'dbo')
)
    THROW 51017, 'Foreign keys differ from the 13 trusted NO ACTION references.', 1;

-- SQL Server adds parentheses around scalar constants in catalog definitions.
-- Canonicalize only insignificant SQL whitespace, keyword case, numeric-literal
-- parentheses, and redundant enclosing parentheses. Quoted strings and Boolean
-- grouping are preserved, so changed LIKE patterns or AND/OR grouping do not pass.
DECLARE @Definitions TABLE
(
    DefinitionID int IDENTITY(1,1), Expected bit, Kind char(2), TableName sysname,
    ConstraintName sysname, ColumnName sysname NULL, Definition nvarchar(max), Canonical nvarchar(max) NULL
);
INSERT @Definitions (Expected, Kind, TableName, ConstraintName, ColumnName, Definition)
SELECT 1, 'CK', TableName, ConstraintName, NULL, Definition FROM @ExpectedChecks
UNION ALL SELECT 1, 'DF', TableName, ConstraintName, ColumnName, Definition FROM @ExpectedDefaults
UNION ALL
SELECT 0, 'CK', t.name, c.name, NULL, c.definition
FROM sys.check_constraints AS c JOIN sys.tables AS t ON t.object_id = c.parent_object_id WHERE t.is_ms_shipped = 0
UNION ALL
SELECT 0, 'DF', t.name, d.name, c.name, d.definition
FROM sys.default_constraints AS d JOIN sys.tables AS t ON t.object_id = d.parent_object_id
JOIN sys.columns AS c ON c.object_id = d.parent_object_id AND c.column_id = d.parent_column_id
WHERE t.is_ms_shipped = 0;

DECLARE @DefinitionID int, @Definition nvarchar(max), @Canonical nvarchar(max),
    @Position int, @Character nchar(1), @Quoted bit, @Closing int, @Numeric nvarchar(max),
    @Depth int, @FullyEnclosed bit;
DECLARE DefinitionCursor CURSOR LOCAL FAST_FORWARD FOR SELECT DefinitionID, Definition FROM @Definitions;
OPEN DefinitionCursor;
FETCH NEXT FROM DefinitionCursor INTO @DefinitionID, @Definition;
WHILE @@FETCH_STATUS = 0
BEGIN
    SELECT @Canonical = N'', @Position = 1, @Quoted = 0;
    WHILE @Position <= LEN(@Definition)
    BEGIN
        SET @Character = SUBSTRING(@Definition, @Position, 1);
        IF @Character = N''''
        BEGIN
            SET @Canonical += @Character;
            IF @Quoted = 1 AND SUBSTRING(@Definition, @Position + 1, 1) = N''''
            BEGIN
                SET @Canonical += N'''';
                SET @Position += 2;
                CONTINUE;
            END;
            SET @Quoted = CASE WHEN @Quoted = 1 THEN 0 ELSE 1 END;
        END
        ELSE IF @Quoted = 1
            SET @Canonical += @Character;
        ELSE IF @Character = N'('
        BEGIN
            SET @Closing = CHARINDEX(N')', @Definition, @Position + 1);
            SET @Numeric = CASE WHEN @Closing > @Position + 1 THEN SUBSTRING(@Definition, @Position + 1, @Closing - @Position - 1) ELSE N'' END;
            IF LEN(@Numeric) > 0 AND @Numeric COLLATE Latin1_General_100_BIN2 NOT LIKE N'%[^0-9]%'
            BEGIN
                SET @Canonical += @Numeric;
                SET @Position = @Closing + 1;
                CONTINUE;
            END;
            SET @Canonical += @Character;
        END
        ELSE IF @Character NOT IN (N' ', NCHAR(9), NCHAR(10), NCHAR(13))
            SET @Canonical += UPPER(@Character);
        SET @Position += 1;
    END;
    WHILE LEFT(@Canonical, 1) = N'(' AND RIGHT(@Canonical, 1) = N')'
    BEGIN
        SELECT @Position = 1, @Depth = 0, @Quoted = 0, @FullyEnclosed = 1;
        WHILE @Position <= LEN(@Canonical)
        BEGIN
            SET @Character = SUBSTRING(@Canonical, @Position, 1);
            IF @Character = N''''
            BEGIN
                IF @Quoted = 1 AND SUBSTRING(@Canonical, @Position + 1, 1) = N''''
                BEGIN
                    SET @Position += 2;
                    CONTINUE;
                END;
                SET @Quoted = CASE WHEN @Quoted = 1 THEN 0 ELSE 1 END;
            END
            ELSE IF @Quoted = 0
            BEGIN
                IF @Character = N'(' SET @Depth += 1;
                IF @Character = N')' SET @Depth -= 1;
                IF @Depth = 0 AND @Position < LEN(@Canonical)
                BEGIN
                    SET @FullyEnclosed = 0;
                    BREAK;
                END;
            END;
            SET @Position += 1;
        END;
        IF @FullyEnclosed = 0 BREAK;
        SET @Canonical = SUBSTRING(@Canonical, 2, LEN(@Canonical) - 2);
    END;
    UPDATE @Definitions SET Canonical = @Canonical WHERE DefinitionID = @DefinitionID;
    FETCH NEXT FROM DefinitionCursor INTO @DefinitionID, @Definition;
END;
CLOSE DefinitionCursor;
DEALLOCATE DefinitionCursor;

IF EXISTS
(
    SELECT Kind, TableName, ConstraintName, ColumnName, Canonical COLLATE Latin1_General_100_BIN2 FROM @Definitions WHERE Expected = 1
    EXCEPT SELECT Kind, TableName, ConstraintName, ColumnName, Canonical COLLATE Latin1_General_100_BIN2 FROM @Definitions WHERE Expected = 0
)
 OR EXISTS
(
    SELECT Kind, TableName, ConstraintName, ColumnName, Canonical COLLATE Latin1_General_100_BIN2 FROM @Definitions WHERE Expected = 0
    EXCEPT SELECT Kind, TableName, ConstraintName, ColumnName, Canonical COLLATE Latin1_General_100_BIN2 FROM @Definitions WHERE Expected = 1
)
 OR EXISTS
(
    SELECT 1 FROM sys.check_constraints AS c JOIN sys.tables AS t ON t.object_id = c.parent_object_id
    WHERE t.is_ms_shipped = 0 AND (c.is_disabled = 1 OR c.is_not_trusted = 1 OR c.is_not_for_replication = 1)
)
BEGIN
    SELECT e.ConstraintName, e.Canonical AS ExpectedDefinition, a.Canonical AS ActualDefinition
    FROM @Definitions AS e LEFT JOIN @Definitions AS a
      ON a.Expected = 0 AND a.Kind = e.Kind AND a.TableName = e.TableName
      AND a.ConstraintName = e.ConstraintName
    WHERE e.Expected = 1 AND (a.DefinitionID IS NULL OR
      e.Canonical COLLATE Latin1_General_100_BIN2 <> a.Canonical COLLATE Latin1_General_100_BIN2);
    THROW 51018, 'CHECK/default definitions or trusted/enabled state differ from the contract.', 1;
END;

DECLARE @ActualIndexes TABLE (TableName sysname, IndexName sysname, KeyColumns nvarchar(200));
INSERT @ActualIndexes
SELECT t.name, i.name, k.KeyColumns
FROM sys.indexes AS i JOIN sys.tables AS t ON t.object_id = i.object_id
JOIN @ActualIndexKeys AS k ON k.ObjectID = i.object_id AND k.IndexID = i.index_id
WHERE t.is_ms_shipped = 0 AND i.is_primary_key = 0 AND i.is_unique_constraint = 0;
DECLARE @ActualGuards TABLE (TableName sysname, TriggerName sysname, Events varchar(30), IsInsteadOf bit, Definition nvarchar(max));
INSERT @ActualGuards
SELECT t.name, tr.name, ev.Events, tr.is_instead_of_trigger, REPLACE(m.definition, NCHAR(13), N'')
FROM sys.triggers AS tr JOIN sys.tables AS t ON t.object_id = tr.parent_id
JOIN sys.sql_modules AS m ON m.object_id = tr.object_id
OUTER APPLY
(
    SELECT STRING_AGG(CONVERT(varchar(max), te.type_desc), ',') WITHIN GROUP (ORDER BY te.type_desc) AS Events
    FROM sys.trigger_events AS te WHERE te.object_id = tr.object_id
) AS ev
WHERE t.is_ms_shipped = 0;
DECLARE @HasExtensions bit = CASE WHEN EXISTS (SELECT 1 FROM @ActualIndexes) OR EXISTS (SELECT 1 FROM @ActualGuards) THEN 1 ELSE 0 END;
IF @HasExtensions = 1 OR N'$(SchemaStage)' = N'COMPLETE'
BEGIN
    IF EXISTS (SELECT * FROM @ExpectedIndexes EXCEPT SELECT * FROM @ActualIndexes)
     OR EXISTS (SELECT * FROM @ActualIndexes EXCEPT SELECT * FROM @ExpectedIndexes)
     OR EXISTS
     (
         SELECT TableName, TriggerName, Events, IsInsteadOf, REPLACE(Definition, NCHAR(13), N'') COLLATE Latin1_General_100_BIN2 FROM @ExpectedGuards
         EXCEPT SELECT TableName, TriggerName, Events, IsInsteadOf, Definition COLLATE Latin1_General_100_BIN2 FROM @ActualGuards
     )
     OR EXISTS
     (
         SELECT TableName, TriggerName, Events, IsInsteadOf, Definition COLLATE Latin1_General_100_BIN2 FROM @ActualGuards
         EXCEPT SELECT TableName, TriggerName, Events, IsInsteadOf, REPLACE(Definition, NCHAR(13), N'') COLLATE Latin1_General_100_BIN2 FROM @ExpectedGuards
     )
        THROW 51019, 'Search indexes or guard definitions are missing, partial, or different; no automatic replacement is allowed.', 1;
END;
IF EXISTS
(
    SELECT 1 FROM sys.triggers AS tr LEFT JOIN sys.sql_modules AS m ON m.object_id = tr.object_id
    WHERE tr.is_ms_shipped = 0 AND
        (tr.parent_class <> 1 OR tr.is_disabled = 1 OR tr.is_not_for_replication = 1
        OR m.definition IS NULL OR m.uses_ansi_nulls <> 1 OR m.uses_quoted_identifier <> 1 OR m.execute_as_principal_id IS NOT NULL)
)
 OR EXISTS
(
    SELECT 1 FROM sys.objects
    WHERE is_ms_shipped = 0 AND type IN ('V','P','PC','FN','IF','TF','FS','FT','SO','SN','SQ')
)
    THROW 51020, 'Unexpected or disabled database modules, triggers, sequences, or synonyms.', 1;
PRINT CONCAT('P1-A metadata PASS: 10 tables, 10 PKs, 13 FKs, 11 UQs, 26 CHECKs, 18 defaults; stage=', N'$(SchemaStage)', '.');

