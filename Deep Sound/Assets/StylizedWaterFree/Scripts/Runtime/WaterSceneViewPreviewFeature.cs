using UnityEngine;
using UnityEngine.Rendering.Universal;
#if UNITY_EDITOR && UNITY_6000_3_OR_NEWER
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
#endif

namespace StylizedWaterFree
{
    /// <summary>Optional Unity 6.3 Scene-view inputs. This feature is inert in Players.</summary>
    public sealed class WaterSceneViewPreviewFeature : ScriptableRendererFeature
    {
#if UNITY_EDITOR && UNITY_6000_3_OR_NEWER
        PreviewPass preview;
        public override void Create() { preview = new PreviewPass(); }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            if (data.cameraData.camera.cameraType != CameraType.SceneView || !(renderer is UniversalRenderer)) return;
            renderer.EnqueuePass(preview);
        }
        sealed class PreviewPass : ScriptableRenderPass
        {
            static readonly int Flags = Shader.PropertyToID("_SWF_CameraTextures");
            sealed class PassData { public Vector4 flags; }
            public PreviewPass()
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
                ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Color);
            }
            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
            {
                var resources = frameData.Get<UniversalResourceData>();
                using (var builder = graph.AddRasterRenderPass<PassData>("SWF Scene-view texture availability", out var data))
                {
                    bool depth = resources.cameraDepthTexture.IsValid(), color = resources.cameraOpaqueTexture.IsValid();
                    if (depth) builder.UseTexture(resources.cameraDepthTexture, AccessFlags.Read);
                    if (color) builder.UseTexture(resources.cameraOpaqueTexture, AccessFlags.Read);
                    data.flags = new Vector4(depth ? 1 : 0, color ? 1 : 0, 0, 0);
                    // Publish only after URP has produced this Scene camera's own inputs.
                    // The next camera's normal capability callback resets the binding.
                    builder.AllowGlobalStateModification(true);
                    builder.SetRenderFunc(static (PassData d, RasterGraphContext context) => context.cmd.SetGlobalVector(Flags, d.flags));
                }
            }
        }
#else
        // Keep the serialized feature type resolvable, with no pass, texture or callback in a build.
        public override void Create() { }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data) { }
#endif
    }
}
