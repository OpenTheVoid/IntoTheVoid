// Decompiled with JetBrains decompiler
// Type: AimAssistData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class AimAssistData
{
  public float rotateSpd = 1f;
  public float minRange = 2f;
  public float breakForce = 0.5f;
  public float followTime = 1.5f;
  public AnimationCurve disDampingXCurve = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
  public AnimationCurve disDampingYCurve = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
}
