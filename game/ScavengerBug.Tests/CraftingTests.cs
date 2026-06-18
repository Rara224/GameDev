using Xunit;
using ScavengerBug.Logic;

namespace ScavengerBug.Tests;

public class CraftingTests
{
    [Fact]
    public void Craft_Storage_Box_Consumes_Ingredients()
    {
        var (items, recipes) = SampleData.Build();
        var inv = new Inventory(items);
        var craft = new Crafting(items, recipes, inv, seed: 1);

        inv.TryAdd("wire", 3);
        inv.TryAdd("bottle_cap", 2);
        inv.TryAdd("nail", 4);

        var r = recipes.Recipes.Find(x => x.RecipeId == "storage_box");
        Assert.True(craft.CanCraft(r, CraftingStationType.BasicWorkbench));
        Assert.True(craft.Craft(r, CraftingStationType.BasicWorkbench));

        Assert.Equal(0, inv.GetCount("wire"));
        Assert.Equal(0, inv.GetCount("bottle_cap"));
        Assert.Equal(0, inv.GetCount("nail"));
        Assert.Equal(1, inv.GetCount("storage_box"));
    }

    [Fact]
    public void Craft_Fails_When_Wrong_Station()
    {
        var (items, recipes) = SampleData.Build();
        var inv = new Inventory(items);
        var craft = new Crafting(items, recipes, inv, seed: 1);
        inv.TryAdd("wire", 3); inv.TryAdd("bottle_cap", 2); inv.TryAdd("nail", 4);

        var r = recipes.Recipes.Find(x => x.RecipeId == "storage_box");
        Assert.False(craft.CanCraft(r, CraftingStationType.MechanicTable));
    }

    [Fact]
    public void Disassemble_WatchPart_Yields_Materials()
    {
        var (items, recipes) = SampleData.Build();
        var inv = new Inventory(items);
        var craft = new Crafting(items, recipes, inv, seed: 42);   // 固定随机种子
        inv.TryAdd("watch_part", 1);

        Assert.True(craft.Disassemble("watch_part"));
        Assert.Equal(0, inv.GetCount("watch_part"));
        // gear 概率 1.0 → 必有 1-3 个
        Assert.InRange(inv.GetCount("gear"), 1, 3);
    }

    [Fact]
    public void Disassemble_Fails_For_NonDisassemblable()
    {
        var (items, recipes) = SampleData.Build();
        var inv = new Inventory(items);
        var craft = new Crafting(items, recipes, inv);
        inv.TryAdd("wire", 1);
        Assert.False(craft.Disassemble("wire"));
    }
}
