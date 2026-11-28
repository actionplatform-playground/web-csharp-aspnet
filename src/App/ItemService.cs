namespace App;

public class InvalidItemException(string message) : Exception(message);

/// <summary>Keeps items in memory, standing in for a database or an external API. Replace the storage; keep the methods.</summary>
public class ItemService
{
    private const int MaxName = 40;

    private readonly Lock gate = new();
    private readonly SortedDictionary<int, Item> rows = [];
    private int lastId;

    public IReadOnlyList<Item> List()
    {
        lock (gate)
        {
            return [.. rows.Values];
        }
    }

    public Item? Get(int id)
    {
        lock (gate)
        {
            return rows.GetValueOrDefault(id);
        }
    }

    public Item Create(string? name)
    {
        var trimmed = name?.Trim() ?? "";

        if (trimmed.Length == 0)
        {
            throw new InvalidItemException("name is required");
        }

        if (trimmed.Length > MaxName)
        {
            throw new InvalidItemException($"name is longer than {MaxName} characters");
        }

        lock (gate)
        {
            var item = new Item(++lastId, trimmed);
            rows[item.Id] = item;

            return item;
        }
    }
}
