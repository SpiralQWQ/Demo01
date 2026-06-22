<h1 align="center">UE5 动作探索 Demo</h1>

<p align="center">
  <samp>
    Unreal Engine 5.7 · 纯蓝图 · 79 个蓝图 · 洞穴/开放世界/AI行为树/动画蓝图
  </samp>
</p>

<p align="center">
  <img src="myde01.png" width="600" alt="Demo01">
</p>

---

## 项目概述

一个完整的单机动作探索 Demo，围绕**洞穴场景渲染**与**开放世界 AI 战斗**两大核心命题展开。通过手动搭建光照环境、组装 Behavior Tree 和 Blackboard、实现近战武器打击感，深入理解 UE5 的渲染管线、AI 框架和蓝图通信架构。

个人独立完成，从关卡搭建到全部蓝图逻辑手写，不依赖第三方模板。

**项目特点**：大场景光照渲染 + 完整 AI 行为树 + Dark Knight 角色动画系统 + 多资源包整合

---

## 场景设计

共搭建 5 张关卡地图，每张对应一个专项练习：

| 关卡 | 功能定位 | 技术要点 |
| :--- | :------- | :------- |
| **Cave** | 地下洞穴渲染 | 体积光 God Ray、PBR岩石材质、高对比度方向光、水面反射/折射/倒影 |
| **开放世界** | 小型开放世界玩法 | 地形系统、材质层混合 (Mat_OpenWord)、AI敌人分布、武器/交互布局 |
| **Light** | 光照练习场景 | 点光/面光/聚光/方向光多光源组合测试 |
| **Mylandscape** | 地形编辑练习 | Landscape 地形系统、材质层混合 |
| **主菜单** | 游戏主菜单关卡 | UMG 界面布局、关卡选择/切换 |

> 📐 **场景技术细节**：Cave.umap — 体积光穿过顶部裂隙投射 God Ray，全局光照烘焙配合 PBR 岩石材质形成电影级明暗层次。水面材质通过反射、折射和透明度参数精确调整实现实时倒影。开放世界.umap — UE5 地形系统构建起伏地形，材质层混合实现草地/石头/土地自然过渡，AI 敌人沿地形分布。

---

## 蓝图架构

共 79 个自定义蓝图，分为 8 大子系统：

### 角色与输入系统

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| 玩家角色蓝图 | `Pawn` | 移动/跳跃/下蹲/摄像机控制 |
| 玩家控制器 | `PlayerController` | 输入处理与视角管理 |
| MY_Move | `Input Action` | 移动输入动作 |
| MY_Look | `Input Action` | 视角输入动作 |
| MY_NewInputMappingContext | `Input Mapping Context` | 输入映射上下文 |

采用 UE5 Enhanced Input 增强输入系统，通过 Input Mapping Context 统一管理键盘/手柄映射。

### AI 敌人系统

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| 敌人 | `Pawn` | 血量/攻击/状态切换 |
| 敌人AIController | `Actor` | AI 行为控制（感知/决策执行） |
| 敌人行为树 | `Behavior Tree` | AI 决策逻辑（巡逻→发现→追击→攻击） |
| 敌人黑板 | `Blackboard` | AI 数据存储（目标位置/警戒状态/血量） |
| 四处巡逻 | `BT Task` | 巡逻行为树任务节点 |
| 追击玩家 | `BT Task` | 追击行为树任务节点 |

使用 Behavior Tree + Blackboard 框架实现完整 AI 感知-决策-执行闭环。Task 节点全部自定义实现，不依赖 Engine 内置模板。

### 武器系统

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| 撬棍 | `Actor` | 近战攻击判定与伤害 |
| 刀具 | `Actor` | 近战武器变体 |
| SM_Crowbar | `Static Mesh` | 撬棍静态网格体 |
| SM_DKF_Sword | `Static Mesh` | 剑静态网格体 |

通过 Collision Box 碰撞检测判定攻击命中时机。

