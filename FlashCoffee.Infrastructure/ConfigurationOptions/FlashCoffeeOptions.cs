namespace FlashCoffee.Infrastructure.ConfigurationOptions;

public class FlashCoffeeOptions
{
    public ConnectionStringsOptions ConnectionStrings { get; set; } = new ConnectionStringsOptions();
}

public class ConnectionStringsOptions
{
    public string Question { get; set; } = string.Empty;
}