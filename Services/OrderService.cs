using YikiYikiGang.Models;

namespace YikiYikiGang.Services;

public class OrderService
{
    public Order? Current { get; set; }
    public Order? Completed { get; private set; }

    public Order Create(CartService cart, string name, string phone, string city, string address, PayMethod method)
    {
        var lines = cart.Lines
            .Select(l => (p: Catalog.Find(l.Key), q: l.Value))
            .Where(x => x.p is not null)
            .Select(x => new OrderLine(x.p!.Name, x.q, x.p.Price))
            .ToList();

        Current = new Order
        {
            Number = "YYG-" + Random.Shared.Next(100000, 999999),
            Name = name, Phone = phone, City = city, Address = address,
            Method = method, Lines = lines
        };
        return Current;
    }

    // Manual mode: the customer sends the money themselves and enters the transaction ID.
    // The shop owner checks the ID against the Airtel Money / TNM Mpamba statement.
    // To take payments automatically, call a backend API here (see README).
    public void Complete(Order order, string payerPhone, string transactionId)
    {
        order.PayerPhone = payerPhone;
        order.TransactionId = transactionId;
        order.Status = "Awaiting payment confirmation";
        Completed = order;
        Current = null;
    }
}
