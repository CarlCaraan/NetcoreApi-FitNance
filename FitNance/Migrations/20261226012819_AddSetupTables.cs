using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitNance.Migrations
{
    public partial class AddSetupTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The original SQL schema already has these tables, so each one is only created when missing
            // and only filled when empty. ActivityLevels, NutritionGoals and ServingUnits from
            // InitialCreate were never read by the API and are left in place.
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Setup_ActivityLevel', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Setup_ActivityLevel] (
                        [RowStamp] numeric(18,0) IDENTITY(1,1) NOT NULL,
                        [ActivityLevelId] varchar(30) NOT NULL,
                        [ActivityLevelName] varchar(100) NOT NULL,
                        [ActivityFactor] float NOT NULL,
                        [Description] varchar(250) NULL,
                        [CreatedBy] varchar(50) NULL,
                        [CreatedDate] datetime NULL,
                        [ModifiedBy] varchar(50) NULL,
                        [ModifiedDate] datetime NULL,
                        CONSTRAINT [PK_Setup_ActivityLevel] PRIMARY KEY ([RowStamp]),
                        CONSTRAINT [UQ_Setup_ActivityLevel_ActivityLevelId] UNIQUE ([ActivityLevelId])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM [dbo].[Setup_ActivityLevel])
                BEGIN
                    INSERT INTO [dbo].[Setup_ActivityLevel] ([ActivityLevelId], [ActivityLevelName], [ActivityFactor], [Description], [CreatedBy], [CreatedDate])
                    VALUES
                        ('ACT001', 'Sedentary', 1.2, 'Little or no exercise', 'SYSTEM', GETDATE()),
                        ('ACT002', 'Lightly Active', 1.375, 'Light exercise 1 to 3 days per week', 'SYSTEM', GETDATE()),
                        ('ACT003', 'Moderately Active', 1.55, 'Moderate exercise 3 to 5 days per week', 'SYSTEM', GETDATE()),
                        ('ACT004', 'Very Active', 1.725, 'Hard exercise 6 to 7 days per week', 'SYSTEM', GETDATE()),
                        ('ACT005', 'Extremely Active', 1.9, 'Very hard exercise or physical job', 'SYSTEM', GETDATE());
                END;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Setup_NutritionGoals', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Setup_NutritionGoals] (
                        [RowStamp] numeric(18,0) IDENTITY(1,1) NOT NULL,
                        [GoalId] varchar(30) NOT NULL,
                        [GoalName] varchar(100) NOT NULL,
                        [CalorieAdjustment] decimal(10,2) NULL,
                        [ProteinPerKg] decimal(10,2) NULL,
                        [FatPercentage] decimal(5,2) NULL,
                        [CarbPercentage] decimal(5,2) NULL,
                        [Description] varchar(500) NULL,
                        [CreatedBy] varchar(50) NULL,
                        [CreatedDate] datetime NULL,
                        [ModifiedBy] varchar(50) NULL,
                        [ModifiedDate] datetime NULL,
                        CONSTRAINT [PK_Setup_NutritionGoals] PRIMARY KEY ([RowStamp]),
                        CONSTRAINT [UQ_Setup_NutritionGoals_GoalId] UNIQUE ([GoalId])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM [dbo].[Setup_NutritionGoals])
                BEGIN
                    INSERT INTO [dbo].[Setup_NutritionGoals] ([GoalId], [GoalName], [CalorieAdjustment], [ProteinPerKg], [FatPercentage], [CarbPercentage], [Description], [CreatedBy], [CreatedDate])
                    VALUES
                        ('GOAL001', 'Lose Weight', -400, 2, 25, 45, 'Reduce body weight and improve body composition.', 'SYSTEM', GETDATE()),
                        ('GOAL002', 'Maintain Weight', 0, 1.6, 30, 50, 'Maintain your current weight and stay healthy.', 'SYSTEM', GETDATE()),
                        ('GOAL003', 'Gain Weight', 300, 1.6, 30, 50, 'Increase body weight in a healthy way.', 'SYSTEM', GETDATE()),
                        ('GOAL004', 'Build Muscle', 200, 2, 25, 50, 'Build strength and increase muscle mass.', 'SYSTEM', GETDATE());
                END;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Setup_ServingUnit', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Setup_ServingUnit] (
                        [RowStamp] numeric(18,0) IDENTITY(1,1) NOT NULL,
                        [ServingUnitId] varchar(30) NOT NULL,
                        [ServingUnitName] varchar(50) NOT NULL,
                        [Description] varchar(150) NULL,
                        [CreatedBy] varchar(50) NULL,
                        [CreatedDate] datetime NULL,
                        [ModifiedBy] varchar(50) NULL,
                        [ModifiedDate] datetime NULL,
                        CONSTRAINT [PK_Setup_ServingUnit] PRIMARY KEY ([RowStamp]),
                        CONSTRAINT [UQ_Setup_ServingUnit_ServingUnitId] UNIQUE ([ServingUnitId])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM [dbo].[Setup_ServingUnit])
                BEGIN
                    INSERT INTO [dbo].[Setup_ServingUnit] ([ServingUnitId], [ServingUnitName], [Description], [CreatedBy], [CreatedDate])
                    VALUES
                        ('SU001', 'Gram', 'Weight measured in grams', 'SYSTEM', GETDATE()),
                        ('SU002', 'Piece', 'Individual piece or item', 'SYSTEM', GETDATE()),
                        ('SU003', 'Cup', 'Standard cup measurement', 'SYSTEM', GETDATE()),
                        ('SU004', 'Tablespoon', 'Standard tablespoon measurement', 'SYSTEM', GETDATE()),
                        ('SU005', 'Teaspoon', 'Standard teaspoon measurement', 'SYSTEM', GETDATE()),
                        ('SU006', 'Slice', 'Individual slice', 'SYSTEM', GETDATE()),
                        ('SU007', 'Bowl', 'Standard bowl serving', 'SYSTEM', GETDATE());
                END;
                """);

            // InitialCreate made Setup_FoodCategory without the audit columns. This is a separate batch
            // because the insert below only compiles once the columns exist.
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Setup_FoodCategory', N'U') IS NOT NULL
                BEGIN
                    IF COL_LENGTH(N'dbo.Setup_FoodCategory', N'CreatedBy') IS NULL
                        ALTER TABLE [dbo].[Setup_FoodCategory] ADD [CreatedBy] varchar(50) NULL;
                    IF COL_LENGTH(N'dbo.Setup_FoodCategory', N'CreatedDate') IS NULL
                        ALTER TABLE [dbo].[Setup_FoodCategory] ADD [CreatedDate] datetime NULL;
                    IF COL_LENGTH(N'dbo.Setup_FoodCategory', N'ModifiedBy') IS NULL
                        ALTER TABLE [dbo].[Setup_FoodCategory] ADD [ModifiedBy] varchar(50) NULL;
                    IF COL_LENGTH(N'dbo.Setup_FoodCategory', N'ModifiedDate') IS NULL
                        ALTER TABLE [dbo].[Setup_FoodCategory] ADD [ModifiedDate] datetime NULL;
                END;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Setup_FoodCategory', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Setup_FoodCategory] (
                        [RowStamp] numeric(18,0) IDENTITY(1,1) NOT NULL,
                        [CategoryId] varchar(30) NOT NULL,
                        [CategoryName] varchar(100) NOT NULL,
                        [Description] varchar(250) NULL,
                        [CreatedBy] varchar(50) NULL,
                        [CreatedDate] datetime NULL,
                        [ModifiedBy] varchar(50) NULL,
                        [ModifiedDate] datetime NULL,
                        CONSTRAINT [PK_Setup_FoodCategory] PRIMARY KEY ([RowStamp]),
                        CONSTRAINT [UQ_Setup_FoodCategory_CategoryId] UNIQUE ([CategoryId])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM [dbo].[Setup_FoodCategory])
                BEGIN
                    INSERT INTO [dbo].[Setup_FoodCategory] ([CategoryId], [CategoryName], [Description], [CreatedBy], [CreatedDate])
                    VALUES
                        ('FC001', 'Meat', 'Chicken, beef, pork and other meats', 'SYSTEM', GETDATE()),
                        ('FC002', 'Fish', 'Fresh and processed fish', 'SYSTEM', GETDATE()),
                        ('FC003', 'Seafood', 'Shrimp, crab and other seafood', 'SYSTEM', GETDATE()),
                        ('FC004', 'Eggs', 'Chicken eggs and other eggs', 'SYSTEM', GETDATE()),
                        ('FC005', 'Grains', 'Rice, oats, bread and other grains', 'SYSTEM', GETDATE()),
                        ('FC006', 'Vegetables', 'Fresh and cooked vegetables', 'SYSTEM', GETDATE()),
                        ('FC007', 'Fruits', 'Fresh and dried fruits', 'SYSTEM', GETDATE()),
                        ('FC008', 'Dairy', 'Milk, yogurt and cheese', 'SYSTEM', GETDATE()),
                        ('FC009', 'Nuts', 'Almonds, peanuts and other nuts', 'SYSTEM', GETDATE()),
                        ('FC010', 'Seeds', 'Chia, flax and other seeds', 'SYSTEM', GETDATE()),
                        ('FC011', 'Legumes', 'Beans, lentils and similar foods', 'SYSTEM', GETDATE()),
                        ('FC012', 'Plant Protein', 'Tofu, tempeh and plant-based protein', 'SYSTEM', GETDATE()),
                        ('FC013', 'Spread', 'Peanut butter and similar spreads', 'SYSTEM', GETDATE());
                END;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'dbo.Setup_MealType', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Setup_MealType] (
                        [RowStamp] numeric(18,0) IDENTITY(1,1) NOT NULL,
                        [MealTypeId] varchar(30) NOT NULL,
                        [MealTypeName] varchar(100) NOT NULL,
                        [SortOrder] int NOT NULL,
                        [Description] varchar(250) NULL,
                        [CreatedBy] varchar(50) NULL,
                        [CreatedDate] datetime NULL,
                        [ModifiedBy] varchar(50) NULL,
                        [ModifiedDate] datetime NULL,
                        CONSTRAINT [PK_Setup_MealType] PRIMARY KEY ([RowStamp]),
                        CONSTRAINT [UQ_Setup_MealType_MealTypeId] UNIQUE ([MealTypeId])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM [dbo].[Setup_MealType])
                BEGIN
                    INSERT INTO [dbo].[Setup_MealType] ([MealTypeId], [MealTypeName], [SortOrder], [Description], [CreatedBy], [CreatedDate])
                    VALUES
                        ('MT001', 'Breakfast', 1, 'First meal of the day', 'SYSTEM', GETDATE()),
                        ('MT002', 'Morning Snack', 2, 'Light meal between breakfast and lunch', 'SYSTEM', GETDATE()),
                        ('MT003', 'Lunch', 3, 'Main midday meal', 'SYSTEM', GETDATE()),
                        ('MT004', 'Afternoon Snack', 4, 'Light meal between lunch and dinner', 'SYSTEM', GETDATE()),
                        ('MT005', 'Dinner', 5, 'Main evening meal', 'SYSTEM', GETDATE());
                END;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "AddSetupTables may have adopted existing setup tables. Rollback would risk deleting their data.");
        }
    }
}
