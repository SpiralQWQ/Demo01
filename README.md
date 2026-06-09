# Demo01 — UE 5.7 纯蓝图开放世界 + 洞穴渲染

## 环境

- Unreal Engine 5.7
- 插件：Modeling Tools Editor Mode、HDRI Backdrop
- 纯蓝图项目，无 C++ 依赖

---

## 场景（6 关卡）

| 关卡 | 玩法 / 内容 | 技术选型 |
|------|-------------|----------|
| **Cave.umap** | 地下洞穴渲染场景，金色跃马雕像为中心，天窗 God Ray 投射，水面倒影 | 体积光散射、全局光照（GI 多次反弹）、M_Water 平面反射/折射、PBR 岩石材质（漫反射/粗糙度/法线通道） |
| **开放世界.umap** | 小型开放世界：角色探索、AI 敌人战斗、武器切换、门交互、主菜单入口 | 地形系统 + Landscape 材质层混合、AI 行为树、蓝图接口交互、增强输入系统 |
| **Light.umap** | 多光源组合测试场景 | 方向光/点光源/聚光灯组合、光照强度/颜色/衰减调试 |
| **Mylandscape.umap** | 地形编辑 + Megascans 植被覆盖 | UE5 地形系统、Landscape 材质层（草地/石头/泥土）、Megascans 植物散布 |
| **主菜单.umap** | 游戏主菜单界面 | UI 控件蓝图、按钮事件绑定、关卡跳转 |
| **测试.umap** | 功能验证沙盒 | 临时测试 |

---

### Cave.umap 截图展示

![cave_0](Screenshots/cave_0.jpg)
*洞穴入口视角 — God Ray 从天窗投射，照亮中央金色跃马雕像*

![cave_1](Screenshots/cave_1.jpg)
*雕像侧面视角 — 体积光散射、水面倒影与 PBR 岩石材质细节*

![cave_2](Screenshots/cave_2.jpg)
*洞穴深处视角 — 全局光照多次反弹、冷色环境与暖色雕像的对比*

---

## 蓝图体系

### 1. 角色系统

| 蓝图 | 功能 | 关键 UE 知识点 |
|------|------|---------------|
| **小白人** / **Player** | 角色蓝图 — 移动/跳跃/下蹲/摄像机 | Character Movement Component、弹簧臂 Camera Boom、碰撞通道预设 |
| **玩家控制器** | 控制层 — 输入处理与视角管理 | Player Controller 接管输入、控制旋转与视角 |
| **MY_Move / MY_Look** | 增强输入动作 | Enhanced Input Action 资产：值类型（Axis2D/Delta）配置 |
| **MY_NewInputMappingContext** | 输入映射上下文 | IMC 将 IA 绑定到特定按键，支持优先级与上下文切换 |
| **角色移动 / 角色视野** | 移动组件与摄像机组件设置 | CharacterMovementComponent 参数调优（加速/转向/摩擦）、CameraComponent FOV 控制 |
| **玩家输入 / 玩家跳跃 / 玩家下蹲** | 输入动作触发函数 | 通过 Enhanced Input System 触发角色函数调用 |

**UE 知识点：** Enhanced Input System 的 Action + Mapping Context 解耦架构、CharacterMovementComponent 参数配置、Camera Boom 碰撞检测与弹簧臂插值。

### 2. AI 敌人系统

| 蓝图 | 功能 | 关键 UE 知识点 |
|------|------|---------------|
| **敌人** | 敌人角色 — 血量、攻击、状态切换 | Character 子类，自定义血量变量与伤害函数 |
| **敌人AIContral** | AI 控制器 — 驱动行为树 | AIController 子类，Run Behavior Tree 节点 |
| **敌人行为树** | 行为树 — 决策逻辑 | Behavior Tree 根节点 → Selector → Sequence → Task |
| **敌人黑板** | 黑板 —  AI 共享数据存储 | Blackboard 键值：TargetActor（Object）、是否追击（Bool）、巡逻位置（Vector） |
| **四处巡逻** | 巡逻任务 | BTTask_BlueprintBase：获取随机巡逻点 → MoveTo |
| **追击玩家** | 追击任务 | BTTask_BlueprintBase：获取 TargetActor → MoveTo → 到达后触发攻击 |
| **沙袋** | 场景掩体道具 | 静态网格体 + 碰撞预设 |

