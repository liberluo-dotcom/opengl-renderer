# Asset notice

This repository **does not ship any third-party model or texture assets**.

The original local project used models/textures from multiple sources, including:

- a PMX character model whose readme explicitly forbids re-uploading the model data;
- a Nanosuit model marked “For personal use only”;
- Sketchfab / LearnOpenGL sample assets with their own attribution terms.

To keep the repository redistributable, only code, shaders and diagrams are included.

## Expected local layout

```text
assets/
├─ ground/
│  └─ ground.obj
└─ delacey/
   └─ delacey_A2.pmx
```

The current entry point loads:

```cpp
Model ourModel("assets/delacey/delacey_A2.pmx");
Model ground("assets/ground/ground.obj");
```

You can replace these paths with any model supported by Assimp (OBJ / FBX / GLTF / PMX if your Assimp build supports it) and any ground mesh.

## If you want the original look

Use assets you have the right to use, and keep the attribution files next to them. Do **not** upload restricted character models or game-ripped textures to a public repository.
