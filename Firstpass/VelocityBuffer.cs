// Decompiled with JetBrains decompiler
// Type: VelocityBuffer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[RequireComponent(typeof (Camera), typeof (FrustumJitter))]
[AddComponentMenu("Playdead/VelocityBuffer")]
public class VelocityBuffer : EffectBase
{
  private const RenderTextureFormat velocityFormat = RenderTextureFormat.RGFloat;
  private Camera _camera;
  private FrustumJitter _frustumJitter;
  public Shader velocityShader;
  private Material velocityMaterial;
  private RenderTexture[] velocityBuffer;
  private RenderTexture[] velocityNeighborMax;
  private bool[] paramInitialized;
  private Vector4[] paramProjectionExtents;
  private Matrix4x4[] paramCurrV;
  private Matrix4x4[] paramCurrVP;
  private Matrix4x4[] paramPrevVP;
  private Matrix4x4[] paramPrevVP_NoFlip;
  private int activeEyeIndex = -1;
  public bool neighborMaxGen;
  public VelocityBuffer.NeighborMaxSupport neighborMaxSupport = VelocityBuffer.NeighborMaxSupport.TileSize20;
  private float timeScaleNextFrame;

  public RenderTexture activeVelocityBuffer
  {
    get
    {
      return this.activeEyeIndex == -1 ? (RenderTexture) null : this.velocityBuffer[this.activeEyeIndex];
    }
  }

  public RenderTexture activeVelocityNeighborMax
  {
    get
    {
      return this.activeEyeIndex == -1 ? (RenderTexture) null : this.velocityNeighborMax[this.activeEyeIndex];
    }
  }

  public float timeScale { get; private set; }

  private void Reset()
  {
    this._camera = this.GetComponent<Camera>();
    this._frustumJitter = this.GetComponent<FrustumJitter>();
  }

  private void Clear()
  {
    this.EnsureArray<bool>(ref this.paramInitialized, 2);
    this.paramInitialized[0] = false;
    this.paramInitialized[1] = false;
  }

  private void Awake()
  {
    this.Reset();
    this.Clear();
  }

  private void Start() => this.timeScaleNextFrame = Time.timeScale;

  private void OnPreRender() => this.EnsureDepthTexture(this._camera);

