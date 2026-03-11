using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Models;

public static class DbInitializer
{
    public static void Initialize(SooqcomContext db)
    {
        var scriptApplied = TryApplyBakSqlIfConfigured(db);

        if (!scriptApplied)
        {
            db.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'[dbo].[TbCategory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbCategory](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(MAX) NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        [Photo] NVARCHAR(MAX) NOT NULL
    );
END

IF OBJECT_ID(N'[dbo].[TbProduct]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbProduct](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(MAX) NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        [Price] DECIMAL(18,0) NOT NULL,
        [Photo] NVARCHAR(MAX) NOT NULL,
        [CatId] INT NOT NULL,
        CONSTRAINT [FK_TbProduct_TbCategory] FOREIGN KEY([CatId]) REFERENCES [dbo].[TbCategory]([Id])
    );
END

IF OBJECT_ID(N'[dbo].[TbReview]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbReview](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(MAX) NULL,
        [Email] NVARCHAR(100) NULL,
        [Supject] NVARCHAR(MAX) NULL,
        [Description] NVARCHAR(MAX) NULL
    );
END

IF OBJECT_ID(N'[dbo].[TbCart]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbCart](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] NVARCHAR(MAX) NOT NULL,
        [Qty] INT NOT NULL,
        [productId] INT NOT NULL,
        CONSTRAINT [FK_TbCart_TbProduct] FOREIGN KEY([productId]) REFERENCES [dbo].[TbProduct]([Id])
    );
END

IF OBJECT_ID(N'[dbo].[TbUser]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbUser](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [FullName] NVARCHAR(200) NOT NULL,
        [Email] NVARCHAR(200) NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(200) NOT NULL,
        [IsAdmin] BIT NOT NULL DEFAULT(0)
    );
END

IF OBJECT_ID(N'[dbo].[TbOrder]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbOrder](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] INT NOT NULL,
        [OrderDate] DATETIME2 NOT NULL,
        [TotalAmount] DECIMAL(18,2) NOT NULL,
        [Status] NVARCHAR(50) NOT NULL,
        CONSTRAINT [FK_TbOrder_TbUser] FOREIGN KEY([UserId]) REFERENCES [dbo].[TbUser]([Id])
    );
END

IF OBJECT_ID(N'[dbo].[TbOrderItem]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbOrderItem](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [OrderId] INT NOT NULL,
        [ProductId] INT NOT NULL,
        [Qty] INT NOT NULL,
        [UnitPrice] DECIMAL(18,2) NOT NULL,
        CONSTRAINT [FK_TbOrderItem_TbOrder] FOREIGN KEY([OrderId]) REFERENCES [dbo].[TbOrder]([Id]),
        CONSTRAINT [FK_TbOrderItem_TbProduct] FOREIGN KEY([ProductId]) REFERENCES [dbo].[TbProduct]([Id])
    );
END

IF OBJECT_ID(N'[dbo].[TbProductImage]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbProductImage](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ProductId] INT NOT NULL,
        [ImageUrl] NVARCHAR(500) NOT NULL,
        CONSTRAINT [FK_TbProductImage_TbProduct] FOREIGN KEY([ProductId]) REFERENCES [dbo].[TbProduct]([Id])
    );
END");

        }

        if (!db.TbUsers.Any(x => x.Email == "admin@gmail.com"))
        {
            db.TbUsers.Add(new TbUser
            {
                FullName = "Main Admin",
                Email = "admin@gmail.com",
                PasswordHash = HashPassword("1234567"),
                IsAdmin = true
            });
            db.SaveChanges();
        }
    }

    private static bool TryApplyBakSqlIfConfigured(SooqcomContext db)
    {
        if (db.TbCategories.Any())
        {
            return false;
        }

        var scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "bak2.sql");
        if (!File.Exists(scriptPath))
        {
            return false;
        }

        var content = File.ReadAllText(scriptPath);
        if (string.IsNullOrWhiteSpace(content))
        {
            return false;
        }

        var batches = Regex.Split(content, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        foreach (var batch in batches)
        {
            var normalized = batch.ToUpperInvariant();

            if (normalized.StartsWith("USE [MASTER]") ||
                normalized.StartsWith("CREATE DATABASE") ||
                normalized.StartsWith("ALTER DATABASE") ||
                normalized.Contains("FILENAME = N'C:\\") ||
                normalized.StartsWith("IF (1 = FULLTEXTSERVICEPROPERTY") ||
                normalized.Contains("SP_FULLTEXT_DATABASE"))
            {
                continue;
            }

            if (normalized.StartsWith("USE [SOOQCOM]") || normalized.StartsWith("USE [DB44180]"))
            {
                continue;
            }

            try
            {
                db.Database.ExecuteSqlRaw(batch);
            }
            catch
            {
            }
        }

        return db.TbCategories.Any() || db.TbProducts.Any();
    }

    public static string HashPassword(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}
