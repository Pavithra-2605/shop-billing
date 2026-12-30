namespace ShopBilling.Core;

public class BillingService
{
    public decimal GetSubtotal(List<CartItem> items)
    {
        decimal subtotal = 0;

        for (int i = 0; i < items.Count; i++)
        {
            subtotal += items[i].Price * items[i].Quantity;
        }

        return subtotal;
    }

    public decimal GetDiscount(decimal subtotal, string? coupon)
    {
        if (coupon?.ToUpper() == "SAVE10" && subtotal >= 1000)
        {
            return subtotal * 10 / 100;
        }

        return 0;
    }

    public decimal GetTotal(decimal subtotal, decimal discount)
    {
        decimal taxable = subtotal - discount;
        decimal gst = taxable * 0.18m;
        return taxable + gst;
    }
}