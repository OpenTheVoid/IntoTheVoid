// Decompiled with JetBrains decompiler
// Type: FrustumJitter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[RequireComponent(typeof (Camera))]
[AddComponentMenu("Playdead/FrustumJitter")]
public class FrustumJitter : MonoBehaviour
{
  private static float[] points_Still = new float[2]
  {
    0.5f,
    0.5f
  };
  private static float[] points_Uniform2 = new float[4]
  {
    -0.25f,
    -0.25f,
    0.25f,
    0.25f
  };
  private static float[] points_Uniform4 = new float[8]
  {
    -0.25f,
    -0.25f,
    0.25f,
    -0.25f,
    0.25f,
    0.25f,
    -0.25f,
    0.25f
  };
  private static float[] points_Uniform4_Helix = new float[8]
  {
    -0.25f,
    -0.25f,
    0.25f,
    0.25f,
    0.25f,
    -0.25f,
    -0.25f,
    0.25f
  };
  private static float[] points_Uniform4_DoubleHelix = new float[16 /*0x10*/]
  {
    -0.25f,
    -0.25f,
    0.25f,
    0.25f,
    0.25f,
    -0.25f,
    -0.25f,
    0.25f,
    -0.25f,
    -0.25f,
    0.25f,
    -0.25f,
    -0.25f,
    0.25f,
    0.25f,
    0.25f
  };
  private static float[] points_SkewButterfly = new float[8]
  {
    -0.25f,
    -0.25f,
    0.25f,
    0.25f,
    0.125f,
    -0.125f,
    -0.125f,
    0.125f
  };
  private static float[] points_Rotated4 = new float[8]
  {
    -0.125f,
    -0.375f,
    0.375f,
    -0.125f,
    0.125f,
    0.375f,
    -0.375f,
    0.125f
  };
  private static float[] points_Rotated4_Helix = new float[8]
  {
    -0.125f,
    -0.375f,
    0.125f,
    0.375f,
    0.375f,
    -0.125f,
    -0.375f,
    0.125f
  };
  private static float[] points_Rotated4_Helix2 = new float[8]
  {
    -0.125f,
    -0.375f,
    0.125f,
    0.375f,
    -0.375f,
    0.125f,
    0.375f,
    -0.125f
  };
  private static float[] points_Poisson10 = new float[20]
  {
    -0.0419899f,
    0.163862273f,
    -0.172740072f,
    0.147539929f,
    0.124609552f,
    0.2077493f,
    0.0430753753f,
    -0.009706758f,
    -0.151931673f,
    -0.0150339678f,
    0.164015979f,
    0.060019f,
    0.200870931f,
    -0.120242253f,
    0.08359135f,
    -0.182517573f,
    -0.1195988f,
    -0.140013248f,
    -0.0309703f,
    -0.241584972f
  };
  private static float[] points_Pentagram = new float[10]
  {
    0.0f,
    0.2628655f,
    -0.1545085f,
    -0.2126625f,
    0.25f,
    0.08123f,
    -0.25f,
    0.08123f,
    0.1545085f,
    -0.2126625f
  };
  private static float[] points_Halton_2_3_x8 = new float[16 /*0x10*/];
  private static float[] points_Halton_2_3_x16 = new float[32 /*0x20*/];
  private static float[] points_Halton_2_3_x32 = new float[64 /*0x40*/];
  private static float[] points_Halton_2_3_x256 = new float[512 /*0x0200*/];
  private static float[] points_MotionPerp2 = new float[4]
  {
    0.0f,
    -0.25f,
    0.0f,
    0.25f
  };
  private Camera _camera;
  private Vector3 focalMotionPos = Vector3.zero;
  private Vector3 focalMotionDir = Vector3.right;
  public FrustumJitter.Pattern pattern = FrustumJitter.Pattern.Halton_2_3_X16;
  public float patternScale = 1f;
  public Vector4 activeSample = Vector4.zero;
  public int activeIndex = -2;