### 动画蓝图

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| SK_DKF_Full_Montage | `AnimMontage` | 攻击/移动连招 Montage |
| SK_DKF_Full_Sequence | `AnimSequence` | 完整动画序列 |
| A_Crowbar_Attack | `AnimSequence` | 撬棍攻击动画 |
| Anim_DKF_Attack_01 | `AnimSequence` | 多段攻击动画(01) |
| Anim_DKF_Crouch_Alert_Fwd | `AnimSequence` | 下蹲警戒前进 |
| Anim_DKF_Crouch_Fwd | `AnimSequence` | 下蹲前进 |
| 攻击/攻击2/攻击3/攻击4 | `AnimSequence` | 多段连击动画 |
| 跳跃/落地/落地1/在空中 | `AnimSequence` | 跳跃状态动画组 |
| 下蹲/下 | `AnimSequence` | 下蹲动画组 |
| MF_Walk_Fwd | `Blend Space` | 前进方向混合空间 |
| MM_Fall_Loop | `AnimSequence` | 下落循环动画 |
| 角色移动 | `AnimBlueprint` | 移动动画蓝图（状态机驱动） |

整合 Dark Knight 角色资源包的完整骨骼动画系统，通过 Blend Space 实现多方向移动混合，AnimMontage 管理攻击连招，状态机驱动角色在不同动作状态之间平滑过渡。

### 交互系统

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| BP_Door | `Actor` | 可开关门 — 碰撞触发交互 |
| BP_NewDoor | `Actor` | 门蓝图变体 |
| BPI_OpenDoor | `Interface` | 门交互接口（Blueprint Interface） |
| 沙袋 | `Actor` | 场景掩体道具 |

使用 Blueprint Interface 实现开门交互，通过 `BPI_OpenDoor` 接口解耦交互触发和门体逻辑。

### UI 系统

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| 主界面 | `UserWidget` | 主菜单 UI |
| 游戏界面 | `UserWidget` | 游戏内 HUD |

### 游戏模式

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| 游戏模式 | `GameModeBase` | 开放世界游戏模式（规则/状态管理） |
| My_mode | `GameModeBase` | 自定义游戏模式 |
| 主界面游戏模式 | `GameModeBase` | 主菜单游戏模式 |

### 材质

| 蓝图 | 父类 | 功能 |
| :--- | :--- | :--- |
| M_Water / M_Water_Inst | `Material` / `MaterialInstance` | 水面材质 — 反射/折射/透明度 |
| M_Landscape / M_Landscape_Inst | `Material` / `MaterialInstance` | 地形材质 |
| Mat_OpenWord/ | `Material` | 地形材质层混合（草地/石头/土地） |
| MM_Land | `MaterialFunction` | 地形材质函数 |
| NewMaterial / NewMaterial1 | `Material` | 自定义材质/实例 |

---

## Content 目录结构

```
Demo01 5.7/Content/
├── Course/                          ← 课程练习核心
│   ├── Map/
│   │   ├── OpenWorld/               ← 开放世界主关卡
│   │   │   ├── GamePlay/            ← 游戏玩法蓝图
│   │   │   ├── Input/               ← 增强输入配置
│   │   │   ├── UI/                  ← 界面控件
│   │   │   ├── 敌人/               ← AI 敌人蓝图 + AIController + 行为树
│   │   │   ├── 动画/               ← 角色动画蓝图
│   │   │   ├── 过场动画/            ← 过场动画 Sequence
│   │   │   └── 武器/               ← 武器蓝图
│   │   └── 地图文件（Cave / 开放世界 / Light / Mylandscape / 主菜单）
│   │   └── Mat_OpenWord / Animaition / Mylandscape_sharedassets
│   ├── Hourse / Mat / Maya / Texture
├── Interaction/                     ← 交互系统原型
│   ├── Animations/（CloseCombat / Interaction / Revolver）
│   ├── Blueprints/（InteractionObjects / Weapon）
│   ├── Characters/UE4Mannequin/
│   ├── Effects/（Impacts / MuzzleFlash）
│   ├── Hud/Items/
│   ├── Maps/
│   ├── Props/（Bomb / Bridge / Crate / Door / Mine / Phone）
│   ├── Sounds/（Cue: Attack/Impacts/Reload/Shoot + Wav）
│   └── Weapons/（Crowbar / Revolver / Shells）
├── Dark_Knight/（Male + Female 双角色：Animations/Demo/Maps/Materials/Meshes/Textures）
├── AncientTreasures/（Blueprints/Maps/Materials/Meshes/Textures/VFX）
├── Fantastic_Village_Pack/（blueprints/effects/maps/materials/meshes/textures）
├── Low_Poly_Sci-Fi_Corridor/（Blueprints/Maps/Materials/Models/Particles/Textures）
├── Megascans/（3D_Assets/3D_Plants/Decals/Surfaces）
├── Characters/（Mannequin_UE4/Mannequins）
└── StarterContent/
```

