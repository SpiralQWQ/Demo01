# Demo01 — UE 5.1 纯蓝图项目

## 环境依赖

- Unreal Engine 5.1
- 插件：Modeling Tools Editor Mode、HDRI Backdrop
- 纯蓝图项目，无 C++ 依赖

## 关卡

### Cave.umap

地下洞穴渲染练习。核心光照链路：

- 天窗裂缝 → 体积光散射 → God Ray 投射
- 间接照明：GI 多次反弹，补偿背光面
- M_Water 平面反射 + 折射，承接雕像倒影
- 金色马雕像自发光（低强度暖色辉光），与冷色环境形成对比
- PBR 岩石材质组：漫反射/粗糙度/法线 – 风化裂痕水渍通道

场景以单一视点构成为主，重点在体积光和反射平面的参数匹配。

路径：`Content/Course/Map/Cave.umap`

### 开放世界.umap

地形系统 + 蓝图玩法集成：

- 角色控制：Character BP（移动/跳跃/弹簧臂摄像机）
- 武器系统：撬棍/刀具/剑 – 蓝图切换与装备
- AI 敌人：Behavior Tree → 巡逻（Wait）→ 追击（Chase）→ 攻击（Attack），黑板键值驱动状态切换
- 交互机制：门开关通过蓝图接口触发，物品拾取
- UI：主菜单（MainMenu） + 游戏内 HUD

地形材质层（Mat_OpenWord）驱动 Landscape 混合。

路径：`Content/Course/Map/开放世界.umap`

### 其他关卡

| 关卡 | 用途 |
|------|------|
| Light.umap | 光照测试场景 |
| Mylandscape.umap | 地形编辑测试 |
| 主菜单.umap | 游戏主菜单 UI |
| 测试.umap | 功能验证 |

## 项目结构

```
Content/
├── Course/
│   ├── Map/              # 关卡 + 地形材质层
│   │   ├── Mat_OpenWord/ # Landscape 材质层
│   │   ├── OpenWorld/    # 游戏逻辑蓝图
│   │   ├── Cave.umap
│   │   ├── 开放世界.umap
│   │   └── ...
│   ├── Hourse/           # 马模型 + 贴图
│   ├── Mat/              # 材质库
│   └── Texture/          # 贴图资源
└── Screenshots/          # 项目截图
```

## 运行

1. 安装 UE 5.1
2. 双击 `myde01.uproject`
3. Content Browser → `Content/Course/Map/` → 打开关卡