  private static void TransformPattern(float[] seq, float theta, float scale)
  {
    float num1 = Mathf.Cos(theta);
    float num2 = Mathf.Sin(theta);
    int index1 = 0;
    int index2 = 1;
    int length = seq.Length;
    while (index1 != length)
    {
      float num3 = scale * seq[index1];
      float num4 = scale * seq[index2];
      seq[index1] = (float) ((double) num3 * (double) num1 - (double) num4 * (double) num2);
      seq[index2] = (float) ((double) num3 * (double) num2 + (double) num4 * (double) num1);
      index1 += 2;
      index2 += 2;
    }
  }

  private static float HaltonSeq(int prime, int index = 1)
  {
    float num1 = 0.0f;
    float num2 = 1f;
    for (int index1 = index; index1 > 0; index1 = (int) Mathf.Floor((float) index1 / (float) prime))
    {
      num2 /= (float) prime;
      num1 += num2 * (float) (index1 % prime);
    }
    return num1;
  }

  private static void InitializeHalton_2_3(float[] seq)
  {
    int num1 = 0;
    for (int index = seq.Length / 2; num1 != index; ++num1)
    {
      float num2 = FrustumJitter.HaltonSeq(2, num1 + 1) - 0.5f;
      float num3 = FrustumJitter.HaltonSeq(3, num1 + 1) - 0.5f;
      seq[2 * num1] = num2;
      seq[2 * num1 + 1] = num3;
    }
  }

  static FrustumJitter()
  {
    Vector2 to = new Vector2(FrustumJitter.points_Pentagram[0] - FrustumJitter.points_Pentagram[2], FrustumJitter.points_Pentagram[1] - FrustumJitter.points_Pentagram[3]);
    Vector2 from = new Vector2(0.0f, 1f);
    FrustumJitter.TransformPattern(FrustumJitter.points_Pentagram, (float) (Math.PI / 180.0 * (0.5 * (double) Vector2.Angle(from, to))), 1f);
    FrustumJitter.InitializeHalton_2_3(FrustumJitter.points_Halton_2_3_x8);
    FrustumJitter.InitializeHalton_2_3(FrustumJitter.points_Halton_2_3_x16);
    FrustumJitter.InitializeHalton_2_3(FrustumJitter.points_Halton_2_3_x32);
    FrustumJitter.InitializeHalton_2_3(FrustumJitter.points_Halton_2_3_x256);
  }

  private static float[] AccessPointData(FrustumJitter.Pattern pattern)
  {
    switch (pattern)
    {
      case FrustumJitter.Pattern.Still:
        return FrustumJitter.points_Still;
      case FrustumJitter.Pattern.Uniform2:
        return FrustumJitter.points_Uniform2;
      case FrustumJitter.Pattern.Uniform4:
        return FrustumJitter.points_Uniform4;
      case FrustumJitter.Pattern.Uniform4_Helix:
        return FrustumJitter.points_Uniform4_Helix;
      case FrustumJitter.Pattern.Uniform4_DoubleHelix:
        return FrustumJitter.points_Uniform4_DoubleHelix;
      case FrustumJitter.Pattern.SkewButterfly:
        return FrustumJitter.points_SkewButterfly;
      case FrustumJitter.Pattern.Rotated4:
        return FrustumJitter.points_Rotated4;
      case FrustumJitter.Pattern.Rotated4_Helix:
        return FrustumJitter.points_Rotated4_Helix;
      case FrustumJitter.Pattern.Rotated4_Helix2:
        return FrustumJitter.points_Rotated4_Helix2;
      case FrustumJitter.Pattern.Poisson10:
        return FrustumJitter.points_Poisson10;
      case FrustumJitter.Pattern.Pentagram:
        return FrustumJitter.points_Pentagram;
      case FrustumJitter.Pattern.Halton_2_3_X8:
        return FrustumJitter.points_Halton_2_3_x8;
      case FrustumJitter.Pattern.Halton_2_3_X16:
        return FrustumJitter.points_Halton_2_3_x16;
      case FrustumJitter.Pattern.Halton_2_3_X32:
        return FrustumJitter.points_Halton_2_3_x32;
      case FrustumJitter.Pattern.Halton_2_3_X256:
        return FrustumJitter.points_Halton_2_3_x256;
      case FrustumJitter.Pattern.MotionPerp2:
        return FrustumJitter.points_MotionPerp2;
      default:
        Debug.LogError((object) "missing point distribution");
        return FrustumJitter.points_Halton_2_3_x16;
    }
  }

