using System;
using ScavengerBug.Logic;

// 演示核心循环：拾荒 → 拆解 → 制作
var (items, recipes) = SampleData.Build();
var inv = new Inventory(items, slotCount: 20, maxWeight: 50f);
var craft = new Crafting(items, recipes, inv, seed: 42);

EventBus.Subscribe<ItemPickedEvent>(e => Console.WriteLine($"[拾取] {Name(e.itemId)} x{e.count}"));
EventBus.Subscribe<ItemCraftedEvent>(e => Console.WriteLine($"[制作] {Name(e.itemId)} x{e.count}"));
EventBus.Subscribe<ItemDisassembledEvent>(e => Console.WriteLine($"[拆解] {Name(e.sourceItemId)}"));

Console.WriteLine("=== 拾荒虫记 MVP 核心循环演示 ===\n");

Console.WriteLine(">> 场景 1：在垃圾堆拾荒");
Pick("wire", 6); Pick("bottle_cap", 4); Pick("nail", 8);
Pick("battery", 1); Pick("gear", 0); // gear=0 会被跳过
Pick("watch_part", 2);

DumpInv();

Console.WriteLine("\n>> 场景 2：在工作台拆解手表零件（2 次）");
craft.Disassemble("watch_part");
craft.Disassemble("watch_part");
DumpInv();

Console.WriteLine("\n>> 场景 3：制作基础储物箱 + 照明灯");
var rStorage = FindRecipe("storage_box");
var rLamp    = FindRecipe("lamp");
Console.WriteLine($"能做储物箱？{craft.CanCraft(rStorage, CraftingStationType.BasicWorkbench)}");
craft.Craft(rStorage, CraftingStationType.BasicWorkbench);
Console.WriteLine($"能做照明灯？{craft.CanCraft(rLamp, CraftingStationType.BasicWorkbench)}");
craft.Craft(rLamp, CraftingStationType.BasicWorkbench);

DumpInv();

Console.WriteLine("\n=== 演示结束 ===");

// ===== helpers =====
string Name(string id) => items.Get(id)?.DisplayName ?? id;

void Pick(string id, int c)
{
    if (c <= 0) return;
    if (!inv.TryAdd(id, c)) Console.WriteLine($"[失败] 放不下 {Name(id)} x{c}");
}

Recipe FindRecipe(string id) => recipes.Recipes.Find(r => r.RecipeId == id);

void DumpInv()
{
    Console.WriteLine($"  背包(重量 {inv.CurrentWeight:F1}/{inv.MaxWeight}):");
    foreach (var s in inv.Slots)
        if (!s.IsEmpty) Console.WriteLine($"    - {Name(s.ItemId),-10} x{s.Count}");
}
