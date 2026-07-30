// Decompiled with JetBrains decompiler
// Type: GrassComputeScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
[ExecuteAlways]
public class GrassComputeScript : MonoBehaviour
{
  [Header("Components")]
  [SerializeField]
  private GrassPainter grassPainter;
  [SerializeField]
  private Mesh sourceMesh;
  [SerializeField]
  private Material material;
  [SerializeField]
  private ComputeShader computeShader;
  public int toolbarInt;
  [Header("优化选项")]
  [Tooltip("启用LOD系统，根据距离降低草的细节")]
  public bool enableLOD;
  [Tooltip("启用视锥体剔除，不渲染相机视野外的草")]
  public bool enableFrustumCulling;
  [Header("Blade")]
  public float grassHeight = 0.2f;
  public float grassWidth = 0.03f;
  [Range(0.0f, 1f)]
  public float grassRandomHeight = 0.25f;
  [Range(0.0f, 1f)]
  public float grassRandomWidth;
  [Range(0.0f, 1f)]
  public float bladeRadius = 0.6f;
  [Range(0.0f, 1f)]
  [Tooltip("移动端的弯曲度减少50%")]
  public float bladeForwardAmount = 0.38f;
  [Range(1f, 5f)]
  public float bladeCurveAmount = 2f;
  [SerializeField]
  private ShaderInteractor interactor;
  public Camera cam;
  public Texture rtTex;
  [Header("Wind")]
  [Range(-5f, 5f)]
  public float windXSpeed = 1f;
  [Range(-5f, 5f)]
  public float windYSpeed = 1f;
  [Range(0.0f, 1f)]
  public float windStrength = 0.05f;
  [Range(0.0f, 1f)]
  public float noiseTilling;
  public Texture2D noiseTex;
  [Header("Interactor")]
  public float affectRadius = 0.3f;
  public float affectStrength = 5f;
  [Header("LOD")]
  [Header("LOD 距离设置")]
  [Tooltip("近距离LOD阈值 - 小于此距离使用最高细节")]
  public float lodDistanceNear = 10f;
  [Tooltip("中距离LOD阈值 - 小于此距离使用中等细节")]
  public float lodDistanceMid = 25f;
  [Tooltip("远距离LOD阈值 - 小于此距离使用低细节，大于此距离不渲染")]
  public float lodDistanceFar = 40f;
  [Header("Material")]
  [Range(-1f, 1f)]
  public float mapColorLerp = 0.5f;
  public float gloss = 512f;
  [ColorUsage(true, true)]
  public Color topTint = new Color(0.0f, 1f, 1f);
  public Vector4 worldUVST = new Vector4(1f, 1f, 0.5f, 0.5f);
  public float ambientStrength = 0.1f;
  [Header("Other")]
  public ShadowCastingMode castShadow;
  private Camera m_MainCamera;
  [SerializeField]
  private MeshFilter filter;
  private readonly int m_AllowedBladesPerVertex = 50;
  private readonly int m_AllowedSegmentsPerBlade = 7;
  private bool m_Initialized;
  private ComputeBuffer m_SourceVertBuffer;
  private ComputeBuffer m_DrawBuffer;
  private ComputeBuffer m_ArgsBuffer;
  private ComputeShader m_InstantiatedComputeShader;
  private Material m_InstantiatedMaterial;
  private int m_IdGrassKernel;
  private int m_DispatchSize;
  private Bounds m_LocalBounds;
  private Camera sceneCam;
  private const int SOURCE_VERT_STRIDE = 44;
  private const int DRAW_STRIDE = 108;
  private const int INDIRECT_ARGS_STRIDE = 16 /*0x10*/;
  private int[] argsBufferReset = new int[4]{ 0, 1, 0, 0 };

  private void OnValidate()
  {
    this.m_MainCamera = Camera.main;
    this.grassPainter = this.GetComponent<GrassPainter>();
    this.filter = this.GetComponent<MeshFilter>();
    this.sourceMesh = this.GetComponent<MeshFilter>().sharedMesh;
  }

