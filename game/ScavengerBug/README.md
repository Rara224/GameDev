# 拾荒虫记 - MVP 代码骨架

基于 `game.md` 工程方案落地的最小可玩切片（MVP）。
**目标：跑通核心循环 —— 移动 → 拾荒 → 背包 → 拆解/制作。**

## 技术栈

- Unity 2022 LTS+（URP 可选，MVP 不强依赖）
- C# + ScriptableObject 数据驱动
- TextMeshPro（UI 文本）

## 目录

```
ScavengerBug/Assets/_Project/Scripts/
├── Core/            GameManager、EventBus
├── Player/          VehicleController、InteractionSystem
├── Inventory/       ItemData、ItemDatabase、InventoryManager
├── Crafting/        RecipeData、RecipeDatabase、CraftingManager
├── World/           ScavengableObject、WorkbenchController、DebugResourceSpawner
├── UI/              HUDController、InventoryUI、CraftingUI
├── Camera/          CameraController
└── Editor/          SampleDataGenerator（一键生成示例数据）
```

## 5 分钟跑通 MVP

1. **新建 Unity 项目**（2022 LTS），把 `ScavengerBug/Assets/_Project` 拷贝到工程 `Assets/` 下。
2. **导入 TextMeshPro Essentials**（Window → TextMeshPro → Import TMP Essential Resources）。
3. **生成示例数据**：菜单栏 `Tools / ScavengerBug / Generate Sample Data`，会在 `Assets/_Project/Data/` 下生成 `ItemDatabase.asset`、`RecipeDatabase.asset` 及 9 个物品、2 个配方。
4. **搭场景**（DemoScene）：
   - 创建 `GameManager` 空物体，挂 `GameManager`；将上一步的两个 Database 拖入字段。
   - 创建 `Player` 空物体（Tag 设 `Player`）：
     - 挂 `Rigidbody`、`BoxCollider`、`VehicleController`、`InteractionSystem`
     - 下放一个 Cube 作为载具可视模型
   - 创建 `Main Camera`，挂 `CameraController`，`target` 指向 `Player`。
   - 创建 `ResourceSpawner` 空物体，挂 `DebugResourceSpawner`，在 `entries` 中配置要刷出的 `ItemData`（如 `bottle_cap`、`wire`、`gear`、`watch_part`）。
   - 创建 `Workbench` 物体（加 Collider + Tag 或 Layer），挂 `WorkbenchController`。
5. **搭 UI**（Canvas）：
   - HUD：Slider + 两个 TMP_Text，挂 `HUDController`。
   - Inventory Panel：一个 Grid 容器 + 一个槽位 Prefab（Image + TMP_Text），挂 `InventoryUI`（默认按 `I` 切换）。
   - Crafting Panel：一个 ScrollView 容器 + 一个 Entry Prefab（两个 TMP_Text + 一个 Button），挂 `CraftingUI`，将其引用拖给 `WorkbenchController.craftingUI`。
6. **运行**：
   - `WASD` 控制载具移动
   - `E` 拾取 / 打开工作台制作面板
   - `F`（靠近工作台时）打开拆解面板
   - `I` 背包开关
   - 鼠标滚轮缩放

## 关键设计

- **EventBus** 解耦：拾取/制作/拆解/能量变更 都走事件广播，UI 被动订阅刷新，不与游戏逻辑耦合。
- **ScriptableObject 数据驱动**：物品/配方纯数据资产，策划改数值不需要碰代码。
- **拆解 = 材料再利用**：`ItemData.disassembleResults` 定义产物概率区间，`CraftingManager.Disassemble()` 执行。
- **重量 + 槽位双约束**：`InventoryManager.HasRoomFor()` 校验后再拾取。
- **近身交互**：`InteractionSystem` 用 `OverlapSphere` 找最近 `IInteractable`，由 `ScavengableObject`、`WorkbenchController` 实现接口。

## 下一步（Phase 1 垂直切片）

| 方向 | 落点 |
|------|------|
| 建造系统 | `BuildingManager` + `PlacementSystem`（网格放置） |
| NPC/对话 | 接入 Yarn Spinner，实现 `DialogueSystem` + 好感度 |
| 存档 | `SaveSystem`：JSON + AES 序列化 inventory/base/quests |
| 天气/时间 | `TimeSystem` + `WeatherSystem`（影响拾荒收益与灾害触发） |
| 美术化 | Toon Shader、低多边形资产替换 Cube 占位 |

## 许可

MVP 骨架代码可自由用于原型/学习/商业开发。
