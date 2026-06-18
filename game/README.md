# 拾荒虫记 / Scavenger Bug

一个昆虫视角的微观废土拾荒经营治愈游戏 MVP。

本仓库包含两条可独立使用的路径：

| 路径 | 位置 | 作用 | 依赖 |
|------|------|------|------|
| **A. 纯 C# 逻辑 + 单元测试** | `ScavengerBug.Logic` / `ScavengerBug.Sim` / `ScavengerBug.Tests` | 不依赖 Unity，可直接 `dotnet run` / `dotnet test` 验证核心循环 | .NET 10 SDK |
| **B. Unity 工程骨架** | `ScavengerBug/Assets/_Project` | 拖进 Unity 2022 LTS 即可得到可玩场景 | Unity Editor |

两条路径共享同一套设计：事件总线 + SO 数据驱动 + 背包/制作/拆解/建造/存档。

---

## 快速验证（不需要 Unity）

```bash
cd /Users/ra/Downloads/game
dotnet build ScavengerBug.sln          # 构建
dotnet test  ScavengerBug.Tests        # 12/12 测试全绿
dotnet run --project ScavengerBug.Sim  # 跑核心循环演示
```

VS Code 已配好 `.vscode/tasks.json`：`⇧⌘B` 选 `build / test / sim`。

### 当前演示内容

1. **拾荒** 铁丝/瓶盖/钉子/电池/手表零件
2. **拆解** 旧手表零件 → 齿轮 / 铁丝 / 钉子（按概率区间）
3. **制作** 基础储物箱（`3 铁丝 + 2 瓶盖 + 4 钉子`）、照明灯（`电池 + 2 铁丝 + 齿轮`）
4. **事件总线** 广播拾取 / 制作 / 拆解事件，Demo 端订阅打印

### 纯逻辑层模块一览

| 文件 | 职责 |
|------|------|
| `EventBus.cs` | 类型安全的发布/订阅事件总线 |
| `ItemData.cs` | `ItemDef` + `ItemDatabase`（Unity 侧对应 `ScriptableObject`） |
| `Inventory.cs` | 槽位+重量双约束背包，堆叠 / 增删查 |
| `Crafting.cs` | `Recipe` + `Crafting`（校验材料 / 扣材料 / 产出 / 拆解） |
| `Building.cs` | `BuildingGrid` 网格放置（碰撞检测 / 旋转 / 拆除返材料） |
| `SaveSystem.cs` | JSON 存档 / 快照 / 恢复 |
| `SampleData.cs` | 示例物品 + 配方（与 Unity 侧 SampleDataGenerator 对齐） |

---

## Unity 侧（路径 B）

详见 `ScavengerBug/README.md`。脚本已齐全：

- `Core/` GameManager、EventBus
- `Player/` VehicleController、InteractionSystem
- `Inventory/` ItemData(SO)、ItemDatabase、InventoryManager
- `Crafting/` RecipeData(SO)、RecipeDatabase、CraftingManager
- `World/` ScavengableObject、WorkbenchController、DebugResourceSpawner
- `UI/` HUDController、InventoryUI、CraftingUI
- `Camera/` CameraController
- `Editor/` SampleDataGenerator（菜单一键生成数据）

**Unity Editor 本机尚未安装。** 若要跑可视化场景：
1. 从 [unity.com/download](https://unity.com/download) 安装 Unity Hub 与 Unity 2022.3 LTS
2. 新建 3D(URP) 项目 → 把 `ScavengerBug/Assets/_Project` 拷贝到 `Assets/`
3. `Tools/ScavengerBug/Generate Sample Data` → 按 `ScavengerBug/README.md` 搭场景
4. Play 即可 `WASD` 移动 + `E` 拾荒 + `I` 背包 + `E` 工作台制作 + `F` 拆解

---

## 环境说明

已在当前机器完成：

- ✅ .NET 10 SDK (`/opt/homebrew/bin/dotnet`, 10.0.202)
- ✅ `~/.zshrc` 已写入 `/opt/homebrew/bin` 到 PATH
- ✅ `.vscode/settings.json` 指向 `ScavengerBug.sln`
- ❌ Unity Editor 尚未安装（需 GUI 登录账号，无法自动化）

---

## 里程碑

- [x] Phase 0: 核心循环纯逻辑实现 + 单元测试 + 演示
- [x] Phase 0: Unity 脚本骨架（拾荒/制作/UI/摄像机）
- [ ] Phase 1 垂直切片：1 个美术化区域 + 基地 + 1 NPC
- [ ] Phase 2 Alpha：7 区域 + 全 NPC + 主线
- [ ] Phase 3 Beta：数值平衡 + 本地化 + Beta 测试
- [ ] Phase 4 发布：Steam EA
