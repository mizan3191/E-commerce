BEGIN TRANSACTION;
ALTER TABLE [ProductVariants] ADD [OptionKey] nvarchar(500) NOT NULL DEFAULT N'';

ALTER TABLE [OrderItems] ADD [VariantOptionsJson] nvarchar(4000) NOT NULL DEFAULT N'';

CREATE TABLE [AttributeDefinitions] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(120) NOT NULL,
    [Key] nvarchar(80) NOT NULL,
    [Description] nvarchar(500) NULL,
    [InputType] int NOT NULL,
    [IsActive] bit NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_AttributeDefinitions] PRIMARY KEY ([Id])
);

CREATE TABLE [CategoryAttributes] (
    [CategoryId] int NOT NULL,
    [AttributeDefinitionId] int NOT NULL,
    [IsVariantOption] bit NOT NULL,
    [IsRequired] bit NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_CategoryAttributes] PRIMARY KEY ([CategoryId], [AttributeDefinitionId]),
    CONSTRAINT [FK_CategoryAttributes_AttributeDefinitions_AttributeDefinitionId] FOREIGN KEY ([AttributeDefinitionId]) REFERENCES [AttributeDefinitions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CategoryAttributes_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ProductAttributeValues] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [AttributeDefinitionId] int NOT NULL,
    [Value] nvarchar(1000) NOT NULL,
    CONSTRAINT [PK_ProductAttributeValues] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductAttributeValues_AttributeDefinitions_AttributeDefinitionId] FOREIGN KEY ([AttributeDefinitionId]) REFERENCES [AttributeDefinitions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductAttributeValues_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ProductVariantOptions] (
    [VariantId] int NOT NULL,
    [AttributeDefinitionId] int NOT NULL,
    [Value] nvarchar(200) NOT NULL,
    [ColorHex] nvarchar(9) NULL,
    CONSTRAINT [PK_ProductVariantOptions] PRIMARY KEY ([VariantId], [AttributeDefinitionId]),
    CONSTRAINT [FK_ProductVariantOptions_AttributeDefinitions_AttributeDefinitionId] FOREIGN KEY ([AttributeDefinitionId]) REFERENCES [AttributeDefinitions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductVariantOptions_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([Id]) ON DELETE CASCADE
);


DECLARE @sizeId int;
DECLARE @colorId int;
DECLARE @fabricId int;

INSERT INTO AttributeDefinitions (Name, [Key], Description, InputType, IsActive, SortOrder)
SELECT N'Size', N'size', NULL, 1, 1, 1
WHERE NOT EXISTS (SELECT 1 FROM AttributeDefinitions WHERE [Key] = N'size');

INSERT INTO AttributeDefinitions (Name, [Key], Description, InputType, IsActive, SortOrder)
SELECT N'Color', N'color', NULL, 2, 1, 2
WHERE NOT EXISTS (SELECT 1 FROM AttributeDefinitions WHERE [Key] = N'color');

INSERT INTO AttributeDefinitions (Name, [Key], Description, InputType, IsActive, SortOrder)
SELECT N'Fabric', N'fabric', NULL, 0, 1, 10
WHERE NOT EXISTS (SELECT 1 FROM AttributeDefinitions WHERE [Key] = N'fabric');

SELECT @sizeId = Id FROM AttributeDefinitions WHERE [Key] = N'size';
SELECT @colorId = Id FROM AttributeDefinitions WHERE [Key] = N'color';
SELECT @fabricId = Id FROM AttributeDefinitions WHERE [Key] = N'fabric';

INSERT INTO CategoryAttributes (CategoryId, AttributeDefinitionId, IsVariantOption, IsRequired, SortOrder)
SELECT c.Id, @sizeId, 1, 1, 1
FROM Categories c
WHERE NOT EXISTS (SELECT 1 FROM CategoryAttributes ca WHERE ca.CategoryId = c.Id AND ca.AttributeDefinitionId = @sizeId);

INSERT INTO CategoryAttributes (CategoryId, AttributeDefinitionId, IsVariantOption, IsRequired, SortOrder)
SELECT c.Id, @colorId, 1, 1, 2
FROM Categories c
WHERE NOT EXISTS (SELECT 1 FROM CategoryAttributes ca WHERE ca.CategoryId = c.Id AND ca.AttributeDefinitionId = @colorId);

INSERT INTO ProductVariantOptions (VariantId, AttributeDefinitionId, Value, ColorHex)
SELECT v.Id, @sizeId, LEFT(v.Size, 200), NULL
FROM ProductVariants v
WHERE NOT EXISTS (SELECT 1 FROM ProductVariantOptions o WHERE o.VariantId = v.Id AND o.AttributeDefinitionId = @sizeId);

INSERT INTO ProductVariantOptions (VariantId, AttributeDefinitionId, Value, ColorHex)
SELECT v.Id, @colorId, LEFT(v.Color, 200), LEFT(v.ColorHex, 9)
FROM ProductVariants v
WHERE NOT EXISTS (SELECT 1 FROM ProductVariantOptions o WHERE o.VariantId = v.Id AND o.AttributeDefinitionId = @colorId);

UPDATE v
SET OptionKey = N'color=' + LOWER(REPLACE(LTRIM(RTRIM(v.Color)), N' ', N'-'))
             + N'|size=' + LOWER(REPLACE(LTRIM(RTRIM(v.Size)), N' ', N'-'))
FROM ProductVariants v;

INSERT INTO ProductAttributeValues (ProductId, AttributeDefinitionId, Value)
SELECT p.Id, @fabricId, LEFT(NULLIF(LTRIM(RTRIM(p.Fabric)), N''), 1000)
FROM Products p
WHERE NULLIF(LTRIM(RTRIM(p.Fabric)), N'') IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM ProductAttributeValues av WHERE av.ProductId = p.Id AND av.AttributeDefinitionId = @fabricId);