  public static int AccessLength(FrustumJitter.Pattern pattern)
  {
    return FrustumJitter.AccessPointData(pattern).Length / 2;
  }

  public Vector2 Sample(FrustumJitter.Pattern pattern, int index)
  {
    float[] numArray = FrustumJitter.AccessPointData(pattern);
    int num1 = numArray.Length / 2;
    int num2 = index % num1;
    float x = this.patternScale * numArray[2 * num2];
    float y = this.patternScale * numArray[2 * num2 + 1];
    return pattern != FrustumJitter.Pattern.MotionPerp2 ? new Vector2(x, y) : new Vector2(x, y).Rotate(Vector2.right.SignedAngle((Vector2) this.focalMotionDir));
  }

  private void Reset() => this._camera = this.GetComponent<Camera>();

  private void Clear()
  {
    this._camera.ResetProjectionMatrix();
    this.activeSample = Vector4.zero;
    this.activeIndex = -2;
  }

  private void Awake()
  {
    this.Reset();
    this.Clear();
  }

  private void OnPreCull()
  {
    Vector3 focalMotionPos = this.focalMotionPos;
    Vector3 vector3_1 = this._camera.transform.TransformVector(this._camera.nearClipPlane * Vector3.forward);
    Vector3 vector3_2 = (Vector3) (this._camera.worldToCameraMatrix * (Vector4) focalMotionPos);
    Vector3 vector3_3 = ((Vector3) (this._camera.worldToCameraMatrix * (Vector4) vector3_1) - vector3_2).WithZ(0.0f);
    float magnitude = vector3_3.magnitude;
    if ((double) magnitude != 0.0)
    {
      Vector3 b = vector3_3 / magnitude;
      if ((double) b.sqrMagnitude != 0.0)
      {
        this.focalMotionPos = vector3_1;
        this.focalMotionDir = Vector3.Slerp(this.focalMotionDir, b, 0.2f);
      }
    }
    if (this._camera.stereoEnabled)
      this.Clear();
    else if (this.activeIndex == -2)
    {
      this.activeSample = Vector4.zero;
      ++this.activeIndex;
      this._camera.projectionMatrix = this._camera.GetProjectionMatrix();
    }
    else
    {
      ++this.activeIndex;
      this.activeIndex %= FrustumJitter.AccessLength(this.pattern);
      Vector2 vector2 = this.Sample(this.pattern, this.activeIndex);
      this.activeSample.z = this.activeSample.x;
      this.activeSample.w = this.activeSample.y;
      this.activeSample.x = vector2.x;
      this.activeSample.y = vector2.y;
      this._camera.projectionMatrix = this._camera.GetProjectionMatrix(vector2.x, vector2.y);
    }
  }

  private void OnDisable() => this.Clear();

  public enum Pattern
  {
    Still,
    Uniform2,
    Uniform4,
    Uniform4_Helix,
    Uniform4_DoubleHelix,
    SkewButterfly,
    Rotated4,
    Rotated4_Helix,
    Rotated4_Helix2,
    Poisson10,
    Pentagram,
    Halton_2_3_X8,
    Halton_2_3_X16,
    Halton_2_3_X32,
    Halton_2_3_X256,
    MotionPerp2,
  }
}
