namespace OnlineStore.Shared;

public record ProductId(string Value);

public record Quantity
{
    public int Value { get; }

    public Quantity(int value)
    {
        if (value <= 0)
            throw new ArgumentException("Cantitatea trebuie sa fie > 0");
        Value = value;
    }
}

public record Money
{
    public decimal Value { get; }

    public Money(decimal value)
    {
        if (value < 0)
            throw new ArgumentException("Banii nu trebuie sa aiba o valoare negativa");
        Value = value;
    }
}

public record CustomerEmail
{
    public string Value { get; }

    public CustomerEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            throw new ArgumentException("Email invalid");
        Value = value;
    }
}

