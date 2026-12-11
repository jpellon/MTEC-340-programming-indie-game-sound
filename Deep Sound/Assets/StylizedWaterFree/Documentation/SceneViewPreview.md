# Scene-view preview (Free 1.0.1)

The Game camera and the Editor Scene camera are separate. A Game camera requesting Depth/Opaque textures does not guarantee that a Unity 6 Scene view receives the same resources. Missing opaque color uses the water shader's safe surface fallback and can look dark or opaque.

## Unity 6000.3 / URP 17.3, native Render Graph

1. Find the active URP Pipeline Asset in Graphics/Quality settings, then open its active Universal Renderer Data. Merely select it; do not enable global texture copies for this helper.
2. Choose **Tools > Stylized Water Free > Scene View > Add preview to selected Renderer Data**.
3. In Scene view use Shaded mode, Scene Lighting, Skybox and scene effects. Enable Animated Materials/Always Refresh to preview moving water. Move near the shoreline rather than evaluating shallow transparency from a distant overview.
4. Open the Game view and compare from a similar camera position. Linear/Gamma color, post-processing and different view angles can change appearance.

The command is explicit and idempotent; it does not run automatically on import. Disable/remove **Stylized Water Free Scene View Preview** from that Renderer Data to opt out. In Unity 6 Editor it requests URP depth/color only for Scene cameras and publishes the actual resource availability before water rendering. It owns no texture and does not change pipeline texture toggles. URP can allocate an opaque copy for each relevant Scene view, so multiple large viewports have Editor cost.

Game cameras retain their existing requirements: Depth and Opaque textures, Universal 3D Base camera and Copy Depth After Opaques. The helper adds no pass or texture in Players. The serialized feature type remains resolvable in Unity 2022, where its implementation is inert.

## Unity 2022.3 / URP 14

Game behavior is unchanged. Scene-view opaque color still follows the pipeline's Opaque Texture setting; camera overrides apply to Game cameras. Enabling a pipeline texture globally affects runtime cameras too, so assess that separately. The Unity 6 helper does not provide a URP 14 workaround.

## Scope and boundaries

Verified maintenance configurations: Unity 2022.3.62f1 / URP 14.0.12 / Windows DX11 / Gamma; Unity 6000.3.12f1 / URP 17.3.0 native Render Graph / Windows DX12 / Linear. The latter verifies this preview correction and the three demos/presets, not visual equivalence between color spaces or performance across devices. Keep the Gamma baseline when reproducing the original promotional palette.

The helper cannot correct absent seabed geometry, opaque/transparency prerequisites disabled on a Game camera, unlit/wireframe Scene modes, or an unsuitable viewing angle. It is independent of Pro and adds no planar reflections, interactions or underwater mode. Android, XR, custom camera stacks, other Unity/URP/API pairs and Unity 6 Render Graph Compatibility Mode are not validated by this maintenance pass.

## SSAO / Depth Normals compatibility correction

Version 1.0.1 also adds DepthNormals passes to the included opaque receiver and environment shaders. URP can use this prepass as the camera depth source when SSAO requests Depth Normals. In 1.0.0 these meshes were absent from that prepass, making water appear opaque/deep even with valid depth/opaque textures. The preview helper alone cannot repair missing geometry in a depth prepass. Import the full update, including both opaque shaders and Shaders/HLSL/WaterDepthNormals.hlsl with its metadata. Existing shader GUIDs, material values and forward appearance are preserved. SSAO can remain enabled; no renderer setting change is required. Existing leaf sway is reused by the normal prepass. These passes execute only when requested by the renderer and introduce no fullscreen effect.
