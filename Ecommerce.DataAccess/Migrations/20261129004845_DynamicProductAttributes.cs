using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class DynamicProductAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OptionKey",
                table: "ProductVariants",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VariantOptionsJson",
                table: "OrderItems",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AttributeDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InputType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoryAttributes",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    AttributeDefinitionId = table.Column<int>(type: "int", nullable: false),
                    IsVariantOption = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryAttributes", x => new { x.CategoryId, x.AttributeDefinitionId });
                    table.ForeignKey(
                        name: "FK_CategoryAttributes_AttributeDefinitions_AttributeDefinitionId",
                        column: x => x.AttributeDefinitionId,
                        principalTable: "AttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryAttributes_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductAttributeValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    AttributeDefinitionId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductAttributeValues_AttributeDefinitions_AttributeDefinitionId",
                        column: x => x.AttributeDefinitionId,
                        principalTable: "AttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductAttributeValues_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductVariantOptions",
                columns: table => new
                {
                    VariantId = table.Column<int>(type: "int", nullable: false),
                    AttributeDefinitionId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ColorHex = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVariantOptions", x => new { x.VariantId, x.AttributeDefinitionId });
                    table.ForeignKey(
                        name: "FK_ProductVariantOptions_AttributeDefinitions_AttributeDefinitionId",
                        column: x => x.AttributeDefinitionId,
                        principalTable: "AttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductVariantOptions_ProductVariants_VariantId",
                        column: x => x.VariantId,
                        principalTable: "ProductVariants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"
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
    ELSE N'[{""key"":""color"",""name"":""Color"",""value"":""' + STRING_ESCAPE(oi.Color, 'json')
       + N'""},{""key"":""size"",""name"":""Size"",""value"":""' + STRING_ESCAPE(oi.Size, 'json') + N'""}]'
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
");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_ProductId_OptionKey",
                table: "ProductVariants",
                columns: new[] { "ProductId", "OptionKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttributeDefinitions_Key",
                table: "AttributeDefinitions",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryAttributes_AttributeDefinitionId",
                table: "CategoryAttributes",
                column: "AttributeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductAttributeValues_AttributeDefinitionId",
                table: "ProductAttributeValues",
                column: "AttributeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductAttributeValues_ProductId_AttributeDefinitionId",
                table: "ProductAttributeValues",
                columns: new[] { "ProductId", "AttributeDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariantOptions_AttributeDefinitionId",
                table: "ProductVariantOptions",
                column: "AttributeDefinitionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "ProductVariants",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ColorHex",
                table: "ProductVariants",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "ProductVariants",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
UPDATE v
SET Color = LEFT(COALESCE(colorOption.Value, N'Default'), 60),
    ColorHex = LEFT(COALESCE(colorOption.ColorHex, N''), 9),
    Size = LEFT(COALESCE(sizeOption.Value, CONCAT(v.OptionKey, N'-', v.Id)), 40)
FROM ProductVariants v
OUTER APPLY (
    SELECT TOP (1) o.Value, o.ColorHex
    FROM ProductVariantOptions o
    INNER JOIN AttributeDefinitions d ON d.Id = o.AttributeDefinitionId
    WHERE o.VariantId = v.Id AND d.[Key] = N'color'
) colorOption
OUTER APPLY (
    SELECT TOP (1) o.Value
    FROM ProductVariantOptions o
    INNER JOIN AttributeDefinitions d ON d.Id = o.AttributeDefinitionId
    WHERE o.VariantId = v.Id AND d.[Key] = N'size'
) sizeOption;

UPDATE oi
SET Color = COALESCE(optionsJson.Color, N''),
    Size = COALESCE(optionsJson.Size, N'')
FROM OrderItems oi
OUTER APPLY (
    SELECT
        MAX(CASE WHEN JSON_VALUE(value, '$.key') = N'color' THEN JSON_VALUE(value, '$.value') END) AS Color,
        MAX(CASE WHEN JSON_VALUE(value, '$.key') = N'size' THEN JSON_VALUE(value, '$.value') END) AS Size
    FROM OPENJSON(CASE WHEN ISJSON(oi.VariantOptionsJson) = 1 THEN oi.VariantOptionsJson ELSE N'[]' END)
) optionsJson;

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
");

            migrationBuilder.DropTable(
                name: "CategoryAttributes");

            migrationBuilder.DropTable(
                name: "ProductAttributeValues");

            migrationBuilder.DropTable(
                name: "ProductVariantOptions");

            migrationBuilder.DropTable(
                name: "AttributeDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariants_ProductId_OptionKey",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "OptionKey",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "VariantOptionsJson",
                table: "OrderItems");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_ProductId_Size_Color",
                table: "ProductVariants",
                columns: new[] { "ProductId", "Size", "Color" },
                unique: true);
        }
    }
}
