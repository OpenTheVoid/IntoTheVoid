// Decompiled with JetBrains decompiler
// Type: TemporalReprojection
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[RequireComponent(typeof (Camera), typeof (FrustumJitter), typeof (VelocityBuffer))]
[AddComponentMenu("Playdead/TemporalReprojection")]
public class TemporalReprojection : EffectBase
{
  private static RenderBuffer[] mrt = new RenderBuffer[2];
  private Camera _camera;
  private FrustumJitter _frustumJitter;
  private VelocityBuffer _velocityBuffer;
  public Shader reprojectionShader;
  private Material reprojectionMaterial;
  private RenderTexture[,] reprojectionBuffer;
  private int[] reprojectionIndex = new int[2]{ -1, -1 };
  public TemporalReprojection.Neighborhood neighborhood = TemporalReprojection.Neighborhood.MinMax3x3Rounded;
  public bool unjitterColorSamples = true;
  public bool unjitterNeighborhood;
  public bool unjitterReprojection;
  public bool useYCoCg;
  public bool useClipping = true;
  public bool useDilation = true;
  public bool useMotionBlur = true;
  public bool useOptimizations = true;
  [Range(0.0f, 1f)]
  public float feedbackMin = 0.88f;
  [Range(0.0f, 1f)]
  public float feedbackMax = 0.97f;
  public float motionBlurStrength = 1f;
  public bool motionBlurIgnoreFF;

  private void Reset()
  {
    this._camera = this.GetComponent<Camera>();
    this._frustumJitter = this.GetComponent<FrustumJitter>();
    this._velocityBuffer = this.GetComponent<VelocityBuffer>();
  }

  private void Clear()
  {
    this.EnsureArray<int>(ref this.reprojectionIndex, 2);
    this.reprojectionIndex[0] = -1;
    this.reprojectionIndex[1] = -1;
  }

  private void Awake()
  {
    this.Reset();
    this.Clear();
  }

