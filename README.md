# Demo01 — Unreal Engine 5.1 学习项目

UE 5.1 蓝图学习项目，包含洞穴渲染场景与开放世界玩法 Demo。

## 🎬 场景展示

### 洞穴场景 — Cave.umap

亲自搭建的地下洞穴环境，以光影渲染为核心练习方向。

**使用到的灯光与材质：**
- **体积光（Volumetric Lighting）** — 洞穴顶部天窗裂缝透入，形成 God Ray 丁达尔效果
- **全局光照（Global Illumination）** — 光线在洞穴内多次反弹，柔和间接照明
- **方向光与环境光** — 高对比度明暗，突出洞穴深邃感
- **M_Water 水材质** — 平静水面带反射与倒影，映出金色雕像与光束
- **PBR 岩石材质** — 粗糙石质纹理，风化/裂痕/水渍细节
- **金色马雕像自发光** — 微弱的暖色辉光，与冷色环境形成对比

场景中央为一尊金色跃马雕像，顶部天窗倾泻而下体积光，配合水面倒影与 PBR 材质，营造史诗奇幻氛围。

![cave_0](Screenshots/cave_0.jpg)
![cave_1](Screenshots/cave_1.jpg)
![cave_2](Screenshots/cave_2.jpg)

### 开放世界 — 开放世界.umap

| 功能 | 实现方式 |
|------|----------|
| 角色控制 | 蓝图角色蓝图（移动、跳跃、摄像机控制） |
| 武器系统 | 撬棍、刀具、剑 — 装备与切换 |
| AI 敌人 | 行为树（巡逻 → 追击玩家 → 攻击） |
| 交互机制 | 门开关、物品交互 |
| UI 界面 | 主菜单、游戏内界面 |

> 配套资源：`Mat_OpenWord`（地形材质层）、`OpenWorld/`（游戏逻辑目录）

## 🛠 技术要点

- 纯蓝图项目
- 体积光 / 全局光照 / PBR 材质渲染
- 行为树 + 黑板实现 AI 敌人逻辑
- 蓝图接口实现交互系统
- UE5 地形系统 + 材质层的开放世界场景

## 🔧 引擎版本

Unreal Engine 5.1 · 插件：Modeling Tools Editor Mode、HDRI Backdrop

## 🚀 运行方式

1. 安装 UE 5.1
2. 双击 `myde01.uproject` 打开项目
3. Content Browser → `Content/Course/Map/` → 打开 **Cave.umap** 或 **开放世界.umap**

## 📁 项目结构

```
Content/
├── Course/                   # 课程练习内容
│   ├── Hourse/              # 金色马雕像模型与贴图
│   ├── Map/                 # 关卡文件
│   │   ├── Mat_OpenWord/    # 开放世界地形材质
│   │   ├── OpenWorld/       # 游戏逻辑（AI/武器/UI）
│   │   ├── Cave.umap        # ★ 洞穴渲染场景
│   │   └── 开放世界.umap    # ★ 开放世界玩法地图
│   ├── Mat/                 # 材质
│   └── Texture/             # 贴图资源
├── Screenshots/              # 场景截图
└── Config/                   # 项目配置
```
