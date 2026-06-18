using System.Collections.Generic;

namespace ScavengerBug.Logic
{
    public class BuildingDef
    {
        public string Id = "";
        public string DisplayName = "";
        public int SizeX = 1;
        public int SizeY = 1;
        public List<CraftingIngredient> Cost = new();
    }

    public class PlacedBuilding
    {
        public string BuildingId;
        public int X, Y;
        public int Rotation;            // 0/90/180/270
    }

    /// <summary>基地建造 MVP：2D 网格放置，支持占位碰撞检测 + 拆除返材料。</summary>
    public class BuildingGrid
    {
        public readonly int Width, Height;
        private readonly Dictionary<string, BuildingDef> _defs = new();
        private readonly int[,] _occupy;            // 存 PlacedBuilding 索引 + 1，0=空
        public readonly List<PlacedBuilding> Placed = new();

        public BuildingGrid(int w = 20, int h = 20)
        {
            Width = w; Height = h; _occupy = new int[w, h];
        }

        public BuildingGrid RegisterDef(BuildingDef def) { _defs[def.Id] = def; return this; }
        public BuildingDef GetDef(string id) => _defs.TryGetValue(id, out var d) ? d : null;

        public bool CanPlace(string buildingId, int x, int y, int rotation = 0)
        {
            var def = GetDef(buildingId);
            if (def == null) return false;
            (int sx, int sy) = RotatedSize(def, rotation);
            if (x < 0 || y < 0 || x + sx > Width || y + sy > Height) return false;
            for (int i = 0; i < sx; i++)
                for (int j = 0; j < sy; j++)
                    if (_occupy[x + i, y + j] != 0) return false;
            return true;
        }

        public bool Place(string buildingId, int x, int y, int rotation = 0)
        {
            if (!CanPlace(buildingId, x, y, rotation)) return false;
            var def = GetDef(buildingId);
            (int sx, int sy) = RotatedSize(def, rotation);
            var b = new PlacedBuilding { BuildingId = buildingId, X = x, Y = y, Rotation = rotation };
            Placed.Add(b);
            int idx = Placed.Count;
            for (int i = 0; i < sx; i++)
                for (int j = 0; j < sy; j++) _occupy[x + i, y + j] = idx;
            return true;
        }

        /// <summary>尝试从 inv 扣材料并放置。</summary>
        public bool TryBuild(string buildingId, int x, int y, int rotation, Inventory inv)
        {
            var def = GetDef(buildingId);
            if (def == null || !CanPlace(buildingId, x, y, rotation)) return false;
            foreach (var c in def.Cost)
                if (inv.GetCount(c.itemId) < c.count) return false;
            foreach (var c in def.Cost) inv.TryRemove(c.itemId, c.count);
            return Place(buildingId, x, y, rotation);
        }

        public bool Demolish(int x, int y, Inventory inv = null, float refundRatio = 0.5f)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return false;
            int idx = _occupy[x, y];
            if (idx == 0) return false;
            var b = Placed[idx - 1];
            var def = GetDef(b.BuildingId);
            (int sx, int sy) = RotatedSize(def, b.Rotation);
            for (int i = 0; i < sx; i++)
                for (int j = 0; j < sy; j++) _occupy[b.X + i, b.Y + j] = 0;
            // 不真删除列表元素（保持 index 稳定）——标记为空占位
            Placed[idx - 1] = null;
            if (inv != null && def != null)
            {
                foreach (var c in def.Cost)
                {
                    int r = (int)System.Math.Floor(c.count * refundRatio);
                    if (r > 0) inv.TryAdd(c.itemId, r);
                }
            }
            return true;
        }

        public void Clear()
        {
            for (int i = 0; i < Width; i++) for (int j = 0; j < Height; j++) _occupy[i, j] = 0;
            Placed.Clear();
        }

        private static (int, int) RotatedSize(BuildingDef def, int rotation)
        {
            return (rotation % 180 == 0) ? (def.SizeX, def.SizeY) : (def.SizeY, def.SizeX);
        }
    }
}