**行为树逻辑链路：**

```
Root → Selector
  ├─ Sequence: 追击
  │   ├─ 检测 TargetActor (Blackboard 条件)
  │   ├─ 追击玩家 (BTTask)
  │   └─ 攻击 (通知角色蓝图)
  └─ Sequence: 巡逻
      ├─ 获取随机巡逻点
      └─ 四处巡逻 (BTTask → MoveTo)
```

**UE 知识点：** Behavior Tree + Blackboard 的 AI 决策框架、BTTask_BlueprintBase 自定义任务节点、AIController 与 Behavior Tree 绑定、Selector/Sequence 组合逻辑。

### 3. 武器系统

| 蓝图 | 功能 | 关键 UE 知识点 |
|------|------|---------------|
| **撬棍** | 近战武器 — 攻击判定与伤害 | Actor 组件化设计、Overlap 碰撞检测、Apply Damage |
| **刀具** | 近战武器 | 与撬棍共用相似结构，参数差异化 |
| **SM_Crowbar** | 撬棍静态网格体 | Static Mesh 资产引用 |
| **SM_DKF_Sword** | 剑静态网格体 | 引用 Dark_Knight 包内的剑模型材质 |

**UE 知识点：** Actor Component 设计模式、Overlap 碰撞检测与伤害传递、Static Mesh 资产引用。

### 4. 动画系统

| 蓝图 | 类型 | 关键 UE 知识点 |
|------|------|---------------|
| **SK_DKF_Full_Montage** | 动画蒙太奇 | 攻击/移动连招编排，Notify 触发攻击判定窗口 |
| **SK_DKF_Full_Sequence** | 动画序列 | 单段动作序列（行走/攻击/受伤） |
| **A_Crowbar_Attack** | 动画序列 | 撬棍专用攻击动作 |
| **Anim_DKF_Attack_01** | 动画序列 | Dark Knight 攻击动作 |
| **Anim_DKF_Crouch_Alert_Fwd / Crouch_Fwd** | 动画序列 | 下蹲警戒/前进动画 |
| **攻击 / 攻击2 / 攻击3 / 攻击4** | 动画序列 | 4 段连招动作链 |
| **跳跃 / 落地 / 落地1 / 在空中** | 动画序列 | 跳跃状态机各节点 |
| **下蹲 / 下** | 动画序列 | 下蹲动作 |
| **MF_Walk_Fwd** | 混合空间 (Blend Space) | 1D Blend Space — 速度控制移动动画混合 |
| **MM_Fall_Loop** | 动画序列 | 下落循环 |
| **角色移动** | 动画蓝图 (ABP) | Animation Blueprint 状态机 + Blend Space 驱动 |

**UE 知识点：** Animation Blueprint 状态机（Idle/Walk/Jump/Fall 状态切换）、Blend Space 1D 参数化混合、Montage 连招编排与 Notify、Slot Node 插槽覆盖。

### 5. 交互系统

| 蓝图 | 功能 | 关键 UE 知识点 |
|------|------|---------------|
| **BP_Door** | 门 — 开关交互 | Actor 蓝图，Timeline 驱动门旋转，蓝图接口调用 |
| **BP_NewDoor** | 门变体 | 不同开关逻辑或视觉风格 |
| **BPI_OpenDoor** | 门交互接口 | **Blueprint Interface：** 定义 Open/Close 函数签名，BP_Door 实现接口，触发器调用接口 |

**BPI 解耦架构：**

```
[触发器 / 玩家] → 调用 BPI_OpenDoor.Open()
    → BP_Door（实现接口）→ 播放 Timeline → 门旋转
    →（未来可替换为 BP_NewDoor，调用侧无需改动）
```

**UE 知识点：** Blueprint Interface 实现接口编程（Interface Segregation）、Timeline 节点驱动连续变换、Event Dispatcher 事件广播解耦。

### 6. UI 系统

