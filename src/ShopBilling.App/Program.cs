using ShopBilling.Core;

BillingService billing = new BillingService();

// Bill 1
List<CartItem> bill1 = new List<CartItem>
{
    new CartItem { Name = "Pen", Price = 100, Quantity = 10 },
    new CartItem { Name = "Book", Price = 300, Quantity = 2 }
};

// Bill 2
List<CartItem> bill2 = new List<CartItem>
{
    new CartItem { Name = "Pen", Price = 50, Quantity = 10 },
    new CartItem { Name = "Bag", Price = 500, Quantity = 1 }
};

// Bill 3
List<CartItem> bill3 = new List<CartItem>
{
    new CartItem { Name = "Pencil", Price = 50, Quantity = 1 }
};

void PrintBill(string name, List<CartItem> items, string? coupon)
{
    decimal subtotal = billing.GetSubtotal(items);
    decimal discount = billing.GetDiscount(subtotal, coupon);
    decimal total = billing.GetTotal(subtotal, discount);

    Console.WriteLine($"{name}: {subtotal:F2} | {discount:F2} | {total:F2}");
}

PrintBill("Bill 1", bill1, null);
PrintBill("Bill 2", bill2, "SAVE10");
PrintBill("Bill 3", bill3, null);