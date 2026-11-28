using Xunit;

namespace App.Tests;

public class ItemServiceTests
{
    [Fact]
    public void CreateTrimsAndNumbers()
    {
        var items = new ItemService();

        Assert.Equal(new Item(1, "first"), items.Create("  first  "));
        Assert.Equal(2, items.Create("second").Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void CreateRejectsEmptyName(string? name)
    {
        var error = Assert.Throws<InvalidItemException>(() => new ItemService().Create(name));

        Assert.Equal("name is required", error.Message);
    }

    [Fact]
    public void CreateRejectsLongName()
    {
        Assert.Throws<InvalidItemException>(() => new ItemService().Create(new string('a', 41)));
    }

    [Fact]
    public void GetUnknownIsNull()
    {
        Assert.Null(new ItemService().Get(9));
    }

    [Fact]
    public void ListReturnsCreatedItems()
    {
        var items = new ItemService();
        items.Create("a");
        items.Create("b");

        Assert.Equal(2, items.List().Count);
    }
}
