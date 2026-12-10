USE [IalsPizzaDB]
GO
SET IDENTITY_INSERT [dbo].[DishCategories] ON 
GO
INSERT [dbo].[DishCategories] ([DishCategoryID], [DishCategoryName], [DishCategoryIcon]) VALUES (1, N'Pizze', N'bi-egg-fried')
GO
INSERT [dbo].[DishCategories] ([DishCategoryID], [DishCategoryName], [DishCategoryIcon]) VALUES (2, N'Contorni', N'bi-basket2')
GO
INSERT [dbo].[DishCategories] ([DishCategoryID], [DishCategoryName], [DishCategoryIcon]) VALUES (3, N'Bevande', N'bi-cup-straw')
GO
INSERT [dbo].[DishCategories] ([DishCategoryID], [DishCategoryName], [DishCategoryIcon]) VALUES (4, N'Dolci', N'bi-cake2')
GO
INSERT [dbo].[DishCategories] ([DishCategoryID], [DishCategoryName], [DishCategoryIcon]) VALUES (5, N'Fritti', N'bi-basket')
GO
INSERT [dbo].[DishCategories] ([DishCategoryID], [DishCategoryName], [DishCategoryIcon]) VALUES (6, N'Pesce', N'bi-water')
GO
SET IDENTITY_INSERT [dbo].[DishCategories] OFF
GO
SET IDENTITY_INSERT [dbo].[Dishes] ON 
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (1, 1, N'Margherita', N'La pizza classica con pomodoro, mozzarella e basilico', CAST(7.50 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (2, 1, N'Marinara', N'Una pizza semplice ma ricca di sapore', CAST(6.00 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (3, 1, N'Diavola', N'Pizza dal gusto deciso con salame piccante.', CAST(9.00 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (4, 1, N'Quattro Formaggi', N'Una combinazione cremosa di formaggi selezionati.', CAST(9.50 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (5, 1, N'Capricciosa', N'Una pizza ricca con ingredienti della tradizione.', CAST(10.00 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (6, 5, N'Patatine fritte', N'Croccanti patatine fritte, ideali da condividere.', CAST(4.00 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (7, 3, N'Coca Cola', N'Bibita analcolica servita fredda.', CAST(3.00 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (8, 4, N'Tiramisù', N'Dolce al cucchiaio con caffè e mascarpone.', CAST(5.00 AS Decimal(8, 2)), 1)
GO
INSERT [dbo].[Dishes] ([DishID], [DishCategoryID], [DishName], [DishDescription], [UnitPrice], [IsAvailable]) VALUES (9, 1, N'Boscaiola', NULL, CAST(8.30 AS Decimal(8, 2)), 1)
GO
SET IDENTITY_INSERT [dbo].[Dishes] OFF
GO
SET IDENTITY_INSERT [dbo].[Ingredients] ON 
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (1, N'Acqua')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (2, N'Aglio')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (3, N'Aromi')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (4, N'Basilico')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (5, N'Cacao')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (6, N'Caffè')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (7, N'Carciofi')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (8, N'Fontina')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (9, N'Funghi')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (10, N'Gorgonzola')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (11, N'Grana')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (12, N'Mascarpone')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (13, N'Mozzarella')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (14, N'Origano')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (15, N'Patate')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (16, N'Pomodoro')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (17, N'Prosciutto')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (18, N'Salame piccante')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (19, N'Sale')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (23, N'Salsiccia')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (20, N'Savoiardi')
GO
INSERT [dbo].[Ingredients] ([IngredientID], [IngredientName]) VALUES (21, N'Zucchero')
GO
SET IDENTITY_INSERT [dbo].[Ingredients] OFF
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (1, 1, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (1, 13, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (1, 16, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (2, 4, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (2, 13, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (2, 16, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (3, 1, 4)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (3, 4, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (3, 16, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (3, 18, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (4, 8, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (4, 10, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (4, 11, 4)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (4, 13, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (5, 7, 5)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (5, 9, 4)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (5, 13, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (5, 16, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (5, 17, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (6, 15, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (6, 19, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (7, 1, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (7, 3, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (7, 21, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (8, 5, 4)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (8, 6, 2)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (8, 12, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (8, 20, 3)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (9, 9, 1)
GO
INSERT [dbo].[DishIngredients] ([DishID], [IngredientID], [DisplayOrder]) VALUES (9, 23, 2)
GO