  private void OnPostRender()
  {
    this.EnsureArray<RenderTexture>(ref this.velocityBuffer, 2);
    this.EnsureArray<RenderTexture>(ref this.velocityNeighborMax, 2);
    this.EnsureArray<bool>(ref this.paramInitialized, 2);
    this.EnsureArray<Vector4>(ref this.paramProjectionExtents, 2);
    this.EnsureArray<Matrix4x4>(ref this.paramCurrV, 2);
    this.EnsureArray<Matrix4x4>(ref this.paramCurrVP, 2);
    this.EnsureArray<Matrix4x4>(ref this.paramPrevVP, 2);
    this.EnsureArray<Matrix4x4>(ref this.paramPrevVP_NoFlip, 2);
    this.EnsureMaterial(ref this.velocityMaterial, this.velocityShader);
    if ((Object) this.velocityMaterial == (Object) null)
      return;
    this.timeScale = this.timeScaleNextFrame;
    this.timeScaleNextFrame = (double) Time.timeScale == 0.0 ? this.timeScaleNextFrame : Time.timeScale;
    int index1 = this._camera.stereoActiveEye == Camera.MonoOrStereoscopicEye.Right ? 1 : 0;
    int pixelWidth = this._camera.pixelWidth;
    int pixelHeight = this._camera.pixelHeight;
    if (this.EnsureRenderTarget(ref this.velocityBuffer[index1], pixelWidth, pixelHeight, RenderTextureFormat.RGFloat, FilterMode.Point, 16 /*0x10*/))
      this.Clear();
    this.EnsureKeyword(this.velocityMaterial, "CAMERA_PERSPECTIVE", !this._camera.orthographic);
    this.EnsureKeyword(this.velocityMaterial, "CAMERA_ORTHOGRAPHIC", this._camera.orthographic);
    this.EnsureKeyword(this.velocityMaterial, "TILESIZE_10", this.neighborMaxSupport == VelocityBuffer.NeighborMaxSupport.TileSize10);
    this.EnsureKeyword(this.velocityMaterial, "TILESIZE_20", this.neighborMaxSupport == VelocityBuffer.NeighborMaxSupport.TileSize20);
    this.EnsureKeyword(this.velocityMaterial, "TILESIZE_40", this.neighborMaxSupport == VelocityBuffer.NeighborMaxSupport.TileSize40);
    if (this._camera.stereoEnabled)
    {
      for (int index2 = 0; index2 != 2; ++index2)
      {
        Camera.StereoscopicEye eye = (Camera.StereoscopicEye) index2;
        Matrix4x4 stereoViewMatrix = this._camera.GetStereoViewMatrix(eye);
        Matrix4x4 projectionMatrix1 = GL.GetGPUProjectionMatrix(this._camera.GetStereoProjectionMatrix(eye), true);
        Matrix4x4 projectionMatrix2 = GL.GetGPUProjectionMatrix(this._camera.GetStereoProjectionMatrix(eye), false);
        Matrix4x4 matrix4x4 = this.paramInitialized[index2] ? this.paramCurrV[index2] : stereoViewMatrix;
        this.paramInitialized[index2] = true;
        this.paramProjectionExtents[index2] = this._camera.GetProjectionExtents(eye);
        this.paramCurrV[index2] = stereoViewMatrix;
        this.paramCurrVP[index2] = projectionMatrix1 * stereoViewMatrix;
        this.paramPrevVP[index2] = projectionMatrix1 * matrix4x4;
        this.paramPrevVP_NoFlip[index2] = projectionMatrix2 * matrix4x4;
      }
    }
    else
    {
      Matrix4x4 worldToCameraMatrix = this._camera.worldToCameraMatrix;
      Matrix4x4 projectionMatrix3 = GL.GetGPUProjectionMatrix(this._camera.projectionMatrix, true);
      Matrix4x4 projectionMatrix4 = GL.GetGPUProjectionMatrix(this._camera.projectionMatrix, false);
      Matrix4x4 matrix4x4 = this.paramInitialized[0] ? this.paramCurrV[0] : worldToCameraMatrix;
      this.paramInitialized[0] = true;
      this.paramProjectionExtents[0] = this._frustumJitter.enabled ? this._camera.GetProjectionExtents(this._frustumJitter.activeSample.x, this._frustumJitter.activeSample.y) : this._camera.GetProjectionExtents();
      this.paramCurrV[0] = worldToCameraMatrix;
      this.paramCurrVP[0] = projectionMatrix3 * worldToCameraMatrix;
      this.paramPrevVP[0] = projectionMatrix3 * matrix4x4;
      this.paramPrevVP_NoFlip[0] = projectionMatrix4 * matrix4x4;
    }
    RenderTexture active = RenderTexture.active;
    RenderTexture.active = this.velocityBuffer[index1];
    GL.Clear(true, true, Color.black);
    this.velocityMaterial.SetVectorArray("_ProjectionExtents", this.paramProjectionExtents);
    this.velocityMaterial.SetMatrixArray("_CurrV", this.paramCurrV);
    this.velocityMaterial.SetMatrixArray("_CurrVP", this.paramCurrVP);
    this.velocityMaterial.SetMatrixArray("_PrevVP", this.paramPrevVP);
    this.velocityMaterial.SetMatrixArray("_PrevVP_NoFlip", this.paramPrevVP_NoFlip);
    this.velocityMaterial.SetPass(0);
    this.DrawFullscreenQuad();
    List<VelocityBufferTag> activeObjects = VelocityBufferTag.activeObjects;
    int index3 = 0;
    for (int count = activeObjects.Count; index3 != count; ++index3)
    {
      VelocityBufferTag velocityBufferTag = activeObjects[index3];
      if ((Object) velocityBufferTag != (Object) null && velocityBufferTag.rendering && (Object) velocityBufferTag.mesh != (Object) null)
      {
        this.velocityMaterial.SetMatrix("_CurrM", velocityBufferTag.localToWorldCurr);
        this.velocityMaterial.SetMatrix("_PrevM", velocityBufferTag.localToWorldPrev);
        this.velocityMaterial.SetPass(velocityBufferTag.meshSmrActive ? 2 : 1);
        for (int materialIndex = 0; materialIndex != velocityBufferTag.mesh.subMeshCount; ++materialIndex)
          Graphics.DrawMeshNow(velocityBufferTag.mesh, Matrix4x4.identity, materialIndex);
      }
    }
    if (this.neighborMaxGen)
    {
      int num = 1;
      switch (this.neighborMaxSupport)
      {
        case VelocityBuffer.NeighborMaxSupport.TileSize10:
          num = 10;
          break;
        case VelocityBuffer.NeighborMaxSupport.TileSize20:
          num = 20;
          break;
        case VelocityBuffer.NeighborMaxSupport.TileSize40:
          num = 40;
          break;
      }
      int width = pixelWidth / num;
      int height = pixelHeight / num;
      this.EnsureRenderTarget(ref this.velocityNeighborMax[index1], width, height, RenderTextureFormat.RGFloat, FilterMode.Bilinear);
      RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.RGFloat);
      RenderTexture.active = temporary;
      this.velocityMaterial.SetTexture("_VelocityTex", (Texture) this.velocityBuffer[index1]);
      this.velocityMaterial.SetVector("_VelocityTex_TexelSize", new Vector4(1f / (float) pixelWidth, 1f / (float) pixelHeight, 0.0f, 0.0f));
      this.velocityMaterial.SetPass(3);
      this.DrawFullscreenQuad();
      RenderTexture.active = this.velocityNeighborMax[index1];
      this.velocityMaterial.SetTexture("_VelocityTex", (Texture) temporary);
      this.velocityMaterial.SetVector("_VelocityTex_TexelSize", new Vector4(1f / (float) width, 1f / (float) height, 0.0f, 0.0f));
      this.velocityMaterial.SetPass(4);
      this.DrawFullscreenQuad();
      RenderTexture.ReleaseTemporary(temporary);
    }
    else
    {
      this.ReleaseRenderTarget(ref this.velocityNeighborMax[0]);
      this.ReleaseRenderTarget(ref this.velocityNeighborMax[1]);
    }
    RenderTexture.active = active;
    this.activeEyeIndex = index1;
  }

  private void OnApplicationQuit()
  {
    if (this.velocityBuffer != null)
    {
      this.ReleaseRenderTarget(ref this.velocityBuffer[0]);
      this.ReleaseRenderTarget(ref this.velocityBuffer[1]);
    }
    if (this.velocityNeighborMax == null)
      return;
    this.ReleaseRenderTarget(ref this.velocityNeighborMax[0]);
    this.ReleaseRenderTarget(ref this.velocityNeighborMax[1]);
  }

  public enum NeighborMaxSupport
  {
    TileSize10,
    TileSize20,
    TileSize40,
  }
}
