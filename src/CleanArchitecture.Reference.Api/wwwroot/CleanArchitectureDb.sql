USE [CleanArchitectureDb]
GO

DELETE FROM [dbo].[Products]
DELETE FROM [dbo].[Categories]
GO

DBCC CHECKIDENT ('[dbo].[Categories]', RESEED, 0)
DBCC CHECKIDENT ('[dbo].[Products]', RESEED, 0)
GO

SET IDENTITY_INSERT [dbo].[Categories] ON
GO

INSERT [dbo].[Categories] ([Id], [Name], [Description], [ImageUrl], [IsActive], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (1, N'Electronics', N'Electronic devices and gadgets', N'https://picsum.photos/seed/electronics/400/400', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Categories] ([Id], [Name], [Description], [ImageUrl], [IsActive], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (2, N'Clothing', N'Apparel and fashion items', N'https://picsum.photos/seed/clothing/400/400', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Categories] ([Id], [Name], [Description], [ImageUrl], [IsActive], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (3, N'Home & Garden', N'Home decor and garden supplies', N'https://picsum.photos/seed/home/400/400', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Categories] ([Id], [Name], [Description], [ImageUrl], [IsActive], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (4, N'Sports', N'Sports equipment and accessories', N'https://picsum.photos/seed/sports/400/400', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Categories] ([Id], [Name], [Description], [ImageUrl], [IsActive], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (5, N'Books', N'Books and educational materials', N'https://picsum.photos/seed/books/400/400', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO

SET IDENTITY_INSERT [dbo].[Categories] OFF
GO

SET IDENTITY_INSERT [dbo].[Products] ON
GO

INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (1, N'Wireless Headphones', N'Bluetooth noise-canceling headphones with 30-hour battery life', CAST(149.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/headphones/400/400', 50, 1, N'ELEC-HP-001', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (2, N'Smart Watch Pro', N'Fitness tracker with heart rate monitor and GPS', CAST(299.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/smartwatch/400/400', 35, 1, N'ELEC-SW-001', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (3, N'Portable Power Bank', N'20000mAh fast charging power bank with USB-C', CAST(49.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/powerbank/400/400', 100, 1, N'ELEC-PB-001', 1, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (4, N'Classic Denim Jacket', N'Vintage-style blue denim jacket with brass buttons', CAST(89.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/denimjacket/400/400', 40, 1, N'CLTH-DJ-001', 2, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (5, N'Running Sneakers', N'Lightweight breathable running shoes with memory foam', CAST(129.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/sneakers/400/400', 60, 1, N'CLTH-RS-001', 2, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (6, N'Organic Cotton T-Shirt', N'Premium organic cotton crew neck t-shirt', CAST(34.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/tshirt/400/400', 150, 1, N'CLTH-TS-001', 2, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (7, N'LED Smart Desk Lamp', N'Adjustable brightness desk lamp with USB charging port', CAST(45.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/desklamp/400/400', 75, 1, N'HOME-DL-001', 3, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (8, N'Ceramic Plant Pot Set', N'Set of 3 modern ceramic pots with drainage holes', CAST(39.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/plantpots/400/400', 45, 1, N'HOME-PP-001', 3, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (9, N'Cozy Fleece Blanket', N'Ultra-soft fleece throw blanket 60x80 inches', CAST(29.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/blanket/400/400', 80, 1, N'HOME-FB-001', 3, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (10, N'Premium Yoga Mat', N'Non-slip TPE yoga mat with carrying strap', CAST(39.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/yogamat/400/400', 65, 1, N'SPRT-YM-001', 4, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (11, N'Adjustable Dumbbell Set', N'5-25 lbs adjustable weight dumbbell pair', CAST(199.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/dumbbells/400/400', 25, 1, N'SPRT-DB-001', 4, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (12, N'Insulated Water Bottle', N'32oz stainless steel vacuum insulated bottle', CAST(24.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/waterbottle/400/400', 120, 1, N'SPRT-WB-001', 4, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (13, N'Clean Code Handbook', N'A comprehensive guide to writing clean, maintainable code', CAST(54.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/cleancode/400/400', 90, 1, N'BOOK-CC-001', 5, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (14, N'World Cuisine Cookbook', N'Over 500 recipes from around the world', CAST(34.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/cookbook/400/400', 55, 1, N'BOOK-WC-001', 5, 0, GETUTCDATE(), NULL, N'System', NULL)
GO
INSERT [dbo].[Products] ([Id], [Name], [Description], [Price], [PriceCurrency], [ProductPicture], [StockQuantity], [IsActive], [SKU], [CategoryId], [IsDeleted], [CreatedAt], [UpdatedAt], [CreatedBy], [UpdatedBy]) 
VALUES (15, N'Mindfulness Journal', N'Daily guided journal for mindfulness and gratitude', CAST(19.99 AS Decimal(18, 2)), N'USD', N'https://picsum.photos/seed/journal/400/400', 70, 1, N'BOOK-MJ-001', 5, 0, GETUTCDATE(), NULL, N'System', NULL)
GO

SET IDENTITY_INSERT [dbo].[Products] OFF
GO

SELECT 'Categories' AS TableName, COUNT(*) AS RecordCount FROM [dbo].[Categories]
UNION ALL
SELECT 'Products', COUNT(*) FROM [dbo].[Products]
GO
