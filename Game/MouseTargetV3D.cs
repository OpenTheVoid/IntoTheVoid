// Decompiled with JetBrains decompiler
// Type: MouseTargetV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class MouseTargetV3D : MonoBehaviour
{
  private ProgressControlV3D vfx;

  public void StartEffect(
    int layerMask,
    StartPointEffectControllerV3D startPointEffect,
    EndPointEffectControllerV3D endPointEffect,
    float maxLength)
  {
    if ((UnityEngine.Object) this.vfx == (UnityEngine.Object) null)
      this.vfx = this.GetComponentInChildren<ProgressControlV3D>();
    this.vfx.StartEffect(layerMask, startPointEffect, endPointEffect, maxLength);
  }

  public void StopEffect(bool isImpact = true, Action endFun = null)
  {
    if (!(bool) (UnityEngine.Object) this.vfx)
      return;
    this.vfx.StopEffect(isImpact, endFun);
  }

  public void SetEndEffectActive(bool isShow)
  {
    if (!(bool) (UnityEngine.Object) this.vfx)
      return;
    this.vfx.SetEndEffectActive(isShow);
  }

  public void SetFinalPosType(bool hitPointAsFinalPos)
  {
    if (!(bool) (UnityEngine.Object) this.vfx)
      return;
    this.vfx.SetFinalPosType(hitPointAsFinalPos);
  }

  public void OnUpdate()
  {
    if (!(bool) (UnityEngine.Object) this.vfx)
      return;
    this.vfx.OnUpdate();
  }

  public void ResetMaxLength(float maxLength)
  {
    if (!(bool) (UnityEngine.Object) this.vfx)
      return;
    this.vfx.ResetMaxLenght(maxLength);
  }

  private void LateUpdate()
  {
  }
}
