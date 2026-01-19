
public class Item
{
    public string Name { get; }
    public decimal Price { get; }
    public string Description { get; }

    public Item(string name, decimal price, string description = "")
    {
        Name = name;
        Price = price;
        Description = description;
    }

    public override string ToString()
    {
        return $"{Name} - {Price} монет";
    }
}
