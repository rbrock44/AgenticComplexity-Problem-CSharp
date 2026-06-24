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
        {
            var discount = 0m;
            var price = product.Price;
            var color = product.Color;
            var category = product.Category;
            var isClearance = color == Color.Yellow || color == Color.Pink;

            if (price > 500)
            {
                if (category == "Clothing")
                {
                    discount = 20;
                    if (isClearance)
                    {
                        discount = 25;
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 30;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 28;
                        }
                    }
                    else
                    {
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 23;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 22;
                        }
                    }
                }
                else if (category == "Electronics")
                {
                    discount = 15;
                    if (isClearance)
                    {
                        discount = 20;
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 24;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 22;
                        }
                    }
                    else
                    {
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 18;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 17;
                        }
                    }
                }
                else
                {
                    discount = 15;
                    if (isClearance)
                    {
                        discount = 22;
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 25;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 23;
                        }
                    }
                    else
                    {
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 18;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 17;
                        }
                    }
                }
            }
            else if (price > 100)
            {
                if (category == "Clothing")
                {
                    discount = 10;
                    if (isClearance)
                    {
                        discount = 15;
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 20;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 18;
                        }
                    }
                    else
                    {
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 13;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 12;
                        }
                    }
                }
                else if (category == "Electronics")
                {
                    discount = 8;
                    if (isClearance)
                    {
                        discount = 12;
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 16;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 14;
                        }
                    }
                    else
                    {
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 10;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 9;
                        }
                    }
                }
                else
                {
                    discount = 8;
                    if (isClearance)
                    {
                        discount = 12;
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 16;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 14;
                        }
                    }
                    else
                    {
                        if (customerTier == CustomerTier.Platinum)
                        {
                            discount = 10;
                        }
                        else if (customerTier == CustomerTier.Gold)
                        {
                            discount = 9;
                        }
                    }
                }
            }
            else
            {
                if (isClearance)
                {
                    discount = 5;
                    if (customerTier == CustomerTier.Platinum)
                    {
                        discount = 8;
                    }
                    else if (customerTier == CustomerTier.Gold)
                    {
                        discount = 7;
                    }
                }
                else
                {
                    if (customerTier == CustomerTier.Platinum)
                    {
                        discount = 3;
                    }
                    else if (customerTier == CustomerTier.Gold)
                    {
                        discount = 2;
                    }
                }
            }

            if (itemCount > 10 && discount > 0)
            {
                discount += 3;
                if (discount > 35)
                {
                    discount = 35;
                }
            }
            else if (itemCount > 5 && discount > 0)
            {
                discount += 2;
                if (discount > 30)
                {
                    discount = 30;
                }
            }

            product.Discount = discount;
        }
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
