# C++ / OpenGL Renderer

![C++ / OpenGL Renderer](docs/images/hero.png)

> A hand-written mini renderer in C++20 / OpenGL 3.3: shadow mapping with PCF, toon lighting, inverted-hull outline, 4× MSAA and a fullscreen post pass.

<p>
  <img alt="C++20" src="https://img.shields.io/badge/C%2B%2B-20-2563eb?style=flat-square">
  <img alt="OpenGL" src="https://img.shields.io/badge/OpenGL-3.3-0d766e?style=flat-square">
  <img alt="GLFW" src="https://img.shields.io/badge/GLFW-3.4-64748b?style=flat-square">
  <img alt="Assimp" src="https://img.shields.io/badge/Assimp-5.x-d97706?style=flat-square">
  <img alt="License" src="https://img.shields.io/badge/code-MIT-111827?style=flat-square">
</p>

## 为什么做这个项目

引擎会把渲染管线藏在 `Renderer`、`RenderGraph` 和材质系统后面。这个项目的目标是把这些“黑盒”重新摊开：自己创建窗口与上下文、编译 Shader、管理 VAO/VBO/EBO、组织 Shadow Pass / Main Pass / Outline Pass / Resolve / Post，并处理阴影 acne、MSAA resolve 这类真实问题。

它不是要替代 Unity/UE，而是回答一个面试里很常见的问题：

> “你说你懂渲染管线——那你能不能从零写一个？”

**技术栈**：C++20 · OpenGL 3.3 Core · GLFW · GLAD · GLM · Assimp · stb_image  
**运行平台**：Windows / Visual Studio 2022  
**代码规模**：约 1,500 行 C++ + 24 个 GLSL Shader

## 一帧的六个 Pass

![One frame, six explicit passes](docs/images/pipeline.png)

| Pass | Render target | 关键状态 | 目的 |
|---|---|---|---|
| Shadow | `depthMapFBO` / 3000² depth | 正交光矩阵、`Cull Front`、`glDepthFunc(GL_LESS)` | 生成方向光深度图 |
| Main | 4× MSAA FBO | `glEnable(GL_DEPTH_TEST)`、`Cull Back` | Toon 光照 + 3×3 PCF |
| Outline | 同一个 MSAA FBO | `Cull Front`、沿法线外扩 | 反向外扩描边 |
| Resolve | `intermediateFBO` | `glBlitFramebuffer` | MSAA → 单采样纹理 |
| Post | 默认 framebuffer | 全屏 quad | gamma / 屏幕输出 |
| Present | swap buffers | `glfwSwapBuffers` | 显示 |

## 实现要点

### 1. Shadow Map：正交光矩阵 + 3×3 PCF

深度 Pass 只写深度，主 Pass 把 `FragPosLightSpace` 传入 fragment，透视除法后映射到 `[0,1]`，再做 3×3 PCF。bias 使用法线相关项，缓解斜表面 acne：

```cpp
float bias = max(0.05 * (1.0 - dot(normal, lightDir)), 0.005);
float shadow = ShadowCalculation(fs_in.FragPosLightSpace, bias);
vec3 lighting = (ambient + (1.0 - shadow) * (diffuse + specular)) * color;
```

**我学到的取舍**：正交投影适合方向光，但覆盖范围固定；范围越大，阴影分辨率越不够。下一步应做 Cascade Shadow Map，而不是无脑把 3000² 继续调大。

### 2. Toon 光照：从半兰伯特到阶梯化

```cpp
float diff = max(dot(lightDir, normal), 0.0);
float toonDiffuse = smoothstep(0.29, 0.30, diff) * 0.4 + 0.3;
vec3 diffuse = diff * lightColor * toonDiffuse;
```

这不是严格的 cel shading，而是“半兰伯特 + 硬过渡”的实验。它让我理解：NPR 不是“不要物理”，而是“在物理量上做风格化映射”。

### 3. 描边：反向外扩壳

```glsl
vec3 pos = aPos + normalize(aNormal) * outline;
gl_Position = projection * view * model * vec4(pos, 1.0);
```

描边 Pass 使用 `Cull Front`，只画背面；正面被角色挡住，形成外轮廓。缺点是硬表面/法线不连续处会断裂，且宽度不随距离保持恒定。更工业的做法是裁剪空间偏移 × `w`、平滑法线或 baked normal、按材质遮罩控制宽度。

### 4. MSAA：为什么不能直接采样？

```cpp
glBindFramebuffer(GL_READ_FRAMEBUFFER, framebuffer);
glBindFramebuffer(GL_DRAW_FRAMEBUFFER, intermediateFBO);
glBlitFramebuffer(0, 0, SCR_WIDTH, SCR_HEIGHT,
                  0, 0, SCR_WIDTH, SCR_HEIGHT,
                  GL_COLOR_BUFFER_BIT, GL_NEAREST);
```

