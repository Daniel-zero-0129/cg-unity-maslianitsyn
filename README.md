# Night Clearing — Interactive 3D Computer Graphics Scene

An interactive nocturnal 3D environment built in **Unity 6 (URP)** for the Computer Graphics course. The scene depicts a quiet moonlit clearing with a procedural terrain, custom-modeled stargazer figures, a hovering star hierarchy, custom HLSL shaders, procedural textures and audio, physics-driven falling stars, and animated characters.

**Author:** Danylo Maslianitsyn  
**Engine:** Unity 6 (Universal Render Pipeline)  
**Tools:** C# (New Input System, Mesh API), HLSL, Blender, Mixamo, Git + Git LFS

---

## Live Demo & Downloads

- **Play in Browser (WebGL):** ` https://daniel-zero-0129.github.io/cg-unity-maslianitsyn/`
- **Windows Build (Release v1.0):** `https://github.com/Daniel-zero-0129/cg-unity-maslianitsyn/releases/tag/1.0`
- **Video Walkthrough (2 min):** In release batch

---

## Controls

| Input                             | Action                                                   |
| :-------------------------------- | :------------------------------------------------------- |
| **W / A / S / D** + **Q / E**     | Free-fly movement around the clearing                    |
| **Hold Right Mouse Button (RMB)** | Look around (camera rotation)                            |
| **Mouse Scroll Wheel**            | Adjust Field of View (Perspective) / Zoom (Orthographic) |
| **Left Mouse Button (LMB)**       | Raycast interaction — click stars to toggle glow color   |
| **P**                             | Switch between Perspective and Orthographic projection   |
| **M**                             | Mute / Unmute procedural nocturnal ambient audio         |
| **Esc**                           | Open / Close Start Menu (Instructions, Restart, Quit)    |

---

## Syllabus Compliance & Technical Features

| Category                     | Requirement                                                           | Implementation in Project                                                                                                                                                                                                                                                                                                                                   |
| :--------------------------- | :-------------------------------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Transformations & Camera** | Scene hierarchy, rotations, camera modes, raycasting                  | Parent-child `StarSystem_Parent` hierarchy with quaternion/deltaTime orbit; Bezier shooting star; `NightCameraController.cs` (free-fly, Perspective/Orthographic toggle); `StarRaycaster.cs` (LMB click feedback).                                                                                                                                          |
| **3D Modeling**              | Procedural mesh + custom Blender models with UVs                      | Runtime procedural clearing mesh (`NightClearingTerrain`) via Unity Mesh API; two custom low-poly models in `BlenderSource/` (`StargazerFigure.blend`, `FallingStar.blend`) with Smooth Shading, recalculated normals, and Smart UV Project exported to `Assets/Models/`.                                                                                   |
| **Shading & Materials**      | Custom HLSL shaders + PBR/Emissive materials                          | Custom URP HLSL **Blinn-Phong / Lambert** shader with Normal Map support (`StargazerBlinnPhongMat`); custom **Fresnel Rim Glow** shader (`StarFresnelMat`); URP Lit PBR and Emissive materials.                                                                                                                                                             |
| **Texture Mapping**          | Skybox, PBR maps, Normal map, Tiling, Animated UV, Procedural texture | `Assets/Editor/NightTextureGenerator.cs` generates a 6-sided starry Skybox (`Clamp` wrap) and seamless PBR maps (Albedo, Normal, Metallic/Smoothness, AO with Trilinear filtering & mipmaps, `3x3` tiling); `AnimatedUVScroller.cs` drives the starry pond; `ProceduralPerlinTexture.cs` generates a runtime Perlin + ring texture on the central pedestal. |
| **Lighting & Rendering**     | 3 light types, shadows, probes, GI, Occlusion, Post-Processing        | **Directional** (moonlight, Mixed, custom Depth/Normal shadow bias), **Point** (star core, Realtime), and **Spot** (sky beam, Mixed) lights with Soft Shadows; `Light Probe Group`, baked `Reflection Probe`, baked Lightmaps, baked Occlusion Culling; URP `Global Volume` (**ACES Tonemapping**, **Bloom**, **Vignette**) + **SMAA**.                     |
| **Physics & Simulation**     | Rigidbody, Colliders, Collision events, Optimization                  | `FallingStar.cs` & `StarfallManager.cs`: **Object Pooling** (14 stars) with `Rigidbody`, `SphereCollider`, `TrailRenderer`, bouncy `Physics Material` (`StarBounce`), pre-baked `Mesh Colliders` on figures, and `OnCollisionEnter` impact color flash + sky respawn.                                                                                       |
| **Particles & Animation**    | Particle System, Keyframe Easing, Skeletal Animator Blend Tree        | `StardustFireflies` additive Particle System with Velocity & Noise; `AstralCrystal_Keyframe` using `CrystalHoverEase.anim` (non-linear ease-in-out curves); Mixamo Humanoid character (`StarWanderer`) with `WandererAnimator` 1D Blend Tree (`Idle` → `Walk`) driven by `StarWandererPatrol.cs`.                                                           |
| **UI & Audio**               | Start menu, HUD, Restart/Quit, Audio                                  | `NightClearingUI.cs` builds a responsive Start Menu, HUD bar, Restart, and Quit controls; `NightAmbientAudio.cs` synthesizes a seamless 8-second looping nocturnal chord + chime clip at runtime (zero external audio dependencies, WebGL autoplay-safe).                                                                                                   |

---

## Screenshots

_(Add 4 screenshots to `Documentation/Screenshots/` with these filenames)_

|                            Overview                            |                  Custom Shaders & Figures                   |
| :------------------------------------------------------------: | :---------------------------------------------------------: |
|     ![Overview](Documentation/Screenshots/01_overview.png)     | ![Figures](Documentation/Screenshots/02_figures_shader.png) |
|                   **Orthographic Top View**                    |                    **Start Menu & HUD**                     |
| ![Orthographic](Documentation/Screenshots/03_orthographic.png) |       ![Menu](Documentation/Screenshots/04_menu.png)        |

---

## Project Structure

```text
cg-unity-maslianitsyn/
├── Assets/
│   ├── Animations/        # CrystalHoverEase.anim, WandererAnimator.controller
│   ├── Editor/            # NightTextureGenerator.cs (Editor-only generator)
│   ├── Materials/         # URP Lit, Custom Shader materials, Skybox, StarBounce
│   ├── Models/            # StargazerFigure.fbx, FallingStar.fbx, Mixamo/
│   ├── Prefabs/           # FallingStar.prefab
│   ├── Scenes/            # NightClearing.unity
│   ├── Scripts/           # Camera, Raycast, Starfall, UV, Perlin, Patrol, UI, Audio
│   ├── Shaders/           # Custom Blinn-Phong & Fresnel HLSL shaders
│   └── Textures/          # Generated Skybox & PBR maps
├── BlenderSource/         # Original .blend source files
├── Documentation/         # Screenshots and presentation slides
└── docs/                  # WebGL build deployed via GitHub Pages
```

---

## Credits & Third-Party Assets

- **3D Models (`StargazerFigure`, `FallingStar`):** Created from scratch in Blender.
- **Textures, Skybox, Terrain Mesh, Shaders, Ambient Audio:** Procedurally generated via custom C# and HLSL code.
- **Humanoid Character & Animations (`Idle`, `Walking`):** Adobe Mixamo (royalty-free).