  private void Resolve(RenderTexture source, RenderTexture destination)
  {
    this.EnsureArray<RenderTexture>(ref this.reprojectionBuffer, 2, 2);
    this.EnsureArray<int>(ref this.reprojectionIndex, 2, -1);
    this.EnsureMaterial(ref this.reprojectionMaterial, this.reprojectionShader);
    if ((Object) this.reprojectionMaterial == (Object) null)
    {
      Graphics.Blit((Texture) source, destination);
    }
    else
    {
      int index1 = this._camera.stereoActiveEye == Camera.MonoOrStereoscopicEye.Right ? 1 : 0;
      int width = source.width;
      int height = source.height;
      if (this.EnsureRenderTarget(ref this.reprojectionBuffer[index1, 0], width, height, RenderTextureFormat.ARGB32, FilterMode.Bilinear, antiAliasing: source.antiAliasing))
        this.Clear();
      if (this.EnsureRenderTarget(ref this.reprojectionBuffer[index1, 1], width, height, RenderTextureFormat.ARGB32, FilterMode.Bilinear, antiAliasing: source.antiAliasing))
        this.Clear();
      bool flag = !this._camera.stereoEnabled;
      this.EnsureKeyword(this.reprojectionMaterial, "CAMERA_PERSPECTIVE", !this._camera.orthographic);
      this.EnsureKeyword(this.reprojectionMaterial, "CAMERA_ORTHOGRAPHIC", this._camera.orthographic);
      this.EnsureKeyword(this.reprojectionMaterial, "MINMAX_3X3", this.neighborhood == TemporalReprojection.Neighborhood.MinMax3x3);
      this.EnsureKeyword(this.reprojectionMaterial, "MINMAX_3X3_ROUNDED", this.neighborhood == TemporalReprojection.Neighborhood.MinMax3x3Rounded);
      this.EnsureKeyword(this.reprojectionMaterial, "MINMAX_4TAP_VARYING", this.neighborhood == TemporalReprojection.Neighborhood.MinMax4TapVarying);
      this.EnsureKeyword(this.reprojectionMaterial, "UNJITTER_COLORSAMPLES", this.unjitterColorSamples);
      this.EnsureKeyword(this.reprojectionMaterial, "UNJITTER_NEIGHBORHOOD", this.unjitterNeighborhood);
      this.EnsureKeyword(this.reprojectionMaterial, "UNJITTER_REPROJECTION", this.unjitterReprojection);
      this.EnsureKeyword(this.reprojectionMaterial, "USE_YCOCG", this.useYCoCg);
      this.EnsureKeyword(this.reprojectionMaterial, "USE_CLIPPING", this.useClipping);
      this.EnsureKeyword(this.reprojectionMaterial, "USE_DILATION", this.useDilation);
      this.EnsureKeyword(this.reprojectionMaterial, "USE_MOTION_BLUR", this.useMotionBlur & flag);
      this.EnsureKeyword(this.reprojectionMaterial, "USE_MOTION_BLUR_NEIGHBORMAX", (Object) this._velocityBuffer.activeVelocityNeighborMax != (Object) null);
      this.EnsureKeyword(this.reprojectionMaterial, "USE_OPTIMIZATIONS", this.useOptimizations);
      if (this.reprojectionIndex[index1] == -1)
      {
        this.reprojectionIndex[index1] = 0;
        this.reprojectionBuffer[index1, this.reprojectionIndex[index1]].DiscardContents();
        Graphics.Blit((Texture) source, this.reprojectionBuffer[index1, this.reprojectionIndex[index1]]);
      }
      int index2 = this.reprojectionIndex[index1];
      int index3 = (this.reprojectionIndex[index1] + 1) % 2;
      Vector4 activeSample = this._frustumJitter.activeSample;
      activeSample.x /= (float) source.width;
      activeSample.y /= (float) source.height;
      activeSample.z /= (float) source.width;
      activeSample.w /= (float) source.height;
      this.reprojectionMaterial.SetVector("_JitterUV", activeSample);
      this.reprojectionMaterial.SetTexture("_VelocityBuffer", (Texture) this._velocityBuffer.activeVelocityBuffer);
      this.reprojectionMaterial.SetTexture("_VelocityNeighborMax", (Texture) this._velocityBuffer.activeVelocityNeighborMax);
      this.reprojectionMaterial.SetTexture("_MainTex", (Texture) source);
      this.reprojectionMaterial.SetTexture("_PrevTex", (Texture) this.reprojectionBuffer[index1, index2]);
      this.reprojectionMaterial.SetFloat("_FeedbackMin", this.feedbackMin);
      this.reprojectionMaterial.SetFloat("_FeedbackMax", this.feedbackMax);
      this.reprojectionMaterial.SetFloat("_MotionScale", this.motionBlurStrength * (this.motionBlurIgnoreFF ? Mathf.Min(1f, 1f / this._velocityBuffer.timeScale) : 1f));
      TemporalReprojection.mrt[0] = this.reprojectionBuffer[index1, index3].colorBuffer;
      TemporalReprojection.mrt[1] = destination.colorBuffer;
      Graphics.SetRenderTarget(TemporalReprojection.mrt, source.depthBuffer);
      this.reprojectionMaterial.SetPass(0);
      this.reprojectionBuffer[index1, index3].DiscardContents();
      this.DrawFullscreenQuad();
      this.reprojectionIndex[index1] = index3;
    }
  }

  private void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    if ((Object) destination != (Object) null && source.antiAliasing == destination.antiAliasing)
    {
      this.Resolve(source, destination);
    }
    else
    {
      RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, source.antiAliasing);
      this.Resolve(source, temporary);
      Graphics.Blit((Texture) temporary, destination);
      RenderTexture.ReleaseTemporary(temporary);
    }
  }

  private void OnApplicationQuit()
  {
    if (this.reprojectionBuffer == null)
      return;
    this.ReleaseRenderTarget(ref this.reprojectionBuffer[0, 0]);
    this.ReleaseRenderTarget(ref this.reprojectionBuffer[0, 1]);
    this.ReleaseRenderTarget(ref this.reprojectionBuffer[1, 0]);
    this.ReleaseRenderTarget(ref this.reprojectionBuffer[1, 1]);
  }

  public enum Neighborhood
  {
    MinMax3x3,
    MinMax3x3Rounded,
    MinMax4TapVarying,
  }
}
