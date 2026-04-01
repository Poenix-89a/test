using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

public class GildedRoseTests
{
    [Fact]
    public void ExampleTest()
    {
        IList<Item> Items = new List<Item> { new Item { Name = "foo", SellIn = 0, Quality = 0 } };
        GildedRose app = new GildedRose(Items, null);
        app.UpdateQuality2();
        Assert.Equal("foo", Items[0].Name);
    }

    //[Fact]
    //public void ExampleTest()
    //{
    //    IList<Item> Items = new List<Item> { new Item { Name = "foo", SellIn = 0, Quality = 0 } };
    //    GildedRose app = new GildedRose(Items, null);
    //    app.UpdateQuality2();
    //    Assert.Equal("foo", Items[0].Name);
    //}
}