using System.Collections.Generic;
using System.IO;
using Xunit;
using ScavengerBug.Logic;

namespace ScavengerBug.Tests;

public class BuildingTests
{
    private static BuildingGrid MakeGrid()
    {
        var g = new BuildingGrid(10, 10);
        g.RegisterDef(new BuildingDef
        {
            Id = "workbench", DisplayName = "基础工作台", SizeX = 2, SizeY = 2,
            Cost = new List<CraftingIngredient>
            {
                new() { itemId = "wire", count = 2 },
            }
        });
        return g;
    }

    [Fact]
    public void Place_Detects_Overlap()
    {
        var g = MakeGrid();
        Assert.True(g.Place("workbench", 0, 0));
        Assert.False(g.Place("workbench", 1, 1));   // 与 (0..1, 0..1) 重叠
        Assert.True(g.Place("workbench", 2, 0));
    }

    [Fact]
    public void Place_OutOfBounds_Fails()
    {
        var g = MakeGrid();
        Assert.False(g.Place("workbench", 9, 9));   // 2x2 超界
    }

    [Fact]
    public void TryBuild_Consumes_And_Demolish_Refunds()
    {
        var (items, _) = SampleData.Build();
        var inv = new Inventory(items);
        var g = MakeGrid();
        inv.TryAdd("wire", 2);

        Assert.True(g.TryBuild("workbench", 0, 0, 0, inv));
        Assert.Equal(0, inv.GetCount("wire"));
        Assert.True(g.Demolish(0, 0, inv, 0.5f));
        Assert.Equal(1, inv.GetCount("wire"));      // 2 × 0.5 = 1
    }
}

public class SaveSystemTests
{
    [Fact]
    public void Snapshot_Restore_RoundTrips()
    {
        var (items, recipes) = SampleData.Build();
        var inv = new Inventory(items);
        inv.TryAdd("wire", 5); inv.TryAdd("gear", 2);

        var g = new BuildingGrid(10, 10);
        g.RegisterDef(new BuildingDef { Id = "box", SizeX = 1, SizeY = 1 });
        g.Place("box", 3, 4);

        var snap = SaveSystem.Snapshot(inv, g, energy: 77f, day: 3);
        var path = Path.Combine(Path.GetTempPath(), "scav_save_test.json");
        SaveSystem.Save(path, snap);

        var loaded = SaveSystem.Load(path);
        Assert.Equal(77f, loaded.Energy);
        Assert.Equal(3, loaded.InGameDay);

        var inv2 = new Inventory(items);
        var g2 = new BuildingGrid(10, 10);
        g2.RegisterDef(new BuildingDef { Id = "box", SizeX = 1, SizeY = 1 });
        SaveSystem.Restore(loaded, inv2, g2);

        Assert.Equal(5, inv2.GetCount("wire"));
        Assert.Equal(2, inv2.GetCount("gear"));
        Assert.Single(g2.Placed);
        File.Delete(path);
    }
}