UPDATE oi
SET VariantOptionsJson = CASE
    WHEN NULLIF(LTRIM(RTRIM(oi.Color)), N'') IS NULL AND NULLIF(LTRIM(RTRIM(oi.Size)), N'') IS NULL THEN N'[]'
    ELSE N'[{"key":"color","name":"Color","value":"' + STRING_ESCAPE(oi.Color, 'json')
       + N'"},{"key":"size","name":"Size","value":"' + STRING_ESCAPE(oi.Size, 'json') + N'"}]'
END
FROM OrderItems oi;

DROP INDEX IX_ProductVariants_ProductId_Size_Color ON ProductVariants;
ALTER TABLE ProductVariants DROP COLUMN Color;
ALTER TABLE ProductVariants DROP COLUMN ColorHex;
ALTER TABLE ProductVariants DROP COLUMN Size;
ALTER TABLE OrderItems DROP COLUMN Color;
ALTER TABLE OrderItems DROP COLUMN Size;


CREATE UNIQUE INDEX [IX_ProductVariants_ProductId_OptionKey] ON [ProductVariants] ([ProductId], [OptionKey]);

CREATE UNIQUE INDEX [IX_AttributeDefinitions_Key] ON [AttributeDefinitions] ([Key]);

CREATE INDEX [IX_CategoryAttributes_AttributeDefinitionId] ON [CategoryAttributes] ([AttributeDefinitionId]);

CREATE INDEX [IX_ProductAttributeValues_AttributeDefinitionId] ON [ProductAttributeValues] ([AttributeDefinitionId]);

CREATE UNIQUE INDEX [IX_ProductAttributeValues_ProductId_AttributeDefinitionId] ON [ProductAttributeValues] ([ProductId], [AttributeDefinitionId]);

CREATE INDEX [IX_ProductVariantOptions_AttributeDefinitionId] ON [ProductVariantOptions] ([AttributeDefinitionId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129004845_DynamicProductAttributes', N'10.0.10');

COMMIT;
GO