| 蓝图 | 功能 | 关键 UE 知识点 |
|------|------|---------------|
| **主界面** | 主菜单 UI | Widget Blueprint：Button → OnClicked → Open Level |
| **游戏界面** | 游戏内 HUD | Widget：血量/弹药/提示信息绑定 |
| **超分辨率输出** | 渲染输出控制 | 分辨率/画质设置 |

### 7. 游戏模式

| 蓝图 | 功能 | 关键 UE 知识点 |
|------|------|---------------|
| **游戏模式** | 开放世界游戏模式 | 指定 Default Pawn、Player Controller、HUD 类 |
| **主界面游戏模式** | 主菜单游戏模式 | 无需 Pawn，仅 UI 交互 |
| **My_mode** | 自定义游戏模式 | GameMode 子类，自定义游戏规则 |

### 8. 材质系统

| 材质 | 类型 | 关键 UE 知识点 |
|------|------|---------------|
| **M_Water / M_Water_Inst** | 水面材质 | PBR 材质：BaseColor + Metallic + Roughness + Normal，Translucency 半透明渲染，SceneCapture 反射，Panning 纹理流动 |
| **M_Landscape / M_Landscape_Inst** | 地形材质 | Landscape 材质域，Layer Blend 节点混合多层纹理（草地/石头/泥土），Weight Blend 权重控制 |
| **Mat_OpenWord/** | 地形材质层 | Landscape Grass/Stone LayerInfo，Material Layer 多材质层混合 |
| **MM_Land** | 材质函数 | Material Function 封装通用地形计算逻辑 |
| **ZBRock / NM_ZBRock** | 岩石材质/法线 | PBR 材质通道 + 法线贴图细节 |

**UE 知识点：** PBR 材质管线（BaseColor/Roughness/Metallic/Normal）、Landscape 材质 Layer Blend、Material Function 封装复用、Translucency 半透明渲染。

---

## 目录结构

```
Content/
├── Course/                          # 核心练习内容
│   ├── Hourse/                     # 马模型 + 贴图（9 个资产）
│   ├── Map/
│   │   ├── Cave.umap              # ★ 洞穴渲染场景
│   │   ├── 开放世界.umap          # ★ 开放世界玩法
│   │   ├── Light.umap             # 光照练习
│   │   ├── Mylandscape.umap       # 地形编辑
│   │   ├── 主菜单.umap            # 主菜单 UI
│   │   ├── 测试.umap              # 功能验证
│   │   ├── Animaition/            # 早期动画/门蓝图
│   │   ├── Mat_OpenWord/          # 地形材质层
│   │   ├── Mylandscape_sharedassets/ # 地形共享资源
│   │   └── OpenWorld/             # ★ 核心逻辑
│   │       ├── GamePlay/          # 角色/控制器/游戏模式/门
│   │       ├── Input/             # 增强输入动作/上下文
│   │       ├── UI/                # 主菜单/游戏界面 HUD
│   │       ├── 敌人/              # AI 行为树/黑板/控制器
│   │       ├── 动画/              # ABP/BlendSpace/Montage
│   │       ├── 武器/              # 撬棍/刀具/剑
│   │       └── 过场动画/          # 测试过场
│   ├── Mat/                       # 材质（水面/地形/PBR）
│   ├── Maya/                      # Maya 导入资源（车模）
│   └── Texture/                   # 贴图（HDRI/砖墙/锈金属）
├── AncientTreasures/               # 宝藏模型（Cave 关卡引用）
├── Characters/                     # 角色模板（动画引用）
├── Dark_Knight/                    # 女武士模型/动画（玩家/敌人使用）
├── Fantastic_Village_Pack/         # 村庄建筑（开放世界引用）
├── Interaction/                    # 交互特效（武器/敌人引用）
├── Low_Poly_Sci-Fi_Corridor/       # 科幻走廊模型（开放世界引用）
├── Megascans/                      # 高精植被（Mylandscape 引用）
└── StarterContent/                 # UE 初学者内容（多关卡引用）
```

---

## 运行

1. 安装 Unreal Engine 5.7
2. 双击 `myde01.uproject`
3. Content Browser → `Content/Course/Map/` → 打开关卡

推荐从 **Cave.umap**（光照渲染示范）或 **开放世界.umap**（完整玩法）开始体验。
