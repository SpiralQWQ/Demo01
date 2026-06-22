<h1 align="center">UE5 动作探索 Demo</h1>

<p align="center">
  <samp>
    Unreal Engine 5.7 · 纯蓝图 · 洞穴渲染 · AI 行为树 · 交互系统
  </samp>
</p>

---

## 项目概述

一个完整的单机动作探索 Demo，围绕**地下洞穴场景渲染**与**开放世界 AI 战斗**两大核心命题。通过手动搭建光照环境、组装 AI 行为树、实现武器近战打击感，深入理解 Unreal Engine 5 的渲染管线与游戏逻辑架构。

个人独立完成，从关卡搭建到蓝图逻辑全部手写，不依赖第三方模板。

---

## 技术亮点

### 大场景光照与渲染

在 Cave.umap 中构建了完整的洞穴光照系统：体积光穿过顶部裂隙投射 God Ray，PBR 岩石材质配合高对比度方向光和环境光形成电影级明暗层次。水面材质通过反射、折射和透明度参数的精确调整，实现了实时倒影效果。

### AI 行为树 + EQS 敌人系统

使用 Behavior Tree 和 Blackboard 搭建了 AI 决策框架——敌人根据玩家位置在巡逻/追击/攻击三态之间切换。行为树 Task 节点全部自定义实现，黑板变量（目标位置、警戒状态、血量）与 AI Controller 联动，形成完整的感知-决策-执行闭环。

### 角色动画蓝图融合

整合 Dark Knight 角色资源包的骨骼动画系统，通过 Blend Space 实现多方向移动混合，Animation Montage 管理攻击连招。Anim Blueprint 中通过状态机驱动的条件跳转，控制角色在不同动作状态之间的平滑过渡。

### 近战武器打击感

通过 Collision Box 碰撞检测判定攻击命中时机，结合音效反馈和粒子特效，实现了撬棍和刀具的差异化打击手感。

---

## 蓝图架构

79 个蓝图 · 5 张关卡地图 · 7 个第三方资源包

| 系统 | 技术要点 |
|------|---------|
| 角色 | Enhanced Input 增强输入、SpringArm 摄像机控制 |
| AI | Behavior Tree 决策框架、巡逻/追击 Task 自定义实现 |
| 武器 | Collision Box 攻击判定、音效+粒子反馈链 |
| 动画 | Blend Space 混合空间、状态机驱动的动画跳转 |
| 交互 | Blueprint Interface 通信解耦、Timeline 动画控制 |
| UI | UMG Widget 蓝图、关卡切换逻辑 |
| 材质 | PBR 材质实例、Material Function 复用、地形层混合 |

**场景清单**：

| 关卡 | 核心内容 |
|------|---------|
| Cave | 洞穴光照 · 体积光 God Ray · 水面反射 · PBR 岩石 |
| 开放世界 | 地形系统 · AI 敌人分布 · 武器拾取 · 交互门禁 |
| Light | 多光源组合测试 |
| Mylandscape | Landscape 地形编辑 · 材质层混合 |
| 主菜单 | UMG 界面布局 · 关卡选择 |

---

## 整合资源包

项目整合了 7 个第三方资源包，在蓝图逻辑中完成自定义行为绑定：

Dark Knight（男/女双模型）、Fantastic Village Pack、Interaction 系统、Ancient Treasures、Low-Poly Sci-Fi Corridor、Megascans、StarterContent

美术资源仅用作素材，所有蓝图逻辑全部自行编写。

---

**引擎**: Unreal Engine 5.7 · **开发方式**: Blueprint 纯蓝图 · **周期**: 约 3 个月
