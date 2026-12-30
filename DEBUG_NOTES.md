# Debug notes

1. GetDiscount: coupon was null on Bill 1. Used coupon?.ToUpper().
2. GetSubtotal: the loop started at 1. Changed it to 0.
3. GetDiscount: used > for a "1000 or more" rule. Changed it to >=.
4. GetDiscount: 10 / 100 is 0 for int values. Used subtotal * 10 / 100.
5. GetTotal: GST used the full subtotal. Now uses the amount after discount.

## Copilot check

Copilot said that coupon is null when no coupon is given. I set a breakpoint in GetDiscount and saw coupon = null for Bill 1.