  private void Start() => Singleton<CutSceneManager>.instance.RegisterGrassComputeScript(this);

  private void OnEnable()
  {
    if (DevicePerformanceUtil.GetDevicePerformanceLevel() < DevicePerformanceLevel.High)
      return;
    if (Application.isPlaying)
    {
      this.enableLOD = true;
      this.enableFrustumCulling = true;
    }
    if (this.m_Initialized)
      this.OnDisable();
    this.m_MainCamera = Camera.main;
    this.sourceMesh = this.filter.sharedMesh;
    if ((UnityEngine.Object) this.grassPainter != (UnityEngine.Object) null && (UnityEngine.Object) this.sourceMesh == (UnityEngine.Object) null)
    {
      this.sourceMesh = this.grassPainter.GenMesh();
      this.filter.mesh = this.sourceMesh;
    }
    if ((UnityEngine.Object) this.grassPainter == (UnityEngine.Object) null || (UnityEngine.Object) this.sourceMesh == (UnityEngine.Object) null || (UnityEngine.Object) this.computeShader == (UnityEngine.Object) null || (UnityEngine.Object) this.material == (UnityEngine.Object) null || this.sourceMesh.vertexCount == 0)
      return;
    this.m_Initialized = true;
    this.m_InstantiatedComputeShader = UnityEngine.Object.Instantiate<ComputeShader>(this.computeShader);
    this.m_InstantiatedMaterial = UnityEngine.Object.Instantiate<Material>(this.material);
    Vector3[] vertices = this.sourceMesh.vertices;
    Vector3[] normals = this.sourceMesh.normals;
    Vector2[] uv = this.sourceMesh.uv;
    Color[] colors = this.sourceMesh.colors;
    GrassComputeScript.SourceVertex[] data = new GrassComputeScript.SourceVertex[vertices.Length];
    for (int index = 0; index < data.Length; ++index)
    {
      Color color = colors[index];
      data[index] = new GrassComputeScript.SourceVertex()
      {
        positionOS = vertices[index],
        normalOS = normals[index],
        uv = uv[index],
        color = new Vector3(color.r, color.g, color.b)
      };
    }
    int length = data.Length;
    int val1 = Mathf.Max(1, this.m_AllowedBladesPerVertex);
    int val2 = Mathf.Max(1, this.m_AllowedSegmentsPerBlade);
    int num = val1 * ((val2 - 1) * 2 + 1);
    this.m_SourceVertBuffer = new ComputeBuffer(data.Length, 44, ComputeBufferType.Structured, ComputeBufferMode.Immutable);
    this.m_SourceVertBuffer.SetData((Array) data);
    this.m_DrawBuffer = new ComputeBuffer(length * num, 108, ComputeBufferType.Append);
    this.m_DrawBuffer.SetCounterValue(0U);
    this.m_ArgsBuffer = new ComputeBuffer(1, 16 /*0x10*/, ComputeBufferType.DrawIndirect);
    this.m_IdGrassKernel = this.m_InstantiatedComputeShader.FindKernel("Main");
    this.m_InstantiatedComputeShader.SetBuffer(this.m_IdGrassKernel, "_SourceVertices", this.m_SourceVertBuffer);
    this.m_InstantiatedComputeShader.SetBuffer(this.m_IdGrassKernel, "_DrawTriangles", this.m_DrawBuffer);
    this.m_InstantiatedComputeShader.SetBuffer(this.m_IdGrassKernel, "_IndirectArgsBuffer", this.m_ArgsBuffer);
    this.m_InstantiatedComputeShader.SetInt("_NumSourceVertices", length);
    this.m_InstantiatedComputeShader.SetInt("_MaxBladesPerVertex", val1);
    this.m_InstantiatedComputeShader.SetInt("_MaxSegmentsPerBlade", val2);
    this.m_InstantiatedComputeShader.SetFloat("_WindXSpeed", this.windXSpeed);
    this.m_InstantiatedComputeShader.SetFloat("_WindYSpeed", this.windYSpeed);
    this.m_InstantiatedMaterial.SetBuffer("_DrawTriangles", this.m_DrawBuffer);
    this.m_InstantiatedMaterial.SetColor("_TopTint", this.topTint);
    this.m_InstantiatedMaterial.SetFloat("_AmbientStrength", this.ambientStrength);
    this.m_InstantiatedMaterial.SetFloat("_MapColorLerp", this.mapColorLerp);
    this.m_InstantiatedMaterial.SetFloat("_Gloss", this.gloss);
    this.m_InstantiatedMaterial.SetFloat("_NoiseTilling", this.noiseTilling);
    this.m_InstantiatedMaterial.SetVector("_WorldUVST", this.worldUVST);
    this.m_InstantiatedMaterial.SetFloat("_WindXSpeed", this.windXSpeed);
    this.m_InstantiatedMaterial.SetFloat("_WindYSpeed", this.windYSpeed);
    this.m_InstantiatedMaterial.SetFloat("_WindIntensity", this.windStrength);
    this.m_InstantiatedMaterial.SetTexture("_NoiseTex", (Texture) this.noiseTex);
    if ((UnityEngine.Object) this.rtTex != (UnityEngine.Object) null)
      this.m_InstantiatedMaterial.SetTexture("_MapTex", this.rtTex);
    uint x;
    this.m_InstantiatedComputeShader.GetKernelThreadGroupSizes(this.m_IdGrassKernel, out x, out uint _, out uint _);
    this.m_DispatchSize = Mathf.CeilToInt((float) length / (float) x);
    this.m_LocalBounds = this.sourceMesh.bounds;
    this.m_LocalBounds.Expand(Mathf.Max(this.grassHeight + this.grassRandomHeight, this.grassWidth + this.grassRandomWidth));
    this.SetGrassDataBase();
    this.UpdateFrustumPlanes();
  }

