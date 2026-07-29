# 风格化苔藓雕塑

[English](README.md) | [简体中文](README.zh-CN.md)

这是一个使用 Unity URP 制作的实时技术美术案例，主要研究程序化苔藓材质、Shell 短绒、辅助 VFX 与整体氛围塑造。

## 项目预览
https://github.com/user-attachments/assets/c2c79454-d7dc-4944-a518-0ae4bcde1ddf

## 项目简介

本项目尝试通过程序化 Shader、分层 Shell 几何、VFX Graph、灯光与后处理，将普通石质雕塑转化为被柔软苔藓和细小颗粒覆盖的视觉主体。

整体画面结合短绒轮廓、表面碎高光、漂浮微尘与浅景深，营造柔软、梦境和微距摄影感。

## 核心亮点

- 使用 Shader Graph 制作程序化苔藓与石材材质
- 根据表面法线控制朝上区域的苔藓分布
- 使用多层 Shell 与分层 Alpha Clip 实现短绒轮廓
- 使用噪声控制苔藓覆盖、长度、凹凸与光滑度变化
- 提供多个 Shader Debug Mode 检查中间遮罩
- 使用三层 VFX Graph 制作轮廓微光、表面闪烁和空气微尘
- 使用景深、Bloom、暗角、Film Grain 与调色完成 URP 氛围塑造
- 使用高度遮罩实现植物顶点风动

## 技术拆解

### 程序化苔藓材质

苔藓材质将物体空间程序噪声与朝上法线遮罩结合。这样既能减少模型 UV 拉伸和接缝对分布的影响，也能让苔藓更自然地集中在头顶、肩膀和其他朝上的表面。

材质中还结合了 Ambient Occlusion、Fresnel、Smoothness Variation、程序化 Bump，以及可调节的苔藓覆盖范围。

<p align="center">
  <img src="Docs/MossMaterialBreakdown.png" alt="苔藓材质拆解" width="100%">
</p>

<p align="center"><em>石材变化 · 苔藓噪声 · 朝上遮罩 · 最终苔藓遮罩 · AO · 苔藓受光 · 最终材质</em></p>

Shader 还提供了多个 Debug Mode，用于单独检查主要中间结果，方便调整遮罩和材质参数。

### Shell 短绒效果

短绒苔藓通过在基础模型外部渲染多层 Shell 实现。

每一层根据 Shell Index 和设定长度沿表面法线向外偏移。外层使用更高的 Alpha Clip 阈值，使内层保持密集、外层逐渐稀疏；同时通过噪声让不同位置的绒毛长度产生变化。

<p align="center">
  <img src="Docs/ShellFurProgression.png" alt="Shell Fur 分层演示" width="85%">
</p>

<p align="center"><em>基础模型 → Shell 层数增加 → 最终短绒轮廓</em></p>

### 辅助 VFX 与整体氛围

场景中使用了三层 VFX Graph：

- `MossSurface_BaseDust`：雕塑轮廓附近的绿色微光粒子
- `Highlight_Sparkle`：雕塑表面的随机细微闪烁
- `FloatingMicroDust`：空气中缓慢上升的漂浮微尘

这些粒子并不是独立的主体效果，而是与灯光、Bloom 和景深共同作用，用于增强画面的柔和感、空间层次与梦境氛围。

最终画面使用了 Bokeh 景深、Bloom、Vignette、Film Grain、颜色调整，以及阴影／中间调／高光的独立调色。

### 植物风动

辅助植物使用基于高度遮罩的顶点偏移。模型底部保持相对稳定，越靠近顶部摆动幅度越大，从而形成简单的风吹效果。

## 个人完成内容

- Shader Graph 材质制作
- 程序化苔藓遮罩设计
- Shell Fur 效果实现
- VFX Graph 粒子制作
- 灯光与后处理配置
- 植物顶点风动
- Shader 调试模式与参数整理
- 场景整合与视觉呈现

## 项目信息

- 引擎：Unity 2022.3.62f1c1
- 渲染管线：Universal Render Pipeline
- Shader：Shader Graph
- 特效：VFX Graph
- 主场景：`Assets/Scenes/statue2.unity`

## 打开方式

1. Clone 或下载本仓库。
2. 使用 Unity 2022.3.62f1c1 打开项目。
3. 打开 `Assets/Scenes/statue2.unity`。
4. 进入 Play Mode。

## 后续计划

- 补充性能分析与 Overdraw 检查
- 增加不同性能目标下的质量档位
- 继续完善场景与植被细节

## 第三方资源

本项目使用的 3D 模型均来源于第三方素材网站，相关版权归原作者所有。

