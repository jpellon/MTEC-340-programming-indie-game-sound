#ifndef SWF_DEPTH_NORMALS_INCLUDED
#define SWF_DEPTH_NORMALS_INCLUDED
// Match URP's depth-normal encoding and optional rendering-layer attachment.
// V and the deformation-preserving vertex function are supplied by each opaque shader.
void SWFDepthNormals(V input, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC,
    out half4 outNormalWS : SV_Target0
#if defined(_WRITE_RENDERING_LAYERS)
    #if UNITY_VERSION >= 600000
    , out uint outRenderingLayers : SV_Target1
    #else
    , out float4 outRenderingLayers : SV_Target1
    #endif
#endif
)
{
    float3 normalWS = SafeNormalize(input.normalWS) * IS_FRONT_VFACE(facing, 1, -1);
#if defined(_GBUFFER_NORMALS_OCT)
    float2 octNormal = saturate(PackNormalOctQuadEncode(normalWS) * 0.5 + 0.5);
    outNormalWS = half4(PackFloat2To888(octNormal), 0);
#else
    outNormalWS = half4(normalWS, 0);
#endif
#if defined(_WRITE_RENDERING_LAYERS)
    #if UNITY_VERSION >= 600000
    outRenderingLayers = EncodeMeshRenderingLayer();
    #else
    outRenderingLayers = float4(EncodeMeshRenderingLayer(GetMeshRenderingLayer()), 0, 0, 0);
    #endif
#endif
}
#endif
