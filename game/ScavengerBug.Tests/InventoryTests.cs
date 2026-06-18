using Xunit;
using ScavengerBug.Logic;

namespace ScavengerBug.Tests;

public class InventoryTests
{
    private static (ItemDatabase, Inventory) Make()
    {
        var db = new ItemDatabase();
        db.Add(new ItemDef { Id = "wire", DisplayName = "铁丝", Weight = 0.1f, MaxStack = 10 });
        db.Add(new ItemDef { Id = "gear", DisplayName = "齿轮", Weight = 0.5f, MaxStack = 5 });
        return (db, new Inventory(db, slotCount: 4, maxWeight: 5f));
    }

    [Fact]
    public void TryAdd_Stacks_Respects_MaxStack()
    {
        var (_, inv) = Make();
        Assert.True(inv.TryAdd("wire", 15));           // 10 + 5
        Assert.Equal(15, inv.GetCount("wire"));
        Assert.Equal(10, inv.Slots[0].Count);
        Assert.Equal(5,  inv.Slots[1].Count);
    }

    [Fact]
    public void TryAdd_Fails_When_Over_Weight()
    {
        var (_, inv) = Make();
        // 5f 上限，gear=0.5 每个 → 最多 10 个；尝试加 11 个必须失败
        Assert.False(inv.TryAdd("gear", 11));
        Assert.Equal(0, inv.GetCount("gear"));
    }

    [Fact]
    public void TryRemove_Consumes_Across_Slots()
    {
        var (_, inv) = Make();
        inv.TryAdd("wire", 15);
        Assert.True(inv.TryRemove("wire", 12));
        Assert.Equal(3, inv.GetCount("wire"));
    }

    [Fact]
    public void HasRoomFor_Correctly_Detects_Full()
    {
        var (_, inv) = Make();
        inv.TryAdd("wire", 40);          // 4 槽 × 10 = 40 上限槽位，但重量=4f 达标
        Assert.False(inv.HasRoomFor("wire", 1));
    }
}
