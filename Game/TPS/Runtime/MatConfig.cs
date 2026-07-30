// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MatConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class MatConfig
{
  public static readonly int RimStrength = Shader.PropertyToID("_RimStrength");
  public static readonly int RimColor = Shader.PropertyToID("_RimColor");
  public static readonly int RimMCColor = Shader.PropertyToID("_RimMCColor");
  public static readonly int IceVal = Shader.PropertyToID("_IceVal");
  public static readonly int DissolveTexID = Shader.PropertyToID("_DissolveTex");
  public static readonly int DissolveClipID = Shader.PropertyToID("_DissolveClip");
  public static readonly int DissolveColorID = Shader.PropertyToID("_DissolveColor");
  public static readonly int DissolveSmoothID = Shader.PropertyToID("_DissolveSmooth");
  public static readonly int DissolveEdgeID = Shader.PropertyToID("_DissolveEdgeWidth");
  public static readonly int NoiseScaleID = Shader.PropertyToID("_NoiseScale");
}
