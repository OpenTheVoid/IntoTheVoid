// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RootCrctPosToggle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class RootCrctPosToggle
{
  public bool Enable;
  public Vector2 stRootCrctPos;
  public Vector2 endRootCrctPos;
  [HideInInspector]
  public float startRtCrctAngle;
  [HideInInspector]
  public float midRtCrctAngle;
  [HideInInspector]
  public float endRtCrctAngle;

  public string Label => this.stRootCrctPos.ToString();

  public void Cal()
  {
    this.startRtCrctAngle = Vector2.SignedAngle(this.stRootCrctPos, new Vector2(1f, 0.0f));
    this.endRtCrctAngle = Vector2.SignedAngle(this.endRootCrctPos, new Vector2(1f, 0.0f));
    if ((double) this.startRtCrctAngle <= 0.0)
      this.startRtCrctAngle += 360f;
    if ((double) this.endRtCrctAngle <= 0.0)
      this.endRtCrctAngle += 360f;
    this.midRtCrctAngle = (float) (((double) this.startRtCrctAngle + (double) this.endRtCrctAngle) / 2.0);
  }
}
