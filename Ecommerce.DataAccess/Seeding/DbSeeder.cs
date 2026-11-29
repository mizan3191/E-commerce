using Ecommerce.Common.Security;
using Ecommerce.Common.Variants;
using Ecommerce.Domain.Dtos;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DataAccess.Seeding;

public static class DbSeeder
{
    private static readonly string[] FashionCategorySlugs = ["panjabi", "t-shirts", "shirts", "hoodies", "dresses"];

    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.AdminUsers.AnyAsync())
        {
            db.AdminUsers.Add(new AdminUser
            {
                FullName = "Store Admin",
                Email = "admin@novera.com",
                PasswordHash = PasswordHasher.Hash("Admin@12345")
            });
        }

        if (!await db.Customers.AnyAsync())
        {
            db.Customers.Add(new Customer
            {
                FullName = "Nafiz Jaman",
                Email = "demo@novera.com",
                Phone = "01712345678",
                PasswordHash = PasswordHasher.Hash("Demo@12345"),
                AddressLine = "House 12, Road 5, Dhanmondi",
                City = "Dhaka",
                Area = "Dhanmondi",
                PostalCode = "1209"
            });
        }

        await EnsureAttributesAsync(db);
        await EnsureCatalogAsync(db);
        await db.SaveChangesAsync();
    }

    private static async Task EnsureAttributesAsync(AppDbContext db)
    {
        var definitions = new[]
        {
            new AttributeDefinition { Name = "Size", Key = "size", InputType = AttributeInputType.Select, SortOrder = 1 },
            new AttributeDefinition { Name = "Color", Key = "color", InputType = AttributeInputType.Color, SortOrder = 2 },
            new AttributeDefinition { Name = "Storage", Key = "storage", InputType = AttributeInputType.Select, SortOrder = 3 },
            new AttributeDefinition { Name = "Warranty", Key = "warranty", InputType = AttributeInputType.Select, SortOrder = 4 },
            new AttributeDefinition { Name = "Fabric", Key = "fabric", InputType = AttributeInputType.Text, SortOrder = 10 },
            new AttributeDefinition { Name = "Material", Key = "material", InputType = AttributeInputType.Text, SortOrder = 11 },
            new AttributeDefinition { Name = "Fit", Key = "fit", InputType = AttributeInputType.Text, SortOrder = 12 },
            new AttributeDefinition { Name = "Care", Key = "care", InputType = AttributeInputType.Text, SortOrder = 13 },
            new AttributeDefinition { Name = "Model", Key = "model", InputType = AttributeInputType.Text, SortOrder = 14 },
            new AttributeDefinition { Name = "Connectivity", Key = "connectivity", InputType = AttributeInputType.Select, SortOrder = 15 },
            new AttributeDefinition { Name = "Power", Key = "power", InputType = AttributeInputType.Text, SortOrder = 16 }
        };

        var existingKeys = await db.AttributeDefinitions.Select(x => x.Key).ToListAsync();
        foreach (var definition in definitions)
        {
            if (!existingKeys.Contains(definition.Key, StringComparer.OrdinalIgnoreCase))
                db.AttributeDefinitions.Add(definition);
        }

        await db.SaveChangesAsync();
    }

    private static async Task EnsureCatalogAsync(AppDbContext db)
    {
        var categories = new[]
        {
            new Category { Name = "Panjabi", Slug = "panjabi", SortOrder = 1, Description = "Festive and everyday panjabis in premium fabrics." },
            new Category { Name = "T-Shirts", Slug = "t-shirts", SortOrder = 2, Description = "Everyday essentials with a refined fit." },
            new Category { Name = "Shirts", Slug = "shirts", SortOrder = 3, Description = "Office-ready and weekend-ready shirting." },
            new Category { Name = "Hoodies", Slug = "hoodies", SortOrder = 4, Description = "Warm layers with a streetwear edge." },
            new Category { Name = "Dresses", Slug = "dresses", SortOrder = 5, Description = "Considered dresses for everyday and occasion wear." },
            new Category { Name = "Electronics", Slug = "electronics", SortOrder = 6, Description = "Premium technology with flexible storage, color and warranty options." },
            new Category { Name = "Accessories", Slug = "accessories", SortOrder = 7, Description = "Small details that finish the look." }
        };

        var existingSlugs = await db.Categories.Select(x => x.Slug).ToListAsync();
        foreach (var category in categories)
        {
            if (!existingSlugs.Contains(category.Slug, StringComparer.OrdinalIgnoreCase))
                db.Categories.Add(category);
        }

        await db.SaveChangesAsync();
        var categoryList = await db.Categories.ToListAsync();
        var definitions = await db.AttributeDefinitions.ToDictionaryAsync(x => x.Key);

        foreach (var slug in FashionCategorySlugs)
        {
            var category = categoryList.First(x => x.Slug == slug);
            await EnsureCategoryAttributeAsync(db, category, definitions["size"], true, true, 1);
            await EnsureCategoryAttributeAsync(db, category, definitions["color"], true, true, 2);
            await EnsureCategoryAttributeAsync(db, category, definitions["fabric"], false, false, 10);
            await EnsureCategoryAttributeAsync(db, category, definitions["fit"], false, false, 11);
            await EnsureCategoryAttributeAsync(db, category, definitions["care"], false, false, 12);
        }

        var accessories = categoryList.First(x => x.Slug == "accessories");
        await EnsureCategoryAttributeAsync(db, accessories, definitions["color"], true, true, 1);
        await EnsureCategoryAttributeAsync(db, accessories, definitions["material"], false, false, 10);

        var electronics = categoryList.First(x => x.Slug == "electronics");
        await EnsureCategoryAttributeAsync(db, electronics, definitions["storage"], true, true, 1);
        await EnsureCategoryAttributeAsync(db, electronics, definitions["color"], true, true, 2);
        await EnsureCategoryAttributeAsync(db, electronics, definitions["warranty"], true, true, 3);
        await EnsureCategoryAttributeAsync(db, electronics, definitions["model"], false, false, 10);
        await EnsureCategoryAttributeAsync(db, electronics, definitions["connectivity"], false, false, 11);
        await EnsureCategoryAttributeAsync(db, electronics, definitions["power"], false, false, 12);

        await db.SaveChangesAsync();

        var bySlug = categoryList.ToDictionary(x => x.Slug);
        string Img(string file) => $"images/products/{file}";

        var products = new List<Product>
        {
            BuildFashion(bySlug["panjabi"], definitions, "Royal Embroidered Panjabi", "royal-embroidered-panjabi", 2490m, 2990m,
                "Hand-finished embroidery on breathable cotton-silk.",
                "A statement panjabi crafted from a soft cotton-silk blend with tonal thread embroidery along the placket. Cut for a clean, modern silhouette with a comfortable drape.",
                Img("panjabi-navy.png"), "Cotton-silk blend", true, true, "RPL",
                [("Navy", "#1e2a4a"), ("Maroon", "#6b1d2a"), ("Black", "#111827")], ["M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["panjabi"], definitions, "Classic Cotton Panjabi", "classic-cotton-panjabi", 1890m, null,
                "Soft-dyed cotton panjabi with a relaxed fit.",
                "An everyday panjabi in premium combed cotton. Breathable, easy to wash and tailored with a relaxed fit that layers well.",
                Img("panjabi-maroon.png"), "100% combed cotton", false, false, "PCL",
                [("Beige", "#d9c7a7"), ("White", "#f5f2ea"), ("Charcoal", "#3a3a3c")], ["M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["t-shirts"], definitions, "Essential Crew Tee", "essential-crew-tee", 790m, 990m,
                "Heavyweight cotton tee with a structured neckline.",
                "Our signature 240 GSM crew tee. Pre-shrunk, double-stitched and finished with a ribbed collar that keeps its shape.",
                Img("tshirt-white.png"), "240 GSM combed cotton", true, true, "ECT",
                [("White", "#f5f2ea"), ("Black", "#111827"), ("Olive", "#4b5d3a"), ("Heather Grey", "#9b9b9b")], ["S", "M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["t-shirts"], definitions, "Oversized Drop-Shoulder Tee", "oversized-drop-shoulder-tee", 990m, null,
                "Boxy street fit with dropped shoulders.",
                "A modern oversized tee with dropped shoulders and a boxy body. Garment-dyed for a soft, lived-in hand feel.",
                Img("tshirt-black.png"), "220 GSM garment-dyed cotton", false, true, "ODT",
                [("Black", "#111827"), ("Sand", "#c8b49a"), ("Forest", "#2f4739")], ["S", "M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["shirts"], definitions, "Oxford Formal Shirt", "oxford-formal-shirt", 1650m, 1950m,
                "Crisp oxford weave for office and occasion.",
                "A wardrobe staple in a durable oxford weave. Cut with a semi-slim fit, reinforced buttons and a structured collar.",
                Img("shirt-oxford.png"), "Oxford cotton", true, false, "OFS",
                [("Sky", "#a9c4d8"), ("White", "#f5f2ea"), ("Charcoal", "#3a3a3c")], ["S", "M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["shirts"], definitions, "Linen Casual Shirt", "linen-casual-shirt", 1450m, null,
                "Breathable linen blend for warm days.",
                "Light, airy and effortless. A linen-cotton blend shirt with a soft collar and a relaxed drape that only gets better with wear.",
                Img("shirt-linen.png"), "Linen-cotton blend", false, true, "LCS",
                [("Sand", "#c8b49a"), ("Olive", "#4b5d3a"), ("Indigo", "#2b3a55")], ["M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["shirts"], definitions, "Classic Denim Shirt", "classic-denim-shirt", 1750m, null,
                "Washed denim with a timeless snap-front look.",
                "A mid-weight washed denim shirt with a soft hand feel. Works as a shirt on its own or as an overshirt layer.",
                Img("shirt-linen.png"), "Washed cotton denim", false, false, "CDS",
                [("Indigo", "#2b3a55"), ("Light Blue", "#7f9db9")], ["S", "M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["hoodies"], definitions, "Fleece Pullover Hoodie", "fleece-pullover-hoodie", 1890m, 2190m,
                "Brushed fleece with a relaxed hood.",
                "A heavyweight brushed fleece hoodie with a double-layer hood, kangaroo pocket and ribbed cuffs. Soft inside, structured outside.",
                Img("hoodie.png"), "420 GSM brushed fleece", true, false, "FPH",
                [("Charcoal", "#3a3a3c"), ("Sand", "#c8b49a"), ("Black", "#111827")], ["M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["hoodies"], definitions, "Zip-Up Street Hoodie", "zip-up-street-hoodie", 2190m, null,
                "Full-zip hoodie with a clean street silhouette.",
                "A full-zip hoodie in a dense cotton fleece with a boxy cut, matte zip and hidden side pockets.",
                Img("hoodie.png"), "400 GSM cotton fleece", false, true, "ZSH",
                [("Black", "#111827"), ("Grey", "#9b9b9b")], ["M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["t-shirts"], definitions, "Pique Polo Shirt", "pique-polo-shirt", 1190m, null,
                "Breathable pique knit with a soft collar.",
                "A refined polo in breathable cotton pique with a soft-touch collar and a clean two-button placket.",
                Img("polo-gray.jpg"), "Cotton pique", false, false, "PPS",
                [("Graphite", "#4a4d52"), ("Navy", "#1e2a4a"), ("White", "#f5f2ea")], ["S", "M", "L", "XL", "XXL"]),

            BuildFashion(bySlug["dresses"], definitions, "Sculpted Linen Dress", "sculpted-linen-dress", 3290m, 3990m,
                "A fluid linen dress with a softly structured waist.",
                "A versatile linen-blend dress with a relaxed shoulder, defined waist and full-length skirt. Designed for warm days and effortless evenings.",
                Img("dress-linen.jpg"), "Linen-cotton blend", true, true, "SLD",
                [("Natural", "#d9c7a7"), ("Black", "#111827"), ("Olive", "#4b5d3a")], ["XS", "S", "M", "L", "XL"]),

            BuildFashion(bySlug["dresses"], definitions, "Belted Midi Dress", "belted-midi-dress", 2890m, null,
                "Tailored lines with a softly defined waist.",
                "A polished midi dress in a soft crepe blend with a neat collar, long sleeves and an adjustable belt. An effortless choice for workdays and evenings.",
                Img("dress-black.jpg"), "Crepe blend", false, true, "BMD",
                [("Black", "#111827"), ("Maroon", "#6b1d2a"), ("Navy", "#1e2a4a")], ["S", "M", "L", "XL"]),

            BuildAccessories(bySlug["accessories"], definitions, "Leather Wallet", "leather-wallet", 690m,
                "Compact full-grain leather wallet.", "A compact full-grain leather wallet with six card slots and a centre note pocket. Ages beautifully with everyday use.",
                Img("accessories.jpg"), "Full-grain leather", "LCH", [("Black", "#111827"), ("Brown", "#6b4a2f")]),

            BuildAccessories(bySlug["accessories"], definitions, "Canvas Tote Bag", "canvas-tote-bag", 590m,
                "Sturdy everyday tote with reinforced handles.", "A 16 oz canvas tote with reinforced stitching and an inner pocket. Built for daily errands and campus days.",
                Img("canvas-tote-styled.jpg"), "16 oz canvas", "CTB", [("Natural", "#d9c7a7"), ("Black", "#111827")]),

            BuildElectronics(bySlug["electronics"], definitions, "Aero Noise-Cancelling Headphones", "aero-noise-cancelling-headphones", 12900m, 14900m,
                "Immersive sound with adaptive noise cancellation.", "Premium over-ear headphones with adaptive noise cancellation, low-latency wireless audio, onboard music storage and up to 40 hours of battery life.",
                Img("headphones.jpg"), "Aero", "Bluetooth 5.3", "USB-C fast charging", true, true, "AER",
                ["32 GB", "64 GB"], [("Ivory", "#e7e2d8"), ("Graphite", "#3f4247")], ["1 year", "2 years"]),

            BuildElectronics(bySlug["electronics"], definitions, "Pixel Smartwatch", "pixel-smartwatch", 8990m, null,
                "A premium everyday smartwatch with health insights.", "A lightweight smartwatch with a bright AMOLED display, GPS, health tracking and water resistance.",
                Img("smartwatch.jpg"), "Pixel", "Bluetooth + GPS", "7-day battery", false, true, "PIX",
                ["32 GB", "64 GB"], [("Ivory", "#e7e2d8"), ("Black", "#111827")], ["1 year", "2 years"])
        };

        var productSlugs = await db.Products.Select(x => x.Slug).ToListAsync();
        foreach (var product in products)
        {
            if (!productSlugs.Contains(product.Slug, StringComparer.OrdinalIgnoreCase))
                db.Products.Add(product);
        }
    }

    private static async Task EnsureCategoryAttributeAsync(AppDbContext db, Category category,
        AttributeDefinition definition, bool isVariantOption, bool isRequired, int sortOrder)
    {
        if (await db.CategoryAttributes.AnyAsync(x => x.CategoryId == category.Id && x.AttributeDefinitionId == definition.Id))
            return;

        db.CategoryAttributes.Add(new CategoryAttribute
        {
            CategoryId = category.Id,
            AttributeDefinitionId = definition.Id,
            IsVariantOption = isVariantOption,
            IsRequired = isRequired,
            SortOrder = sortOrder
        });
    }

    private static Product BuildFashion(Category category, Dictionary<string, AttributeDefinition> definitions,
        string name, string slug, decimal price, decimal? compareAt, string shortDescription, string description,
        string imageUrl, string fabric, bool featured, bool newArrival, string skuPrefix,
        (string Color, string Hex)[] colors, string[] sizes)
    {
        var product = CreateProduct(category, definitions, name, slug, price, compareAt, shortDescription, description, imageUrl,
            fabric, featured, newArrival, new[]
            {
                ("fabric", fabric),
                ("fit", "Regular"),
                ("care", "Gentle care; follow the garment label")
            });

        var stock = 12;
        foreach (var (color, hex) in colors)
        {
            foreach (var size in sizes)
            {
                AddVariant(product, definitions, price, stock, $"NV-{skuPrefix}-{Token(color)}-{Token(size)}",
                    ("size", size, null), ("color", color, hex));
                stock = stock == 24 ? 8 : stock + 2;
            }
        }

        return product;
    }

    private static Product BuildAccessories(Category category, Dictionary<string, AttributeDefinition> definitions,
        string name, string slug, decimal price, string shortDescription, string description, string imageUrl,
        string material, string skuPrefix, (string Color, string Hex)[] colors)
    {
        var product = CreateProduct(category, definitions, name, slug, price, null, shortDescription, description, imageUrl,
            null, false, false, [("material", material)]);

        var stock = 16;
        foreach (var (color, hex) in colors)
        {
            AddVariant(product, definitions, price, stock, $"NV-{skuPrefix}-{Token(color)}", ("color", color, hex));
            stock += 2;
        }

        return product;
    }

    private static Product BuildElectronics(Category category, Dictionary<string, AttributeDefinition> definitions,
        string name, string slug, decimal price, decimal? compareAt, string shortDescription, string description,
        string imageUrl, string model, string connectivity, string power, bool featured, bool newArrival,
        string skuPrefix, string[] storages, (string Color, string Hex)[] colors, string[] warranties)
    {
        var product = CreateProduct(category, definitions, name, slug, price, compareAt, shortDescription, description, imageUrl,
            null, featured, newArrival, [("model", model), ("connectivity", connectivity), ("power", power)]);

        var stock = 8;
        foreach (var storage in storages)
        {
            foreach (var (color, hex) in colors)
            {
                foreach (var warranty in warranties)
                {
                    AddVariant(product, definitions, price, stock,
                        $"NV-{skuPrefix}-{Token(storage)}-{Token(color)}-{Token(warranty)}",
                        ("storage", storage, null), ("color", color, hex), ("warranty", warranty, null));
                    stock = stock == 18 ? 5 : stock + 2;
                }
            }
        }

        return product;
    }

    private static Product CreateProduct(Category category, Dictionary<string, AttributeDefinition> definitions,
        string name, string slug, decimal price, decimal? compareAt, string shortDescription, string description,
        string imageUrl, string? fabric, bool featured, bool newArrival, (string Key, string Value)[] specifications)
    {
        var product = new Product
        {
            Category = category,
            Name = name,
            Slug = slug,
            ShortDescription = shortDescription,
            Description = description,
            BasePrice = price,
            CompareAtPrice = compareAt,
            Brand = "Novera",
            Fabric = fabric,
            IsFeatured = featured,
            IsNewArrival = newArrival,
            Images = [new ProductImage { Url = imageUrl, AltText = name, SortOrder = 0 }]
        };

        foreach (var specification in specifications)
        {
            product.AttributeValues.Add(new ProductAttributeValue
            {
                AttributeDefinitionId = definitions[specification.Key].Id,
                Value = specification.Value
            });
        }

        return product;
    }

    private static void AddVariant(Product product, Dictionary<string, AttributeDefinition> definitions,
        decimal price, int stock, string sku, params (string Key, string Value, string? Hex)[] values)
    {
        var snapshots = values.Select(x => new VariantOptionSnapshot(x.Key, definitions[x.Key].Name, x.Value, x.Hex)).ToList();
        var variant = new ProductVariant
        {
            OptionKey = VariantOptionService.BuildOptionKey(snapshots),
            Sku = sku,
            Price = price,
            StockQuantity = stock,
            IsActive = true
        };

        foreach (var value in values)
        {
            variant.Options.Add(new ProductVariantOption
            {
                AttributeDefinitionId = definitions[value.Key].Id,
                Value = value.Value,
                ColorHex = value.Hex
            });
        }

        product.Variants.Add(variant);
    }

    private static string Token(string value)
    {
        var letters = new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        return letters.Length >= 4 ? letters[..4] : letters.PadRight(4, 'X');
    }
}
