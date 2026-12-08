# C++ / OpenGL Renderer

A hand-written C++20 / OpenGL 3.3 mini renderer. The images below are actual runtime captures, not DCC renders.

## 技术栈

- **语言 / API**：C++20 · OpenGL 3.3 Core
- **窗口 / 数学**：GLFW 3.4 · GLAD · GLM
- **模型 / 贴图**：Assimp · stb_image
- **渲染**：Shadow Map（3000² depth + 3×3 PCF）· Toon 阶梯光照 · 反向外扩描边（Cull Front）· 4× MSAA FBO · `glBlitFramebuffer` resolve · 全屏后处理
- **工程**：Shader 编译/链接封装 · Mesh/Model/Texture · 相机与输入 · Pass 与 RenderTarget 管理

## 实机渲染

### 整体

![Overall](docs/images/showcase_overall.png)

### 上半身 / 材质与描边

![Upper body](docs/images/showcase_mid.png)

### 面部与头发细节

![Face and hair detail](docs/images/showcase_detail.png)

### 光照环绕（GIF）

![Light orbit](docs/images/opengl_light_orbit.gif)

## 说明

- 截图来自本项目实际运行窗口，分辨率为 1920×1080。
- 角色模型仅用于非商业作品展示，模型与贴图数据不包含在本仓库中；版权归原作者所有。