---

## 蓝图统计

| 指标 | 数值 |
|------|------|
| 蓝图总数 | 79（Blueprint 75 + Widget 2 + Anim 2） |
| 关卡地图 | 5 张 |
| 父类分布 | Actor 61 / Character 4 / GameModeBase 3 / UserWidget 2 / AnimInstance 2 / BTTask 2 / Interface 1 / Pawn 1 / PlayerController 1 / AIController 1 |
| 第三方资源包 | 7 个（仅在蓝图逻辑中完成自定义行为绑定，美术素材不自行制作） |

---

**引擎**: Unreal Engine 5.7 · **开发方式**: 纯蓝图 · **周期**: 约 3 个月（个人独立开发）

<p align="center">
  <img src="STZD_Spruce_Forest.png" width="600" alt="Stylized Spruce Forest">
</p>

---

## 程序员日志

### 2026.03 — 关卡搭建期
打开 UE5 编辑器，从零搭建第一个关卡。最开始的困惑是「为什么我的球不会滚」——后来才理解 Chaos 物理引擎默认关闭了物理模拟。学会区分 Static Mesh 和 Physics Body 之间的关系后，第一个测试关卡跑起来了。学会了 BSP 灰盒快速原型——用几何体搭关卡骨架，再用 Static Mesh 替换精模。

### 2026.04 — AI 行为树攻坚战
决定给开放世界加敌人。最痛苦的环节不是写 Behavior Tree，而是理解「为什么 AI Controller 和 Pawn 是分离的」。看了三遍官方文档才明白：Controller 是"大脑"，Pawn 是"身体"，行为树只是决策工具。自定义 BT Task 用蓝图节点代替 C++ 编写，手动管理 Blackboard 变量的 Set/Get，经历了 N 次 AI 原地转圈后才懂得 NavMesh 需要提前 Bake。

### 2026.05 — 动画蓝图融合作战
引入 Dark Knight 资源包后，噩梦开始了。骨骼重定向、Blend Space 参数调优、Animation Montage 的 Slot 机制——每个概念都是新坑。状态机里一个条件判断写反了，角色就会一直处于「跳跃+攻击」的叠加态。解决方法是拆出最小可复现蓝图单独测试，再合并回主 AnimBP。

### 2026.06 — 全景梳理与自动化
回头整理项目时发现，自己已经写了 79 个蓝图却没有系统性的文档。于是搭建了 C++ BlueprintTopologyExporter 插件，通过 Python 脚本导出全部蓝图节点拓扑，配合 Claude Code 实现设计文档自动生成。不再靠"回头看"来回忆逻辑，而是靠数据驱动。

**最大的收获**：理解了 UE5 不是"一个工具"，而是一套哲学——Controller 不该碰 Pawn 的内部状态、Interface 不该包含实现、物理驱动的游戏不该用 CharacterMovement。这些规则不是限制，是保护你不写出不可维护的代码。
