namespace YikiYikiGang.Models;

public enum PayMethod { Airtel, Mpamba }

public record OrderLine(string Name, int Qty, decimal Price);

public class Order
{
    public string Number { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public string Address { get; set; } = "";
    public PayMethod Method { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.Price * l.Qty);
    public string PayerPhone { get; set; } = "";
    public string TransactionId { get; set; } = "";
    public string Status { get; set; } = "Awaiting payment";
}

// PLACEHOLDERS: put your real Airtel Money and TNM Mpamba merchant numbers here.
public static class PaymentConfig
{
    public const string AirtelNumber = "0999 000 000";
    public const string MpambaNumber = "0888 000 000";
}

public static class Check
{
    // Accepts 0XXXXXXXXX or 265XXXXXXXXX (spaces, dashes and + ignored).
    public static bool Phone(string s)
    {
        var d = new string(s.Where(char.IsDigit).ToArray());
        return (d.Length == 10 && d[0] == '0') || (d.Length == 12 && d.StartsWith("265"));
    }
}