  private void OnDisable()
  {
    if (this.m_Initialized)
    {
      if (Application.isPlaying)
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) this.m_InstantiatedComputeShader);
        UnityEngine.Object.Destroy((UnityEngine.Object) this.m_InstantiatedMaterial);
      }
      else
      {
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_InstantiatedComputeShader);
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_InstantiatedMaterial);
      }
      this.m_SourceVertBuffer?.Release();
      this.m_DrawBuffer?.Release();
      this.m_ArgsBuffer?.Release();
    }
    this.m_Initialized = false;
  }

  private void Update()
  {
    if (!Application.isPlaying)
    {
      this.OnDisable();
      this.OnEnable();
    }
    if (!this.m_Initialized)
      return;
    this.UpdateFrustumPlanes();
    this.m_DrawBuffer.SetCounterValue(0U);
    this.m_ArgsBuffer.SetData((Array) this.argsBufferReset);
    Bounds bounds = this.TransformBounds(this.m_LocalBounds);
    this.SetGrassDataUpdate();
    this.m_InstantiatedComputeShader.Dispatch(this.m_IdGrassKernel, this.m_DispatchSize, 1, 1);
    Graphics.DrawProceduralIndirect(this.m_InstantiatedMaterial, bounds, MeshTopology.Triangles, this.m_ArgsBuffer, castShadows: this.castShadow, layer: this.gameObject.layer);
  }

  private void UpdateFrustumPlanes()
  {
    if (!this.m_Initialized)
      return;
    Camera mainCamera = this.m_MainCamera;
    if ((UnityEngine.Object) mainCamera == (UnityEngine.Object) null)
      return;
    Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
    Vector4[] values = new Vector4[6];
    for (int index = 0; index < 6; ++index)
      values[index] = new Vector4(frustumPlanes[index].normal.x, frustumPlanes[index].normal.y, frustumPlanes[index].normal.z, frustumPlanes[index].distance);
    this.m_InstantiatedComputeShader.SetVectorArray("_CameraFrustumPlanes", values);
  }

  private void SetGrassDataBase()
  {
    this.m_InstantiatedComputeShader.SetMatrix("_LocalToWorld", this.transform.localToWorldMatrix);
    this.m_InstantiatedComputeShader.SetFloat("_Time", Time.time);
    this.m_InstantiatedComputeShader.SetFloat("_GrassHeight", this.grassHeight);
    this.m_InstantiatedComputeShader.SetFloat("_GrassWidth", this.grassWidth);
    this.m_InstantiatedComputeShader.SetFloat("_GrassRandomHeight", this.grassRandomHeight);
    this.m_InstantiatedComputeShader.SetFloat("_GrassRandomWidth", this.grassRandomWidth);
    this.m_InstantiatedComputeShader.SetFloat("_InteractorRadius", this.affectRadius);
    this.m_InstantiatedComputeShader.SetFloat("_InteractorStrength", this.affectStrength);
    this.m_InstantiatedComputeShader.SetFloat("_BladeRadius", this.bladeRadius);
    this.m_InstantiatedComputeShader.SetFloat("_BladeForward", this.bladeForwardAmount);
    this.m_InstantiatedComputeShader.SetFloat("_BladeCurve", Mathf.Max(0.0f, this.bladeCurveAmount));
    this.m_InstantiatedComputeShader.SetFloat("_LODDistanceNear", this.lodDistanceNear);
    this.m_InstantiatedComputeShader.SetFloat("_LODDistanceMid", this.lodDistanceMid);
    this.m_InstantiatedComputeShader.SetFloat("_LODDistanceFar", this.lodDistanceFar);
    this.m_InstantiatedComputeShader.SetBool("_EnableLOD", this.enableLOD);
    this.m_InstantiatedComputeShader.SetBool("_EnableFrustumCulling", this.enableFrustumCulling);
  }

  private void SetGrassDataUpdate()
  {
    this.m_InstantiatedComputeShader.SetFloat("_Time", Time.time);
    this.m_InstantiatedComputeShader.SetFloat("_LODDistanceNear", this.lodDistanceNear);
    this.m_InstantiatedComputeShader.SetFloat("_LODDistanceMid", this.lodDistanceMid);
    this.m_InstantiatedComputeShader.SetFloat("_LODDistanceFar", this.lodDistanceFar);
    this.m_InstantiatedComputeShader.SetBool("_EnableLOD", this.enableLOD);
    this.m_InstantiatedComputeShader.SetBool("_EnableFrustumCulling", this.enableFrustumCulling);
    if (!((UnityEngine.Object) this.m_MainCamera != (UnityEngine.Object) null))
      return;
    this.m_InstantiatedComputeShader.SetVector("_CameraPositionWS", (Vector4) this.m_MainCamera.transform.position);
  }

  private Bounds TransformBounds(Bounds boundsOS)
  {
    Vector3 vector3_1 = this.transform.TransformPoint(boundsOS.center);
    Vector3 extents = boundsOS.extents;
    Vector3 vector3_2 = this.transform.TransformVector(extents.x, 0.0f, 0.0f);
    Vector3 vector3_3 = this.transform.TransformVector(0.0f, extents.y, 0.0f);
    Vector3 vector3_4 = this.transform.TransformVector(0.0f, 0.0f, extents.z);
    extents.x = Mathf.Abs(vector3_2.x) + Mathf.Abs(vector3_3.x) + Mathf.Abs(vector3_4.x);
    extents.y = Mathf.Abs(vector3_2.y) + Mathf.Abs(vector3_3.y) + Mathf.Abs(vector3_4.y);
    extents.z = Mathf.Abs(vector3_2.z) + Mathf.Abs(vector3_3.z) + Mathf.Abs(vector3_4.z);
    return new Bounds()
    {
      center = vector3_1,
      extents = extents
    };
  }

  private struct SourceVertex
  {
    public Vector3 positionOS;
    public Vector3 normalOS;
    public Vector2 uv;
    public Vector3 color;
  }
}
