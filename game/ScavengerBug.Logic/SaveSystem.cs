using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ScavengerBug.Logic
{
    /// <summary>可序列化的存档快照。</summary>
    public class SaveData
    {
        public int Version { get; set; } = 1;
        public List<SlotSnap> Inventory { get; set; } = new();
        public List<BuildingSnap> Base { get; set; } = new();
        public float Energy { get; set; }
        public int InGameDay { get; set; }
    }

    public class SlotSnap { public string ItemId { get; set; } public int Count { get; set; } }

    public class BuildingSnap
    {
        public string BuildingId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Rotation { get; set; }
    }

    public static class SaveSystem
    {
        private static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

        public static void Save(string path, SaveData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.WriteAllText(path, JsonSerializer.Serialize(data, Opts));
        }

        public static SaveData Load(string path)
        {
            if (!File.Exists(path)) return null;
            return JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path));
        }

        public static SaveData Snapshot(Inventory inv, BuildingGrid grid, float energy, int day)
        {
            var s = new SaveData { Energy = energy, InGameDay = day };
            foreach (var slot in inv.Slots)
                if (!slot.IsEmpty) s.Inventory.Add(new SlotSnap { ItemId = slot.ItemId, Count = slot.Count });
            foreach (var b in grid.Placed)
                s.Base.Add(new BuildingSnap { BuildingId = b.BuildingId, X = b.X, Y = b.Y, Rotation = b.Rotation });
            return s;
        }

        public static void Restore(SaveData data, Inventory inv, BuildingGrid grid)
        {
            foreach (var slot in inv.Slots) { slot.ItemId = null; slot.Count = 0; }
            foreach (var s in data.Inventory) inv.TryAdd(s.ItemId, s.Count);
            grid.Clear();
            foreach (var b in data.Base) grid.Place(b.BuildingId, b.X, b.Y, b.Rotation);
        }
    }
}
