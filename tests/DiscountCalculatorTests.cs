// ***************************************************************************
// Copyright (c) 2026, Industrial Logic, Inc., All Rights Reserved.
//
// This code is the exclusive property of Industrial Logic, Inc. It may ONLY be
// used by students during Industrial Logic's workshops or by individuals
// who are being coached by Industrial Logic on a project.
//
// This code may NOT be copied or used for any other purpose without the prior
// written consent of Industrial Logic, Inc.
// ****************************************************************************

using Xunit;

namespace IndustrialLogic.Tests;

public class DiscountCalculatorTests
{
    private static decimal DiscountFor(
        decimal price,
        CustomerTier tier,
        string category = "Toys",
        Color color = Color.Red,
        int itemCount = 1)
    {
        var order = new Order("order1");
        for (var i = 0; i < itemCount; i++)
            order.AddProduct(new Product($"p{i}", "Test", color, price, ProductSize.Medium, 0, category));
        new DiscountCalculator().CalculateOrderDiscounts(order, tier);
        return order.GetProduct(0).Discount;
    }

    [Fact]
    public void Under100_Standard_NoClearance() =>
        Assert.Equal(0, DiscountFor(50, CustomerTier.Standard));

    [Fact]
    public void Under100_Standard_Clearance() =>
        Assert.Equal(5, DiscountFor(50, CustomerTier.Standard, color: Color.Yellow));

    [Fact]
    public void Under100_Gold_Clearance() =>
        Assert.Equal(7, DiscountFor(50, CustomerTier.Gold, color: Color.Yellow));

    [Fact]
    public void Under100_Platinum_Clearance() =>
        Assert.Equal(8, DiscountFor(50, CustomerTier.Platinum, color: Color.Pink));

    [Fact]
    public void Under100_Platinum_NoClearance() =>
        Assert.Equal(3, DiscountFor(50, CustomerTier.Platinum));

    [Fact]
    public void Under100_Gold_NoClearance() =>
        Assert.Equal(2, DiscountFor(50, CustomerTier.Gold));

    [Fact]
    public void Mid_Standard_Clothing_NoClearance() =>
        Assert.Equal(10, DiscountFor(200, CustomerTier.Standard, "Clothing"));

    [Fact]
    public void Mid_Standard_Clothing_Clearance() =>
        Assert.Equal(15, DiscountFor(200, CustomerTier.Standard, "Clothing", Color.Yellow));

    [Fact]
    public void Mid_Platinum_Clothing_Clearance() =>
        Assert.Equal(20, DiscountFor(200, CustomerTier.Platinum, "Clothing", Color.Yellow));

    [Fact]
    public void Mid_Gold_Clothing_Clearance() =>
        Assert.Equal(18, DiscountFor(200, CustomerTier.Gold, "Clothing", Color.Pink));

    [Fact]
    public void Mid_Platinum_Clothing_NoClearance() =>
        Assert.Equal(13, DiscountFor(200, CustomerTier.Platinum, "Clothing"));

    [Fact]
    public void Mid_Gold_Clothing_NoClearance() =>
        Assert.Equal(12, DiscountFor(200, CustomerTier.Gold, "Clothing"));

    [Fact]
    public void Mid_Standard_Electronics_NoClearance() =>
        Assert.Equal(8, DiscountFor(200, CustomerTier.Standard, "Electronics"));

    [Fact]
    public void Mid_Standard_Electronics_Clearance() =>
        Assert.Equal(12, DiscountFor(200, CustomerTier.Standard, "Electronics", Color.Yellow));

    [Fact]
    public void Mid_Platinum_Electronics_Clearance() =>
        Assert.Equal(16, DiscountFor(200, CustomerTier.Platinum, "Electronics", Color.Pink));

    [Fact]
    public void Mid_Gold_Electronics_Clearance() =>
        Assert.Equal(14, DiscountFor(200, CustomerTier.Gold, "Electronics", Color.Yellow));

    [Fact]
    public void Mid_Platinum_Electronics_NoClearance() =>
        Assert.Equal(10, DiscountFor(200, CustomerTier.Platinum, "Electronics"));

    [Fact]
    public void Mid_Gold_Electronics_NoClearance() =>
        Assert.Equal(9, DiscountFor(200, CustomerTier.Gold, "Electronics"));

    [Fact]
    public void Mid_Standard_Other_Clearance() =>
        Assert.Equal(12, DiscountFor(200, CustomerTier.Standard, "Kitchen", Color.Yellow));

