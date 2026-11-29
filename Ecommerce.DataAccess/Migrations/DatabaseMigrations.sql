IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [AdminUsers] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(150) NOT NULL,
        [Email] nvarchar(200) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [Categories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(120) NOT NULL,
        [Slug] nvarchar(140) NOT NULL,
        [Description] nvarchar(max) NULL,
        [ImageUrl] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [Customers] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(150) NOT NULL,
        [Email] nvarchar(200) NOT NULL,
        [Phone] nvarchar(30) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [AddressLine] nvarchar(max) NULL,
        [City] nvarchar(max) NULL,
        [Area] nvarchar(max) NULL,
        [PostalCode] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [Products] (
        [Id] int NOT NULL IDENTITY,
        [CategoryId] int NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Slug] nvarchar(220) NOT NULL,
        [ShortDescription] nvarchar(max) NULL,
        [Description] nvarchar(max) NULL,
        [BasePrice] decimal(18,2) NOT NULL,
        [CompareAtPrice] decimal(18,2) NULL,
        [Brand] nvarchar(max) NULL,
        [Fabric] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [IsFeatured] bit NOT NULL,
        [IsNewArrival] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [Orders] (
        [Id] int NOT NULL IDENTITY,
        [OrderNumber] nvarchar(30) NOT NULL,
        [CustomerId] int NULL,
        [RecipientName] nvarchar(max) NOT NULL,
        [Phone] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [AddressLine] nvarchar(max) NOT NULL,
        [City] nvarchar(max) NOT NULL,
        [Area] nvarchar(max) NOT NULL,
        [PostalCode] nvarchar(max) NULL,
        [CustomerNote] nvarchar(max) NULL,
        [Subtotal] decimal(18,2) NOT NULL,
        [ShippingFee] decimal(18,2) NOT NULL,
        [Discount] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [PaymentMethod] int NOT NULL,
        [PaymentStatus] int NOT NULL,
        [Status] int NOT NULL,
        [DeliveryCourier] nvarchar(max) NULL,
        [TrackingNumber] nvarchar(max) NULL,
        [ExpectedDeliveryDate] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [ProductImages] (
        [Id] int NOT NULL IDENTITY,
        [ProductId] int NOT NULL,
        [Url] nvarchar(500) NOT NULL,
        [AltText] nvarchar(max) NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_ProductImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [ProductVariants] (
        [Id] int NOT NULL IDENTITY,
        [ProductId] int NOT NULL,
        [Size] nvarchar(40) NOT NULL,
        [Color] nvarchar(60) NOT NULL,
        [ColorHex] nvarchar(9) NOT NULL,
        [Sku] nvarchar(80) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [StockQuantity] int NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_ProductVariants] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProductVariants_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [OrderItems] (
        [Id] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [ProductId] int NOT NULL,
        [VariantId] int NULL,
        [ProductName] nvarchar(max) NOT NULL,
        [ProductSlug] nvarchar(max) NOT NULL,
        [Size] nvarchar(max) NOT NULL,
        [Color] nvarchar(max) NOT NULL,
        [Sku] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [Quantity] int NOT NULL,
        [LineTotal] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [OrderStatusHistories] (
        [Id] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [Status] int NOT NULL,
        [Note] nvarchar(max) NULL,
        [UpdatedBy] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_OrderStatusHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrderStatusHistories_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE TABLE [PaymentTransactions] (
        [Id] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [Provider] int NOT NULL,
        [Status] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [ProviderTransactionId] nvarchar(max) NULL,
        [Reference] nvarchar(max) NULL,
        [RawPayload] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CompletedAt] datetime2 NULL,
        CONSTRAINT [PK_PaymentTransactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaymentTransactions_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AdminUsers_Email] ON [AdminUsers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_Slug] ON [Categories] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_Email] ON [Customers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Orders_OrderNumber] ON [Orders] ([OrderNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderStatusHistories_OrderId] ON [OrderStatusHistories] ([OrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaymentTransactions_OrderId] ON [PaymentTransactions] ([OrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProductImages_ProductId] ON [ProductImages] ([ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Products_Slug] ON [Products] ([Slug]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProductVariants_ProductId_Size_Color] ON [ProductVariants] ([ProductId], [Size], [Color]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProductVariants_Sku] ON [ProductVariants] ([Sku]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127165845_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127165845_InitialCreate', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    ALTER TABLE [ProductVariants] ADD [OptionKey] nvarchar(500) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    ALTER TABLE [OrderItems] ADD [VariantOptionsJson] nvarchar(4000) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE TABLE [ProductAttributeValues] (
        [Id] int NOT NULL IDENTITY,
        [ProductId] int NOT NULL,
        [AttributeDefinitionId] int NOT NULL,
        [Value] nvarchar(1000) NOT NULL,
        CONSTRAINT [PK_ProductAttributeValues] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProductAttributeValues_AttributeDefinitions_AttributeDefinitionId] FOREIGN KEY ([AttributeDefinitionId]) REFERENCES [AttributeDefinitions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProductAttributeValues_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE TABLE [ProductVariantOptions] (
        [VariantId] int NOT NULL,
        [AttributeDefinitionId] int NOT NULL,
        [Value] nvarchar(200) NOT NULL,
        [ColorHex] nvarchar(9) NULL,
        CONSTRAINT [PK_ProductVariantOptions] PRIMARY KEY ([VariantId], [AttributeDefinitionId]),
        CONSTRAINT [FK_ProductVariantOptions_AttributeDefinitions_AttributeDefinitionId] FOREIGN KEY ([AttributeDefinitionId]) REFERENCES [AttributeDefinitions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProductVariantOptions_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN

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

    DECLARE @dropDefaults nvarchar(max) = N'';
    SELECT @dropDefaults = @dropDefaults
        + N'ALTER TABLE ' + QUOTENAME(OBJECT_NAME(dc.parent_object_id))
        + N' DROP CONSTRAINT ' + QUOTENAME(dc.name) + N';'
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c
        ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE (dc.parent_object_id = OBJECT_ID(N'ProductVariants') AND c.name IN (N'Color', N'ColorHex', N'Size'))
       OR (dc.parent_object_id = OBJECT_ID(N'OrderItems') AND c.name IN (N'Color', N'Size'));
    IF @dropDefaults <> N'' EXEC sp_executesql @dropDefaults;

    DROP INDEX IX_ProductVariants_ProductId_Size_Color ON ProductVariants;
    ALTER TABLE ProductVariants DROP COLUMN Color;
    ALTER TABLE ProductVariants DROP COLUMN ColorHex;
    ALTER TABLE ProductVariants DROP COLUMN Size;
    ALTER TABLE OrderItems DROP COLUMN Color;
    ALTER TABLE OrderItems DROP COLUMN Size;

END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProductVariants_ProductId_OptionKey] ON [ProductVariants] ([ProductId], [OptionKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AttributeDefinitions_Key] ON [AttributeDefinitions] ([Key]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE INDEX [IX_CategoryAttributes_AttributeDefinitionId] ON [CategoryAttributes] ([AttributeDefinitionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE INDEX [IX_ProductAttributeValues_AttributeDefinitionId] ON [ProductAttributeValues] ([AttributeDefinitionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ProductAttributeValues_ProductId_AttributeDefinitionId] ON [ProductAttributeValues] ([ProductId], [AttributeDefinitionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    CREATE INDEX [IX_ProductVariantOptions_AttributeDefinitionId] ON [ProductVariantOptions] ([AttributeDefinitionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129004845_DynamicProductAttributes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261129004845_DynamicProductAttributes', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129010721_InventorySafety'
)
BEGIN
    ALTER TABLE [Orders] ADD [StockRestored] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129010721_InventorySafety'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261129010721_InventorySafety', N'10.0.10');
END;

COMMIT;
GO


