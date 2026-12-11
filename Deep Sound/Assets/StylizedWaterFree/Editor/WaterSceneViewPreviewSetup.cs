#if UNITY_6000_3_OR_NEWER
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StylizedWaterFree.Editor
{
    public static class WaterSceneViewPreviewSetup
    {
        /// <summary>Explicit setup only; never changes a pipeline asset or Game-camera settings.</summary>
        public static WaterSceneViewPreviewFeature Install(ScriptableRendererData renderer)
        {
            if (renderer == null) throw new ArgumentNullException(nameof(renderer));
            foreach (var item in renderer.rendererFeatures) if (item is WaterSceneViewPreviewFeature existing) return existing;
            Undo.RecordObject(renderer, "Add optional water Scene-view preview");
            var feature = ScriptableObject.CreateInstance<WaterSceneViewPreviewFeature>();
            feature.name = "Stylized Water Free Scene View Preview";
            AssetDatabase.AddObjectToAsset(feature, renderer); renderer.rendererFeatures.Add(feature);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string guid, out long id);
            var serialized = new SerializedObject(renderer); var map = serialized.FindProperty("m_RendererFeatureMap");
            map.arraySize = renderer.rendererFeatures.Count; map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(feature); EditorUtility.SetDirty(renderer); renderer.SetDirty(); AssetDatabase.SaveAssets();
            return feature;
        }
        [MenuItem("Tools/Stylized Water Free/Scene View/Add preview to selected Renderer Data")]
        static void InstallSelected()
        {
            var renderer = Selection.activeObject as UniversalRendererData;
            if (renderer == null)
            {
                EditorUtility.DisplayDialog("Water Scene-view preview", "Select your Universal Renderer Data asset first. This optional feature requests depth and opaque color only for Unity 6.3 Scene-view cameras. Game cameras and Players are unaffected. Underwater preview remains unsupported.", "OK");
                return;
            }
            Install(renderer); SceneView.RepaintAll();
        }
    }
}
#endif