    [Fact]
    public void Mid_Platinum_Other_NoClearance() =>
        Assert.Equal(10, DiscountFor(200, CustomerTier.Platinum, "Kitchen"));

    [Fact]
    public void Over500_Standard_Clothing_NoClearance() =>
        Assert.Equal(20, DiscountFor(600, CustomerTier.Standard, "Clothing"));

    [Fact]
    public void Over500_Standard_Clothing_Clearance() =>
        Assert.Equal(25, DiscountFor(600, CustomerTier.Standard, "Clothing", Color.Yellow));

    [Fact]
    public void Over500_Platinum_Clothing_Clearance() =>
        Assert.Equal(30, DiscountFor(600, CustomerTier.Platinum, "Clothing", Color.Pink));

    [Fact]
    public void Over500_Gold_Clothing_Clearance() =>
        Assert.Equal(28, DiscountFor(600, CustomerTier.Gold, "Clothing", Color.Yellow));

    [Fact]
    public void Over500_Platinum_Clothing_NoClearance() =>
        Assert.Equal(23, DiscountFor(600, CustomerTier.Platinum, "Clothing"));

    [Fact]
    public void Over500_Gold_Clothing_NoClearance() =>
        Assert.Equal(22, DiscountFor(600, CustomerTier.Gold, "Clothing"));

    [Fact]
    public void Over500_Standard_Electronics_NoClearance() =>
        Assert.Equal(15, DiscountFor(600, CustomerTier.Standard, "Electronics"));

    [Fact]
    public void Over500_Standard_Electronics_Clearance() =>
        Assert.Equal(20, DiscountFor(600, CustomerTier.Standard, "Electronics", Color.Yellow));

    [Fact]
    public void Over500_Platinum_Electronics_Clearance() =>
        Assert.Equal(24, DiscountFor(600, CustomerTier.Platinum, "Electronics", Color.Pink));

    [Fact]
    public void Over500_Gold_Electronics_Clearance() =>
        Assert.Equal(22, DiscountFor(600, CustomerTier.Gold, "Electronics", Color.Yellow));

    [Fact]
    public void Over500_Platinum_Electronics_NoClearance() =>
        Assert.Equal(18, DiscountFor(600, CustomerTier.Platinum, "Electronics"));

    [Fact]
    public void Over500_Gold_Electronics_NoClearance() =>
        Assert.Equal(17, DiscountFor(600, CustomerTier.Gold, "Electronics"));

    [Fact]
    public void Over500_Standard_Other_NoClearance() =>
        Assert.Equal(15, DiscountFor(600, CustomerTier.Standard, "Toys"));

    [Fact]
    public void Over500_Standard_Other_Clearance() =>
        Assert.Equal(22, DiscountFor(600, CustomerTier.Standard, "Toys", Color.Yellow));

    [Fact]
    public void Over500_Platinum_Other_Clearance() =>
        Assert.Equal(25, DiscountFor(600, CustomerTier.Platinum, "Toys", Color.Pink));

    [Fact]
    public void Over500_Gold_Other_Clearance() =>
        Assert.Equal(23, DiscountFor(600, CustomerTier.Gold, "Toys", Color.Yellow));

    [Fact]
    public void Over500_Platinum_Other_NoClearance() =>
        Assert.Equal(18, DiscountFor(600, CustomerTier.Platinum, "Toys"));

    [Fact]
    public void Over500_Gold_Other_NoClearance() =>
        Assert.Equal(17, DiscountFor(600, CustomerTier.Gold, "Toys"));

    [Fact]
    public void Volume_6Items() =>
        Assert.Equal(12, DiscountFor(200, CustomerTier.Standard, "Clothing", itemCount: 6));

    [Fact]
    public void Volume_11Items() =>
        Assert.Equal(13, DiscountFor(200, CustomerTier.Standard, "Clothing", itemCount: 11));

    [Fact]
    public void Volume_6Items_Cap() =>
        Assert.Equal(30, DiscountFor(600, CustomerTier.Platinum, "Clothing", Color.Yellow, 6));

    [Fact]
    public void Volume_11Items_NoCap() =>
        Assert.Equal(33, DiscountFor(600, CustomerTier.Platinum, "Clothing", Color.Yellow, 11));

    [Fact]
    public void ApplyDiscount_20Percent()
    {
        var product = new Product("p1", "Test", Color.Red, 100, ProductSize.Medium);
        product.Discount = 20;
        Assert.Equal(80, DiscountCalculator.ApplyDiscount(product));
    }

    [Fact]
    public void FormatDiscount_25() =>
        Assert.Equal("25%", DiscountCalculator.FormatDiscount(25));
}
