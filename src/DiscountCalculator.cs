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

namespace IndustrialLogic;

public class DiscountCalculator
{
    public void CalculateOrderDiscounts(Order order, CustomerTier customerTier)
    {
        var itemCount = order.ProductCount;
        foreach (var product in order.GetProducts())
            product.Discount = CalculateProductDiscount(product, customerTier, itemCount);
    }

    private static decimal CalculateProductDiscount(Product product, CustomerTier tier, int itemCount)
    {
        var isClearance = product.Color == Color.Yellow || product.Color == Color.Pink;
        var discount = BaseDiscount(product.Price, product.Category);
        if (isClearance) discount += ClearanceBonus(product.Price, product.Category);
        discount += TierBonus(product.Price, product.Category, isClearance, tier);
        return ApplyVolumeBonus(discount, itemCount);
    }

    private static decimal BaseDiscount(decimal price, string category)
    {
        if (price > 500)
            return category == "Clothing" ? 20 : 15;
        if (price > 100)
            return category == "Clothing" ? 10 : 8;
        return 0;
    }

    private static decimal ClearanceBonus(decimal price, string category)
    {
        if (price > 500)
            return category is "Clothing" or "Electronics" ? 5 : 7;
        if (price > 100)
            return category == "Clothing" ? 5 : 4;
        return 5;
    }

    private static decimal TierBonus(decimal price, string category, bool isClearance, CustomerTier tier)
    {
        if (tier == CustomerTier.Standard) return 0;
        if (isClearance) return ClearanceTierBonus(price, category, tier);
        var isReducedTier = price > 100 && price <= 500 && category != "Clothing";
        if (tier == CustomerTier.Platinum) return isReducedTier ? 2 : 3;
        return isReducedTier ? 1 : 2;
    }

    private static decimal ClearanceTierBonus(decimal price, string category, CustomerTier tier)
    {
        if (price <= 100)
            return tier == CustomerTier.Platinum ? 3 : 2;
        if (category == "Clothing")
            return tier == CustomerTier.Platinum ? 5 : 3;
        if (category == "Electronics")
            return tier == CustomerTier.Platinum ? 4 : 2;
        if (price > 500)
            return tier == CustomerTier.Platinum ? 3 : 1;
        return tier == CustomerTier.Platinum ? 4 : 2;
    }

    private static decimal ApplyVolumeBonus(decimal discount, int itemCount)
    {
        if (discount == 0) return 0;
        if (itemCount > 10) return Math.Min(discount + 3, 35);
        if (itemCount > 5) return Math.Min(discount + 2, 30);
        return discount;
    }

    public static decimal ApplyDiscount(Product product)
    {
        var price = product.Price;
        var discount = product.Discount;
        if (discount <= 0) return price;
        if (discount >= 100) return 0;
        return price * (1 - discount / 100);
    }

    public static string FormatDiscount(decimal discount)
    {
        return $"{discount:0}%";
    }
}
