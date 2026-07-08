<h1 align="center">UE5 动作探索 Demo</h1>

<p align="center">
  <samp>
    Unreal Engine 5.7 · 纯蓝图 · 79 个蓝图 · 洞穴/开放世界/AI行为树/动画蓝图
  </samp>
</p>

<p align="center">
  <img src="Assets/Screenshots/Demo01/myde01.png" width="600" alt="Demo01">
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
| **开放世界** | 小型开放世界玩法 | 地形系统、材质层混合、AI敌人分布、武器/交互布局 |
| **Light** | 光照练习场景 | 点光/面光/聚光/方向光多光源组合测试 |
| **Mylandscape** | 地形编辑练习 | Landscape 地形系统、材质层混合 |
| **主菜单** | 游戏主菜单关卡 | UMG 界面布局、关卡选择/切换 |

### 场景预览

<p align="center">
  <img src="Assets/Screenshots/Demo01/cave_0.jpg" width="30%" alt="洞穴场景 — 金色雕像与体积光">
  <img src="Assets/Screenshots/Demo01/cave_1.jpg" width="30%" alt="洞穴场景 — 光影层次">
  <img src="Assets/Screenshots/Demo01/cave_2.jpg" width="30%" alt="洞穴场景 — 水面倒影">
  <br/>
  <em>Cave.umap 实机截图 — 体积光 God Ray、PBR 岩石材质、水面实时反射</em>
</p>

---

## 蓝图架构

共 79 个自定义蓝图，分为 8 大子系统：

### 角色与输入系统

采用 UE5 Enhanced Input 增强输入系统，通过 Input Mapping Context 统一管理键盘/手柄映射。

### AI 敌人系统

使用 Behavior Tree + Blackboard 框架实现完整 AI 感知-决策-执行闭环。Task 节点全部自定义实现，不依赖 Engine 内置模板。

### 武器系统 & 动画蓝图

整合 Dark Knight 角色资源包的完整骨骼动画系统，通过 Blend Space 实现多方向移动混合，AnimMontage 管理攻击连招。

### 交互系统

使用 Blueprint Interface 实现开门交互，通过 `BPI_OpenDoor` 接口解耦交互触发和门体逻辑。

---

## 蓝图统计

| 指标 | 数值 |
|------|------|
| 蓝图总数 | 79（Blueprint 75 + Widget 2 + Anim 2） |
| 关卡地图 | 5 张 |
| 父类分布 | Actor 61 / Character 4 / GameModeBase 3 / UserWidget 2 / AnimInstance 2 / BTTask 2 / Interface 1 / Pawn 1 / PlayerController 1 / AIController 1 |
| 第三方资源包 | 7 个 |

---

**源码**: gitee.com/Spiral_QWQ （完整项目内容见 `Demo01 5.7/` 目录）

<p align="center">
  <img src="Assets/Screenshots/Demo01/STZD_Spruce_Forest.png" width="600" alt="Stylized Spruce Forest">
</p>