多重采样 RT 不能当普通 `Texture2D` 采样，必须先 resolve 到单采样纹理，再用全屏 quad 输出。这个链路是理解“MSAA 发生在光栅化阶段、后处理发生在 resolve 之后”的最好例子。

## 构建与运行

### 依赖

- Visual Studio 2022（Desktop development with C++，C++20）
- [GLFW 3.4](https://www.glfw.org/)
- [GLM](https://github.com/g-truc/glm)
- [Assimp 5.x](https://github.com/assimp/assimp)
- GLAD 与 `stb_image.h` 已随仓库提供（`glad/`、`KHR/`、`head/`）

### 步骤

1. 用 Visual Studio 打开 `Project1.slnx`（或 `Project1.vcxproj`）。
2. 修改 `Project1.vcxproj` 里的 `IncludePath` / `LibraryPath`：把 `C:\opengl\...` 换成你本机的 GLFW、GLM、Assimp 目录；工程根目录 `$(ProjectDir)` 已加入 include path，用于查找 `glad/glad.h`。
3. 把链接依赖设置为 `glfw3.lib`、`opengl32.lib`、`assimp-vc145-mt.lib`。
4. 如果使用 Assimp 动态库，把对应的 `assimp-vc145-mt.dll` 复制到 exe 同目录。
5. 准备资源目录（见下一节），编译运行。

> 当前工程使用 `v143` / `v145` 工具集，按你的 VS 版本调整即可。

### 资源目录（重要）

**本仓库不包含第三方模型与贴图**。原因见 [assets/README.md](assets/README.md)：部分模型授权明确禁止二次分发。请自备合法授权的资源，并按以下结构放置：

```text
assets/
├─ ground/
│  └─ ground.obj
└─ delacey/
   └─ delacey_A2.pmx
```

当前入口 `glsl.cpp` 加载：

```cpp
Model ourModel("assets/delacey/delacey_A2.pmx");
Model ground("assets/ground/ground.obj");
```

你也可以把 `glsl.cpp` 里的路径换成任意 Assimp 支持的模型（OBJ/FBX/GLTF 等）。

### 操作

| 输入 | 行为 |
|---|---|
| `W A S D` | 相机前后左右 |
| 鼠标 | 视角 |
| 滚轮 | 缩放 |
| `Space` / `Left Shift` | 相机升降 |
| `Esc` | 退出 |

## 仓库结构

```text
.
├─ glsl.cpp                  # 入口：窗口、渲染循环、pass 组织
├─ head/
│  ├─ gl_class.h             # Shader / Camera / Mesh / Model 封装
│  ├─ ez_tri_shader.h
│  └─ stb_image.h
├─ glad/glad.h               # vendored OpenGL loader header
├─ KHR/khrplatform.h
├─ vs_fs/                    # 24 个 GLSL Shader
│  ├─ glsl.vs / glsl.fs      # Toon + PCF
│  ├─ depth.vs / depth.fs    # 阴影深度
│  ├─ out_line.vs / .fs      # 描边
│  ├─ skybox.vs / .fs        # 天空盒原型
│  └─ ...
├─ docs/images/              # README 管线图
├─ assets/README.md          # 资源授权说明（资源本身不入库）
├─ Project1.slnx
└─ Project1.vcxproj
```

## 已知限制

- **没有 GPU Skinning**：顶点结构预留了 `m_BoneIDs` / `m_Weights`，但 `processMesh` 还没有填充，也没有 bone palette。下一步补骨骼动画。
- **没有 Cascade Shadow**：方向光只有一个正交范围。
- **没有性能数据**：还没有 GPU timer / 帧时间表；下一步用 RenderDoc + `glQueryCounter` 补。
- **后处理是占位**：全屏 Shader 目前只做 gamma，没有 Bloom/Tonemap。
- **资源未入库**：仓库不能“克隆即跑”，需要自备模型。

## Roadmap

- [ ] GPU Skinning + 动画采样
- [ ] 3 级 Cascade Shadow Map
- [ ] 法线贴图与 PBR 直接光
- [ ] Bloom / Tonemap / FXAA
- [ ] RenderDoc 抓帧 + GPU timer 性能表
- [ ] 把 pass 抽象成 `RenderPass` 接口，支持按配置开关

## 面试时可以展开的点

1. 为什么 Shadow Pass 要 `Cull Front`？它和 acne / peter-panning 的关系是什么？
2. MSAA 为什么不能直接采样？resolve 发生在后处理的哪一步？
3. 描边为什么在裁剪空间乘 `w`？硬表面断裂怎么解？
4. 如果要做移动端，这个管线哪些地方需要改（TBDR、带宽、分辨率）？

## License

代码使用 MIT License，见 [LICENSE](LICENSE)。  
第三方模型/贴图不属于本仓库，其版权与授权归原作者所有；请勿把受限资源重新分发。
